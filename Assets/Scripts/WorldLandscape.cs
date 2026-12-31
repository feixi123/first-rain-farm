using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        const string Terrain = "Terrain/";
        static readonly string[] crops = { "crisp_leaf", "field_bean", "morning_berry", "water_sprout", "rock_root", "marigold", "moss_melon", "river_rice" };
        static readonly string[] plants = { "flower_mix", "flower_yellow", "plant_tuft", "flower_white", "flower_blue", "flower_pink" };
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

        bool Water(int x, int y)
        {
            if (State.area == 1) return x >= 15 && x <= 17 || (x == 14 && y > 13) || (x == 18 && y < 8 && State.riverRestored);
            return (x - 3)*(x - 3)*3 + (y - 7)*(y - 7)*2 <= 13 ||
                (State.pond && x >= 17 && x <= 20 && y >= 5 && y <= 7 && !(x == 17 && y == 5));
        }

        bool PathTile(int x, int y)
        {
            if (State.area == 1) return (y == 11 || y == 10) && x <= 25 || (x == 21 && y >= 11 && y <= 14);
            return (y == 9 && x >= 12 || y == 8 && x >= 14 || x == 16 && y == 10 ||
                    x == 12 && y >= 4 && y <= 11 || y == 4 && x >= 6 && x < 17 ||
                    x == 6 && y >= 4 && y <= 12 || y == 11 && x >= 7 && x <= 11);
        }

        // Eight-neighbour mask, clockwise from north. Diagonals require both sides.
        string Edge(int x, int y, bool water)
        {
            bool At(int dx,int dy) => water ? Water(x+dx,y+dy) : PathTile(x+dx,y+dy);
            bool n=At(0,1), e=At(1,0), s=At(0,-1), w=At(-1,0);
            int mask = (n?1:0)+(e?4:0)+(s?16:0)+(w?64:0);
            if(n && e && At(1,1)) mask+=2;
            if(e && s && At(1,-1)) mask+=8;
            if(s && w && At(-1,-1)) mask+=32;
            if(w && n && At(-1,1)) mask+=128;
            return Terrain+(water?"water_blob_":"dirt_blob_")+mask.ToString("000");
        }

        readonly SpriteRenderer[] weeds = new SpriteRenderer[FarmW*FarmH];
        void RefreshPlot(int i)
        {
            int x=i%FarmW, y=i/FarmW;
            var p=State.plots[i];
            if (soil[i] == null) soil[i] = Place("field_tilled",x,y,2);
            soil[i].sprite=Art(p.water>0?"field_wet":"field_tilled","#996342");
            if(p.weeds && weeds[i]==null)weeds[i]=Place("bush_small",x+.25f,y-.19f,8,.57f);
            if(weeds[i]!=null)weeds[i].enabled=p.weeds;
            if (p.crop < 0) { if( seedlings[i]!=null ) seedlings[i].enabled=false; return; }
            string name="crop_"+crops[p.crop]+(p.growth>=WorldCatalog.GrowDays[p.crop]?"_mature":"_young");
            if( seedlings[i]==null ) seedlings[i]=Place(name,x,y+.09f,6);
            seedlings[i].enabled=true;
            seedlings[i].sprite=Art(name,"#89ad53");
            seedlings[i].transform.localScale=Vector3.one*(p.growth==0?.77f:1f);
        }

        void BuildMap()
        {
            if (mapRoot != null) { mapRoot.SetActive(false); Destroy(mapRoot); }
            mapRoot = new GameObject("Area " + State.area);
            System.Array.Clear(weeds,0,weeds.Length);
            System.Array.Clear(soil,0,soil.Length);
            System.Array.Clear(seedlings,0,seedlings.Length);
            int width = State.area == 0 ? FarmW : WildW;
            int height = State.area == 0 ? FarmH : WildH;
            for(int y=0;y<height;y++) for(int x=0;x<width;x++)
            {
                int r=Pattern(x,y);
                if(State.area==2)
                {
                    int kind=State.caveTiles[y*WildW+x];
                    DrawMineTile(x,y,kind);
                    continue;
                }
                bool wet=Water(x,y), path=PathTile(x,y);
                string baseTile = wet || path ? Edge(x,y,wet) : r%7==0?Terrain+"grass_3":r%3==0?"ground_grass_1":"ground_grass_0";
                var ground=Place(baseTile,x,y,0);
                if(!wet && !path) ground.color=Color.Lerp(new Color(.89f,.93f,.94f),Color.white,Mathf.PerlinNoise(.24f*x,.24f*y));
                if(State.area==1 && !State.riverRestored && wet && (x!=16 || y>12)) ground.color=new Color(.8f,.74f,.58f);
                if(!wet && !path && r%11==0) Place(Terrain+plants[r%plants.Length],x,y,1);
                if(State.area==0 && State.plots[y*FarmW+x].tilled) RefreshPlot(y*FarmW+x);
                if(State.area==1 && wet && y>=10 && y<=12) Place(Terrain+"bridge_h_"+(x==15?"l":x==17?"r":"m"),x,y,2);
            }
            if(State.area!=2)
            {
                for(int x=0;x<width;x++)
                {
                    if(x%2==0) Tree(x,height-1);
                    if(x%3!=1) Place(x%2==0?"bush_plain":"bush_berry",x,0,5);
                    if(x%3==0 && (State.area!=0||x<3||x>16)) Tree(x,-.1f);
                }
                for(int y=1;y<height-1;y+=2)
                {
                    if(State.area==0 || Mathf.Abs(y-11)>2) Tree(.3f,y);
                    if(State.area==1 || Mathf.Abs(y-9)>2) Tree(width-1.3f,y);
                }
            }
            if(State.area==0) {
                for(int x=0;x<FarmW;x++)for(int y=-4;y<0;y++){
                    Place((x+y)%3==0?"ground_grass_1":"ground_grass_0",x,y,0);
                    if(y==-2 && x%2==0) Tree(x,y);
                }
                FarmScenery();
                for(int i=0;i<4;i++){
                    var pet=State.pets[i];
                    if(!pet.owned || pet.inTeam)continue;
                    var sr=Place(i==0?"pet_dew":i==1?"pet_sprout":"pet_ember",pet.workX>=0?pet.workX+.38f:13+i,pet.workY>=0?pet.workY+.36f:8,16,.8f);
                    if(i==3) sr.sprite=RiverGuardian.SpriteFor(false);
                }
            }
            if(State.area==1) RiverScenery();
            if(State.area==2) DrawMineScenery();
            cursor=Place("effect_attack_warning",0,0,19);
            cursor.color=new Color(1f,1f,.85f,.95f);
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
            Shadow(x,y-.52f,.88f);
            int r=Mathf.Abs((int)(x*11+y*7))%5;
            Place(r==0?"tree_apple":r==1?"tree_pine":r==2?"tree_dark":"object_tree",x,y+.45f,12-(int)(y*.4f),r==1?1.25f:1.18f);
        }

        void FarmScenery()
        {
            for(int x=14;x<=18;x++)
            {
                string side=x==14?"l":x==18?"r":"m";
                Place(Terrain+"wall_bot_"+(x==15?"flower":x==17?"shutter":side),x,11);
                Place(Terrain+"wall_top_"+side,x,12);
                Place(Terrain+"roof_red_eave_"+side,x,13,6);
                Place(Terrain+"roof_red_body_"+side,x,14,6);
                Place(Terrain+"roof_red_ridge_"+side,x,15,6);
            }
            Place(Terrain+"door_brown_bottom",16,11,7); Place(Terrain+"door_brown_top",16,12,7);
            Place(Terrain+"chimney_body",18,15,7); Place(Terrain+"chimney_top",18,16,7);
            Shadow(14.6f,5.8f,1.15f); Shadow(8,12,1.7f); Shadow(17.5f,9.6f,.45f); Shadow(13,9.65f,.46f);
            Place("mailbox",17.5f,10); Place("bush_flower",14,10); Place("barrel_water",15,10);
            Place("lamp_post",13,10.5f); Place("log_pile",19.6f,11); Place("bench",20,10);
            Place("stall_blue",8,13); Place("crates_stack",6.25f,13); Place("hay_bale",10,12);
            Place("well",14.6f,6.5f); Place("decor_wheelbarrow",13.4f,5.6f); Place("decor_scarecrow",7,10);
            Place("sign_arrow",21,10); Place("bush_berry",21,7);
            Place("decor_watering_can",13,7); Place("barrel_wood",6.9f,5);
            for(int x=7;x<=10;x++) Place(Terrain+"fence_"+(x==7?"02":x==10?"08":"10"),x,5);
            for(int x=8;x<=11;x++) Place(Terrain+"fence_"+(x==8?"02":x==11?"08":"10"),x,10);
            for(int x=17;x<=21;x++) Place(Terrain+"fence_10",x,4);
            for(int x=2;x<=12;x+=2) Tree(x,14+(x%3));
            Tree(3,11); Tree(5,11); Tree(20,13); Tree(21.5f,12);  Tree(2,4);
            Tree(19,2); Tree(18,2.4f);
            Place("Battle/tree_autumn",4,11.7f,10,1.4f);
            Place("Battle/notice_board",4,10.7f,11,.86f);
            for(int x=3;x<=16;x++) if(x!=6 && x!=12)Place(Terrain+"fence_10",x,3,4);
            if(State.riverRestored)for(int x=7;x<=11;x++)Place(Terrain+"water_blob_"+(x==7?"004":x==11?"064":"068"),x,5,1);
            if(!State.pond){Tree(18,6); Tree(20,5.6f); Place("bush_flower",17,5);}
            Place("bush_flower",4.6f,9.6f); Place("bush_berry",5,4); Place("rock_pair",4,5);
            Place("bush_flower",11,12); Place("bush_plain",19,12);
            if(State.visitReady[0]) Place("pet_dew",16,6,15);
            if(State.visitReady[1]) Place("pet_sprout",6,8,15);
            if(State.visitReady[2]) Place("pet_ember",11,11,15);
        }

        void RiverScenery()
        {
            for(int i=2;i<30;i+=2)
            {
                if(i>=14 && i<=18) continue;
                Tree(i,17+i%3); Tree(i,3+i%4);
                Place(i%4==0?"bush_berry":"bush_flower",i+.4f,6+i%3);
            }
            for(int site=0;site<3;site++)if(!State.gathered[site])Place("Battle/chest",sites[site].x,sites[site].y,8);
            Place("barrel_water",23,12,9);
            Place("sign_arrow",3,12); Place("lamp_post",14,12.6f); Place("lamp_post",18,12.6f);
            Place("tree_stump",9,13); Place("object_rock",10,9); Place("rock_pair",13,14);
            Place("rock_pair",18,8); Place("decor_scarecrow",21,15);
            Place("ore_crystal",21,15.9f,8); Place("log_pile",20,14); Place("bush_flower",22,15);
            for(int x=24;x<=26;x++) { Place("mine_wall",x,13); Place("mine_wall",x,12); }
            Place("mine_floor",25,12,7).color=new Color(.16f,.16f,.2f);
            Place("lamp_post",24,11.5f,8); Place("rock_pair",26,11); Place("sign_arrow",23,10);
        }
    }
}