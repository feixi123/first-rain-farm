using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        const string Terrain = "Terrain/";
        static readonly string[] crops = { "crisp_leaf", "field_bean", "morning_berry", "water_sprout", "rock_root", "marigold", "moss_melon", "river_rice" };
        readonly SpriteRenderer[] soil = new SpriteRenderer[FarmW * FarmH];
        readonly SpriteRenderer[] seedlings = new SpriteRenderer[FarmW * FarmH];
        SpriteRenderer cursor;
        int Pattern(int x, int y) => (x*3793 + y*1613 + x*y*59 + x*x*7 + y*y*97) % 997;

        SpriteRenderer Place(string name, float x, float y, int order = 4, float size = 1)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(mapRoot.transform, false);
            obj.transform.position = new Vector3(x, y, 0);
            obj.transform.localScale = new Vector3(size, size, 1);
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = Art(name, "#71974d");
            sr.sortingOrder = order;
            return sr;
        }

        bool Water(int x,int y) => Bank(x,y)<0;
        readonly SpriteRenderer[] weeds = new SpriteRenderer[FarmW*FarmH];
        void RefreshPlot(int i)
        {
            int x=i%FarmW, y=i/FarmW;
            var p=State.plots[i];
            if (soil[i] == null) soil[i] = Place("field_tilled",x,y,2);
            soil[i].sprite=Bed(p.water>0,i%5);
            if(p.weeds && weeds[i]==null)weeds[i]=Place("bush_small",x+.25f,y-.19f,8,.57f);
            if(weeds[i]!=null)weeds[i].enabled=p.weeds;
            if (p.crop < 0) { if( seedlings[i]!=null ) seedlings[i].enabled=false; return; }
            string name="crop_"+crops[p.crop]+(p.growth>=WorldCatalog.GrowDays[p.crop]?"_mature":"_young");
            if( seedlings[i]==null ) seedlings[i]=Place(name,x,y+.09f,6);
            seedlings[i].enabled=true;
            seedlings[i].sprite=p.growth>=WorldCatalog.GrowDays[p.crop]?WorldHarvestArt.Mature(p.crop):Art(name,"#89ad53");
            seedlings[i].transform.localScale=Vector3.one*(p.growth==0?.77f:1f);
        }

        void BuildMap()
        {
            if (mapRoot != null) { mapRoot.SetActive(false); Destroy(mapRoot); }
            guests.Clear();
            mapRoot = new GameObject("Area " + State.area);
            System.Array.Clear(weeds,0,weeds.Length);
            System.Array.Clear(soil,0,soil.Length);
            System.Array.Clear(seedlings,0,seedlings.Length);
            int width = State.area == 0 ? FarmW : WildW;
            int height = State.area == 0 ? FarmH : WildH;
            if(State.area!=2)Meadow(width,height);
            for(int y=0;y<height;y++) for(int x=0;x<width;x++)
            {
                int r=Pattern(x,y);
                if(State.area==2)
                {
                    int kind=State.caveTiles[y*WildW+x];
                    DrawMineTile(x,y,kind);
                    continue;
                }
                if(State.area==0 && State.plots[y*FarmW+x].tilled)RefreshPlot(y*FarmW+x);
                bool field=State.area==0 && ((x>=7&&x<=11&&y>=6&&y<=9)||(y<=2&&x>=3&&x<=16));
                if(!field && Bank(x,y)>.32f && Track(x,y)>.22f && r%9==0)
                    Prop(7,x+.15f,y,.38f+.065f*(r%4),2);
            }
            if(State.area!=2)
            {
                for(int x=0;x<width;x++)
                {
                    if(x%2==0) Tree(x,height-1);
                    if(x%3!=1 && !Water(x,0))Foliage(x%2==0?2:3,x,-.2f,1.85f,5);
                    if(x%3==0 && !Water(x,0) && (State.area!=0||x<3||x>16)) Tree(x,-.1f);
                }
                for(int y=1;y<height-1;y+=2)
                {
                    if(State.area==0 || Mathf.Abs(y-11)>2) Tree(.3f,y);
                    if(State.area==1 || Mathf.Abs(y-9)>2) Tree(width-1.3f,y);
                }
            }
            if(State.area==0) {
                for(int x=0;x<FarmW;x+=2) Tree(x,-3.2f);
                FarmScenery();
                for(int i=0;i<4;i++){
                    var pet=State.pets[i];
                    if(!pet.owned || pet.inTeam)continue;
                    FarmPet(i,pet.workX>=0?pet.workX+.38f:13+i,pet.workY>=0?pet.workY+.36f:8);
                }
            }
            if(State.area==1) RiverScenery();
            if(State.area==2) DrawMineScenery();
            cursor=Place("effect_attack_warning",0,0,19);
            cursor.color=new Color(1f,1f,.85f,.95f);
            ResetAmbience();
            ResetScenery();
            UpdateCamera(true);
        }

        Sprite Shade()
        {
            if(sprites.TryGetValue("shadow",out var cached)) return cached;
            var texture=new Texture2D(32,12,TextureFormat.RGBA32,false);
            texture.filterMode=FilterMode.Point;
            for(int y=0;y<12;y++) for(int x=0;x<32;x++)
            {
                float dx=(x-15.5f)/16f,dy=(y-5.5f)/6f;
                texture.SetPixel(x,y,new Color(.13f,.14f,.19f,dx*dx+dy*dy<1f?.30f:0));
            }
            texture.Apply();
            return sprites["shadow"]=Sprite.Create(texture,new Rect(0,0,32,12),new Vector2(.5f,.5f),16);
        }
        void Shadow(float x,float y,float scale)
        {
            Shade();
            Place("shadow",x+.09f,y,3,scale);
        }
        void Tree(float x,float y)
        {
            if(State.area==1 && Bank(x,y)<.8f)return;
            int n=Mathf.Abs((int)(x*17+y*33));
            float size=3.32f+.19f*(n%5);
            Shadow(x,y-.35f,.41f*size);
            Foliage(n%4==1?0:1,x,y+size*.31f,size,8-Mathf.FloorToInt(y*.25f));
        }
        void FarmScenery()
        {
            for(int x=2;x<=22;x+=2) Tree(x,14.8f+(x%3)*.41f);
            Tree(2,10.8f);Tree(4,11.4f);Tree(20.7f,12.5f);Tree(22,11.8f);
            Foliage(0,4.65f,12.28f,3.65f,8);
            Foliage(0,20.2f,13.42f,3.8f,8);
            Foliage(3,3.55f,10,1.86f,9);
            Foliage(4,4.21f,9.32f,1.42f,8);
            Foliage(4,1.59f,8.92f,1.74f,8);
            Foliage(4,4.36f,5.21f,1.29f,8);
            Prop(6,2.38f,7.56f,.95f,3);Prop(6,3.66f,6.15f,.71f,3);
            Tree(2,3.6f);Tree(20,2);Tree(18,2.4f);
            Shadow(14.87f,10.27f,3.03f);
            Prop(0,14.67f,12.58f,6.55f,10,true);
            Shadow(8,11.98f,1.85f);
            Prop(3,8.2f,13.28f,4.05f,9,true);
            Prop(2,11.06f,12.06f,.89f,10);
            Foliage(8,17.99f,10.44f,1.55f,11);
            Foliage(3,18.93f,10.72f,1.58f,10);
            Foliage(7,20.28f,10.59f,2.24f,9);
            Prop(1,21.42f,9.94f,1.05f,10);
            Foliage(3,21,7,1.86f,6);
            Foliage(6,6.87f,10.04f,1.84f,10);
            for(int i=0;i<2;i++)Foliage(7,8.57f+i*1.86f,10.23f,2.72f,8);
            for(int i=0;i<2;i++)Foliage(7,7.96f+i*1.86f,4.96f,2.72f,8);
            for(int i=0;i<3;i++)Foliage(7,17.42f+i*1.67f,4.02f,2.37f,8);
            for(int i=0;i<2;i++)Foliage(7,8.1f+i*2,3.02f,2.8f,8);
            if(State.riverRestored)for(int x=7;x<=11;x++)Place(Terrain+"water_blob_"+(x==7?"004":x==11?"064":"068"),x,5,1);
            Shadow(14.86f,5.57f,1.07f);
            Prop(0,14.72f,6.54f,2.12f,9);
            Prop(2,15.93f,5.67f,.77f,10);
            Foliage(5,13.59f,5.45f,1.18f,10);
            if(!State.pond){
                Tree(18.53f,6.16f);Tree(21.23f,5.16f);
                Foliage(3,17.39f,5.56f,1.76f,9);
            }else Prop(6,18.5f,5.7f,.87f,3);
            Prop(7,5.34f,9.18f,.59f,5);
            Prop(7,13.44f,7.48f,.58f,4);
            Prop(7,19.38f,9.92f,.48f,7);
            if(State.visitReady[0]) FarmPet(0,16,6);
            if(State.visitReady[1]) FarmPet(1,6,8);
            if(State.visitReady[2]) FarmPet(2,11,11);
        }

        void RiverScenery()
        {
            for(int i=2;i<30;i+=2)
            {
                if(i>=14 && i<=18) continue;
                Tree(i,17+i%3); Tree(i,3+i%4);
                Foliage(i%4==0?2:3,i+.4f,6+i%3,1.63f,7);
            }
            for(int site=0;site<3;site++)if(!State.gathered[site])Prop(8,sites[site].x,sites[site].y,1.1f,10);
            for(int j=0;j<WildH;j++)
            {
                if(j>=9&&j<=12)continue;
                float center=16+.92f*Mathf.Sin((j-11)*.48f);
                for(int side=-1;side<=1;side+=2)
                {
                    int hash=Pattern(j,side+2);
                    Foliage(hash%5==0?2:4,center+side*(1.78f+(State.riverRestored?.22f:0)),j,1.15f+hash%7*.092f,5);
                }
                if(j%4==2)Prop(6,center+.42f*Mathf.Sin(j),j,.92f,4);
            }
            Prop(2,16,11,4.6f,7,true);
            Prop(1,3,12,1,9);Foliage(5,9,13,1.35f,7);
            Foliage(4,10,9,1.52f,7);Foliage(3,12.65f,12.48f,1.89f,7);
            Foliage(4,18.2f,8,1.36f,5);
            Prop(3,21,15.3f,1.82f,8);
            Foliage(3,20.2f,14.68f,1.25f,9);
            Tree(28.6f,13.98f);Tree(22.28f,15.6f);
            Prop(1,25.2f,13.6f,5.85f,10,true);
            Prop(2,22.94f,11.94f,.98f,11);Prop(1,22.32f,9.48f,.93f,9);
            Foliage(3,26.75f,8.67f,1.67f,7);
            Foliage(4,28.33f,8.92f,1.67f,7);
        }
    }
}