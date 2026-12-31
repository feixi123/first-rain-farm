using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        readonly List<(SpriteRenderer body,int id,float y)> guests=new List<(SpriteRenderer,int,float)>();
        readonly List<(Transform node,Vector3 origin,int kind)> sceneryMotion=new List<(Transform,Vector3,int)>();
        readonly List<SpriteRenderer> smokePuffs=new List<SpriteRenderer>();
        void ResetScenery()
        {
            sceneryMotion.Clear();
            smokePuffs.Clear();
            foreach(Transform child in mapRoot.transform)
            {
                string key=child.name;
                bool tree=key=="Foliage 0" || key=="Foliage 1";
                bool flower=key=="details7" || key=="Foliage 3";
                bool pad=key=="details6";
                if(tree || flower || pad)
                    sceneryMotion.Add((child,child.position,tree?0:pad?1:2));
            }
            if(State.area!=0)return;
            if(!sprites.ContainsKey("chimney")){
                var tex=new Texture2D(12,10,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                for(int y=0;y<10;y++)for(int x=0;x<12;x++){
                    bool fill=(x-4)*(x-4)+(y-4)*(y-4)<14 ||
                        (x-8)*(x-8)+(y-4)*(y-4)<10 || (x-6)*(x-6)+(y-6)*(y-6)<12;
                    tex.SetPixel(x,y,fill?Color.white:Color.clear);
                }
                tex.Apply(false,true);
                sprites["chimney"]=Sprite.Create(tex,new Rect(0,0,12,10),new Vector2(.5f,.5f),12);
            }
            for(int i=0;i<5;i++)smokePuffs.Add(Place("chimney",13.55f,15,12));
        }
        void TickScenery()
        {
            float clock=Time.time;
            foreach(var item in guests)
            {
                if(item.body==null)continue;
                var p=item.body.transform.position;
                p.y=item.y+.028f*Mathf.Sin(clock*3.26f+item.id);
                item.body.transform.position=p;
                WorldPetRest.Animate(item.body,item.id,true);
            }
            foreach(var item in sceneryMotion){
                Vector3 p=item.origin;
                float breeze=Mathf.Sin(clock*1.65f+p.x*.55f+p.y*.27f);
                if(item.kind==1){
                    p.y+=Mathf.Sin(clock*2.4f+p.x)*.045f;
                    p.x+=breeze*.087f;
                    item.node.position=p;
                }else{
                    float angle=breeze*(item.kind==0?.94f:2.6f);
                    item.node.localRotation=Quaternion.Euler(0,0,angle);
                    p.x-=angle*.0065f*item.node.localScale.x;
                    item.node.position=p;
                }
            }
            for(int i=0;i<smokePuffs.Count;i++){
                var puff=smokePuffs[i];
                float u=Mathf.Repeat(clock*.39f+i*.2f,1);
                puff.transform.position=new Vector3(13.52f+u*u*.86f+.12f*Mathf.Sin(7*u+clock),14.98f+u*2.33f,0);
                puff.transform.localScale=Vector3.one*(.35f+.88f*u);
                puff.color=new Color(1,.96f,.86f,(1-u)*.69f);
            }
        }
    }
}