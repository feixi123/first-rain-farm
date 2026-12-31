using UnityEngine;

namespace FirstRain
{
    public sealed partial class WorldCombat
    {
        SpriteRenderer CreatureBody(GameObject root, Sprite sprite, int order)
        {
            var body=new GameObject("Body").AddComponent<SpriteRenderer>();
            body.transform.SetParent(root.transform,false);
            body.sprite=sprite;
            body.sortingOrder=order;
            var shadow=new GameObject("Footprint").AddComponent<SpriteRenderer>();
            shadow.transform.SetParent(root.transform,false);
            shadow.sprite=world.CreatureShadow();
            var size=sprite.bounds.size;
            shadow.transform.localScale=new Vector3(size.x*.43f,.53f,1f);
            shadow.transform.localPosition=Vector3.down*(size.y*.41f);
            shadow.sortingOrder=14;
            return body;
        }
        void AnimateFoe(Enemy e,float dt)
        {
            if(e.hp<=0 || e.node==null)return;
            e.recoil=Mathf.Max(0,e.recoil-dt);
            e.strike=Mathf.Max(0,e.strike-dt);
            var sr=e.renderer;
            Vector3 pos=e.node.transform.position;
            Vector3 delta=world.PlayerTransform.position-pos;
            bool attack=e.strike>0 || e.windup>0 && e.windup<.28f;
            bool right=delta.x>0;
            bool flying=e.kind==3;
            float clock=Time.time*5+pos.y;
            bool key=attack || flying && Mathf.Sin(clock*3)>0;
            sr.sprite=WorldCreatures.Foe(e.kind,e.phase,key);
            sr.flipX=right ^ (e.kind==4 && key);
            float push=Mathf.Sin(Mathf.PI*e.strike/.31f);
            float back=Mathf.Sin(Mathf.PI*e.recoil/.22f);
            float lift=flying?.16f+Mathf.Sin(clock*1.6f)*.15f:.035f*Mathf.Sin(clock);
            var offset=delta.normalized*(push*.52f-back*.23f-(e.windup>0?.11f:0));
            sr.transform.localPosition=offset+Vector3.up*(lift+push*.13f);
            sr.sortingOrder=delta.y<.2f?18:28;
            if(delta.magnitude<1.45f && sr.sortingOrder==28){
                var c=sr.color;c.a=.68f;sr.color=c;
            }
            sr.transform.localRotation=Quaternion.Euler(0,0,(right?1:-1)*(back*10-push*6));
            if(e.recoil>.085f)sr.color=new Color(1,.47f,.43f);
            if(e.warning!=null){
                var m=e.warning.GetComponent<SpriteRenderer>();
                var c=m.color;c.a=.58f+.37f*Mathf.Cos(e.windup*24);m.color=c;
            }
        }
        void AnimatePartner(Ally a,float dt)
        {
            a.strike=Mathf.Max(0,a.strike-dt);
            var sr=a.body;
            var p=world.State.pets[a.id];
            Vector3 pos=a.node.transform.position;
            float travel=Vector3.Distance(pos,a.last);
            float targetSpeed=travel>1?0:Mathf.Clamp01(travel/Mathf.Max(dt,.001f)*.54f);
            a.speed=Mathf.MoveTowards(a.speed,targetSpeed,dt*7);
            a.gait+=Mathf.Min(travel,.23f)*(.76f+.065f*a.id);
            bool walking=a.speed>.24f && a.id<3;
            float dx=a.strike>0?a.aim.x:pos.x-a.last.x;
            if(Mathf.Abs(dx)>.001f)sr.flipX=(dx<0) ^ (a.id==3);
            a.last=pos;
            float jump=Mathf.Sin(a.strike*Mathf.PI/.36f);
            float bounce=.031f*Mathf.Sin(Time.time*(3.2f+a.id*.35f)+a.id)+a.speed*.079f*Mathf.Abs(Mathf.Sin(a.gait*6.28318f));
            bool attack=a.strike>.055f;
            sr.sprite=attack?WorldCreatures.Pet(a.id,true):walking?WorldStride.Frame(a.id,Mathf.FloorToInt(a.gait*4)%4):WorldCreatures.Pet(a.id);
            if(a.id<3)WorldPetRest.Animate(sr,a.id,!walking && !attack);
            sr.transform.localPosition=a.aim*(jump*.68f)+Vector3.up*(bounce+.20f*jump);
            sr.transform.localScale=Vector3.one*(p.form>0?1.11f:1);
            sr.color=p.form==1?new Color(.86f,1,.88f):p.form==2?new Color(1,.86f,1):Color.white;
        }
        void StartStrike(Ally a,Enemy e)
        {
            a.strike=.36f;
            Vector3 start=a.node.transform.position,end=e.node.transform.position;
            a.aim=(end-start).normalized;
            var color=a.id==1?new Color(.61f,.97f,.26f):a.id==2?new Color(1,.51f,.16f):new Color(.29f,.92f,1);
            for(int i=0;i<5;i++)
            {
                SpawnEffect(start,unitSquare,Vector2.one*(.18f-.023f*i),.18f+i*.028f);
                var fx=effects[effects.Count-1];
                fx.start=start;fx.end=end;fx.trail=true;
                fx.sprite.color=i==1?Color.white:color;
            }
        }
        void TickHit(HitEffect fx)
        {
            if(fx.node==null)return;
            float t=1-Mathf.Clamp01(fx.remaining/fx.life);
            if(fx.trail)
                fx.node.transform.position=Vector3.Lerp(fx.start,fx.end,t)+Vector3.up*(1.1f*t*(1-t));
            else
                fx.node.transform.localScale=fx.scale*(.64f+.65f*Mathf.Sin(t*Mathf.PI*.78f));
            var c=fx.sprite.color;
            c.a=Mathf.Min(1f,(1-t)*3f);
            fx.sprite.color=c;
        }
    }
}