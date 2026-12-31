using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private bool MineOpen(int x, int y)
        {
            return x>=0 && x<WildW && y>=0 && y<WildH && State.caveTiles[y*WildW+x]==1;
        }
        internal Sprite Depth(int index)
        {
            string key="depth"+index;
            if(sprites.TryGetValue(key,out var sprite))return sprite;
            var atlas=Resources.Load<Texture2D>("WorldArt/Battle/depths");
            int size=atlas.width/4;
            var region=new Rect(size*(index%4),index<4?atlas.height/2:0,size,atlas.height/2);
            return sprites[key]=Sprite.Create(atlas,region,new Vector2(.5f,.5f),size,0,SpriteMeshType.FullRect);
        }
        SpriteRenderer Stone(int index,float x,float y,float width,int order)
        {
            Depth(index);
            return Place("depth"+index,x,y,order,width);
        }
        internal Sprite CavernFloor(int floor)
        {
            string name="cavern"+floor;
            if(sprites.TryGetValue(name,out var cached))return cached;
            const int scale=16,w=WildW*scale,h=WildH*scale;
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            Color32[] px=new Color32[w*h];
            Color tint=floor==1?new Color(.83f,1,.91f):floor==2?new Color(.77f,.86f,1):new Color(1,.81f,1);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int d=Grain(x,y),gravel=Grain(x/3,y/2);
                float k=Mathf.PerlinNoise(x*.05f,y*.05f)+Mathf.PerlinNoise(x*.2f,y*.19f)*.26f;
                int hex=k<.44f?0x4d465e:k<.58f?0x5b546d:k<.75f?0x645d76:0x706881;
                if(d%27==0)hex=0x837a91;
                if(gravel%43==0)hex=y%2==0?0x49415b:0x8e879e;
                Color c=Tone(hex);
                px[y*w+x]=c*tint;
            }
            tex.SetPixels32(px);tex.Apply(false,true);
            return sprites[name]=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),scale,0,SpriteMeshType.FullRect);
        }
        void DrawMineTile(int x,int y,int kind)
        {
            int floor=State.caveFloor;
            if(x==0&&y==0){
                CavernFloor(floor);
                Place("cavern"+floor,(WildW-1)*.5f,(WildH-1)*.5f,0);
            }
            int n=Pattern(x,y)+floor*37;
            if(kind!=1)
            {
                bool edge=MineOpen(x,y-1)||MineOpen(x-1,y)||MineOpen(x+1,y)||MineOpen(x,y+1);
                var wall=Stone(n%4,x+(n%7-3)*.029f,y+.04f,1.33f+.037f*(n%6),2);
                var tint=floor==1?new Color(.9f,.87f,.85f):floor==2?new Color(.69f,.80f,1):new Color(.82f,.62f,1);
                wall.color=tint*(edge?1:.61f+.047f*(n%4));var c=wall.color;c.a=1;wall.color=c;
                if(kind==2){
                    int type=floor==1?(n%3==0?5:4):floor==2?(n%4==0?5:3):n%5==0?4:3;
                    Prop(type,x,y+.08f,1.04f,5);
                }
                return;
            }
            if(x>2&&x<WildW-2&&y>2&&y<WildH-2 && n%17==0)
                Stone(7,x+.24f,y-.16f,.59f,4);
        }
        void DrawMineScenery()
        {
            Shadow(2,10.33f,1.07f);Stone(5,2,11.45f,2.6f,8);
            Shadow(25,14.29f,1.27f);Stone(State.caveFloor<3?5:6,25,15.45f,2.86f,8);
            foreach(var p in new[]{new Vector2(3,13),new Vector2(11,12),new Vector2(18,12),new Vector2(24,16)})
                if(MineOpen((int)p.x,(int)p.y))Stone(4,p.x,p.y,1.32f,9);
            Stone(7,4,13,.87f,7);Stone(7,13,9,.83f,5);Stone(7,27,14,.88f,6);
            if(State.caveFloor>1)Prop(3,16,9,1.32f,6);
            if(State.caveFloor==3)Prop(3,22,14,1.45f,6);
        }
    }
}