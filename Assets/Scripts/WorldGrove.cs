using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        static readonly Rect[] landmarks={
            new Rect(46,7,662,496),new Rect(777,20,734,475),
            new Rect(32,603,705,338),new Rect(825,545,650,448)
        };
        static readonly Rect[] details={
            new Rect(51,27,349,403),new Rect(504,68,288,350),new Rect(908,86,277,325),
            new Rect(40,474,347,325),new Rect(464,506,330,273),new Rect(871,503,347,285),
            new Rect(50,930,326,252),new Rect(452,902,331,293),new Rect(864,897,341,307)
        };
        SpriteRenderer Prop(int id,float x,float y,float width,int order=8,bool landmark=false)
        {
            string sheet=landmark?"landmarks":"details";
            string key=sheet+id;
            if(!sprites.ContainsKey(key)){
                Texture2D tex=Resources.Load<Texture2D>("WorldArt/Battle/"+sheet);
                Rect rect=(landmark?landmarks:details)[id];
                rect.y=tex.height-rect.yMax;
                sprites[key]=Sprite.Create(tex,rect,new Vector2(.5f,.5f),rect.width,0,SpriteMeshType.FullRect);
            }
            return Place(key,x,y,order,width);
        }

        internal void PaintLane(Rect strip,int row)
        {
            bool mine=State.area==2;
            var surface=mine?CavernFloor(State.caveFloor):sprites["meadow1"+State.riverRestored];
            // Crop a ribbon from the game's own landscape, centered on the crossing.
            Rect uv=mine?new Rect(.08f,.25f+.13f*row,.84f,.13f):
                new Rect(4.55f/WildW,10.05f/WildH,27.2f/WildW,2.8f/WildH);
            GUI.DrawTextureWithTexCoords(strip,surface.texture,uv,false);
            void Slot(Sprite spr,float x,float y,float width) =>
                WorldCreatures.Draw(spr,new Rect(strip.x+x,strip.y+y,width,width));
            if(mine){
                Slot(Depth(4),285,3,54);
                Slot(Depth(7),456,56,48);
                Slot(Depth(row%3),721,1,49);
                Slot(Depth(7),923,48,47);
            }else{
                WorldCreatures.Draw(sprites["landmarks2"],new Rect(strip.x+351,strip.y+12,149,82));
                Slot(FoliageSprite(row==1?5:3),302,3,53);
                Slot(FoliageSprite(4),480,57,47);
                Slot(FoliageSprite(2),741,4,48);
                Slot(FoliageSprite(row==1?0:1),898,1,76);
                Slot(FoliageSprite(3),914,58,48);
                if(sprites.TryGetValue("details7",out var flowers)){
                    Slot(flowers,25,65,36);Slot(flowers,323,70,28);
                }
            }
        }

        // Blended meadow and river contours. Geometry and collision use the same coordinates.
        float Bank(float x,float y)
        {
            if(State.area==1){
                float meander=.92f*Mathf.Sin((y-11)*.48f);
                float half=1.54f+.19f*Mathf.Cos(y*1.48f)+(State.riverRestored?.22f:0);
                return Mathf.Abs(x-16-meander)-half;
            }
            float u=(x-3)*1.06f,v=(y-7)*.84f;
            float d=Mathf.Sqrt(u*u+v*v)-2.10f;
            if(State.pond){
                u=x-18.55f;v=(y-6)*1.29f;
                d=Mathf.Min(d,Mathf.Sqrt(u*u+v*v)-1.87f);
            }
            return d;
        }
        float Track(float x,float y)
        {
            if(State.area==1)
            {
                float cross=Mathf.Max(Mathf.Abs(y-10.86f-.29f*Mathf.Sin(.72f*(x-16)))-.91f,x-26);
                return Mathf.Min(cross,Mathf.Max(Mathf.Abs(x-21.26f+.42f*Mathf.Sin(y))-.72f,Mathf.Abs(y-12.75f)-2.3f));
            }
            float lane=Mathf.Max(Mathf.Abs(x-12.44f-.26f*Mathf.Sin(y*.87f))-.82f,Mathf.Abs(y-7.68f)-3.96f);
            float home=Mathf.Max(Mathf.Abs(y-8.72f-.35f*Mathf.Sin(x*1.1f))-1.05f,12-x);
            float step=Mathf.Max(Mathf.Abs(x-16)-.77f,Mathf.Abs(y-10.12f)-1.25f);
            float shop=Mathf.Max(Mathf.Abs(y-11.2f-.19f*Mathf.Sin(x*1.8f))-.58f,Mathf.Abs(x-9.5f)-3.33f);
            float south=Mathf.Max(Mathf.Abs(y-4-.1f*Mathf.Sin(x*2))-.5f,Mathf.Abs(x-11)-5.73f);
            float west=Mathf.Max(Mathf.Abs(x-6)-.44f,Mathf.Abs(y-7.55f)-3.83f);
            return Mathf.Min(Mathf.Min(lane,home),Mathf.Min(Mathf.Min(step,shop),Mathf.Min(south,west)));
        }
        static int Grain(int x,int y)
        {
            unchecked{
                uint a=(uint)(x*374761393+y*668265263);
                a=(a^(a>>13))*1274126177;
                return (int)((a^(a>>16))&65535);
            }
        }
        static Color32 Tone(int hex) => new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        void Meadow(int width,int height)
        {
            const int res=21;
            int offset=State.area==0?4:0;
            int w=width*res,h=(height+offset)*res;
            string key="meadow"+State.area+(State.area==0?State.pond:State.riverRestored);
            if(!sprites.ContainsKey(key))
            {
                var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                var pixels=new Color32[w*h];
                for(int j=0;j<h;j++)for(int i=0;i<w;i++)
                {
                    float x=(i+.5f)/res-.5f,y=(j+.5f)/res-.5f-offset;
                    int fleck=Grain(i,j),clump=Grain(i/2,j/2),tuft=Grain(i/3,j/2);
                    float edge=Mathf.PerlinNoise(x*2.7f+6,y*2.7f+8)-.5f;
                    float bank=Bank(x,y)+edge*.35f+(clump%17-8)*.006f;
                    int col;
                    if(bank<0)
                    {
                        float ripple=Mathf.PerlinNoise(x*1.28f,y*5.6f);
                        col=bank>-.09f?0x8afff5:bank>-.18f?0x23dee2:
                            bank>-.28f?0x08bfcf:ripple<.33f?0x007eae:ripple>.72f?0x08b8c3:0x0399b6;
                        if(tuft%20==0 && j%2==0)col=0x41e5df;
                        if(fleck%280==0)col=0xc0fdf9;
                    }
                    else if(bank<.17f)col=bank<.065f?0x504038:bank<.115f?0x875333:0xc98946;
                    else
                    {
                        float track=Track(x,y)+edge*.55f+(clump%23-11)*.009f;
                        if(track<0)
                        {
                            col=track>-.12f?0xf4bb61:clump%21==0?0xf9c772:tuft%17==0?0xffdf92:0xffd282;
                            if(tuft%77==1)col=j%2==0?0xe4a556:0xffedac;
                            if(fleck%130==0)col=0xe9aa5c;
                        }
                        else
                        {
                            float grass=Mathf.PerlinNoise(x*.77f+34,y*.76f)+edge*.24f;
                            col=grass>.7f?0xc3e64a:grass>.54f?0xb3df42:grass>.39f?0xa3d83b:grass>.25f?0x92cd35:0x85c636;
                            if(track<.13f)col=tuft%4==0?0xf7cc69:0xd8d94c;
                            if(bank<.29f)col=0x79b22c;
                            if(clump%21==0)col=0x86c036;
                            if(fleck%57==0)col=0xe0ee63;
                            if(tuft%31==0)col=(i%3==0)==(j%2==0)?0x7cb431:0x9bd43a;
                        }
                    }
                    pixels[j*w+i]=Tone(col);
                }
                tex.SetPixels32(pixels);tex.Apply(false,true);
                sprites[key]=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),res,0,SpriteMeshType.FullRect);
            }
            Place(key,(width-1)*.5f,(height-1-offset)*.5f,0);
        }
        Sprite Bed(bool wet,int variant)
        {
            string key="bed"+wet+variant;
            if(sprites.TryGetValue(key,out var found))return found;
            const int n=26;
            Texture2D tex=new Texture2D(n,n,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var pixels=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++)
            {
                int f=Grain(i+variant*73,j),b=Grain(i/2+variant*37,j/2);
                int col=j<2?0x67341c:j<5?0x8c4523:j==25?0xe39652:b%12==0?0xaa582f:f%7==1?0xd98345:0xc16a37;
                if((i<2||i>23)&&(j<3||j>23))col=0x824725;
                Color c=Tone(col);
                pixels[j*n+i]=wet?c*new Color(.64f,.6f,.74f,1):c;
            }
            tex.SetPixels32(pixels);tex.Apply(false,true);
            return sprites[key]=Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),25.8f,0,SpriteMeshType.FullRect);
        }
    }
}