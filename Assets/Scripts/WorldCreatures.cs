using UnityEngine;

namespace FirstRain
{
    // Atlas source rectangles use top-left coordinates. Cropping is done by the sprite renderer.
    public static class WorldCreatures
    {
        static readonly Rect[] bounds = {
            new Rect(49,60,330,308), new Rect(454,48,296,294), new Rect(842,90,377,258),
            new Rect(39,477,340,294), new Rect(412,445,400,340), new Rect(830,446,414,339),
            new Rect(37,861,329,357), new Rect(396,896,410,250), new Rect(840,859,382,357),
            new Rect(40,80,367,265), new Rect(472,35,318,326), new Rect(836,17,409,289),
            new Rect(17,463,375,300), new Rect(412,458,399,313), new Rect(831,461,414,314),
            new Rect(59,889,319,333), new Rect(429,861,366,307), new Rect(831,848,390,368)
        };
        static readonly Sprite[] frames = new Sprite[18];
        static readonly float[] widths = {1.33f,1.19f,1.56f,1.49f,3.5f,3.5f,1.44f,1.64f,2.35f};
        static readonly int[] foes = {6,3,4,7,8};

        static Sprite Frame(int index, bool strike)
        {
            int key=index+(strike?9:0);
            if(frames[key]!=null) return frames[key];
            var texture=Resources.Load<Texture2D>("WorldArt/Battle/"+(strike?"strikes":"creatures"));
            texture.filterMode=FilterMode.Point;
            var r=bounds[key];
            float scale=texture.width/1254f;
            r=new Rect(r.x*scale,texture.height-r.yMax*scale,r.width*scale,r.height*scale);
            return frames[key]=Sprite.Create(texture,r,new Vector2(.5f,.5f),
                r.width/(widths[index]*(strike && index<3?1.14f:1f)),0,SpriteMeshType.FullRect);
        }
        public static Sprite Pet(int id,bool strike=false) => Frame(id==3?4:id,strike);
        public static Sprite Foe(int kind,int phase,bool strike=false) => Frame(kind==2 && phase==2?5:foes[kind],strike);
        public static void Draw(Sprite s,Rect box,bool flip=false)
        {
            Rect r=s.rect;
            float k=Mathf.Min(box.width/r.width,box.height/r.height);
            var dest=new Rect(box.center.x-r.width*k*.5f,box.center.y-r.height*k*.5f,r.width*k,r.height*k);
            var tex=s.texture;
            var uv=new Rect((flip?r.xMax:r.x)/tex.width,r.y/tex.height,(flip?-r.width:r.width)/tex.width,r.height/tex.height);
            GUI.DrawTextureWithTexCoords(dest,tex,uv,true);
        }
    }
    public partial class WorldGame
    {
        void FarmPet(int id,float x,float y)
        {
            string key="visitor"+id;
            sprites[key]=WorldCreatures.Pet(id);
            Shadow(x,y-.4f,id==3?.85f:.48f);
            var sr=Place(key,x,y,16,id==3?.52f:.94f);
            sr.flipX=id==3;
            guests.Add((sr,id,y));
        }
        public Sprite CreatureShadow() => Shade();
    }
}