using UnityEngine;
namespace FirstRain
{
    public sealed partial class WorldCombat
    {
        static readonly string[] routes={"上路","中路","下路"};
        static readonly string[] fields={"草地","湿地","藤蔓","火区"};
        static readonly string[] cast={"涌泉","藤缚","火尾","潮涌"};
        GUIStyle caption,headline;
        readonly Color rim=new Color(.8f,.52f,.31f), oak=new Color(.2f,.13f,.12f), amber=new Color(1,.8f,.38f);
        void EdgeBox(Rect r,Color color,Color outline){
            DuelFill(r,outline);
            DuelFill(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),color);
        }
        bool Choice(int x,int y,int width,string title,bool selected=false,bool enabled=true)
        {
            var r=new Rect(x,y,width,43);
            bool hover=r.Contains(Event.current.mousePosition);
            EdgeBox(r,!enabled?new Color(.22f,.19f,.21f):selected?new Color(.21f,.41f,.34f):hover?new Color(.48f,.3f,.19f):new Color(.33f,.21f,.16f),selected||hover&&enabled?amber:rim);
            GUI.Label(r,title,caption);
            return pendingResult==0 && enabled && (x==1004 || DuelMotionProgress()<0) && GUI.Button(r,"",GUIStyle.none);
        }
        void OnGUI()
        {
            if(!Tactical)return;
            if(caption==null){
                var font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},18);
                caption=new GUIStyle(GUI.skin.label){font=font,fontSize=17,alignment=TextAnchor.MiddleCenter};
                caption.normal.textColor=new Color(1,.93f,.76f);
                headline=new GUIStyle(caption){fontSize=23,fontStyle=FontStyle.Bold};
                headline.normal.textColor=amber;
            }
            GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
            DuelFill(new Rect(0,0,1280,720),new Color(.035f,.055f,.09f,.69f));
            EdgeBox(new Rect(122,24,1036,669),oak,rim);
            GUI.Label(new Rect(143,35,440,38),monsterNames[opponent.kind]+"   "+duel.enemyHp+" / "+duel.enemyMaxHp+"     第 "+duel.round+" 回合",headline);
            GUI.Label(new Rect(565,35,400,38),"敌方瞄准 "+routes[duel.intentRow]+(duel.boss?(duel.phase==2?"   急流 · 回合结束向下推移":"   干裂 · 湿地可破防"):"   换路可躲避"),caption);
            if(Choice(1004,37,130,"撤退  Esc")){ EndDuel(false);return; }
            GUI.Label(new Rect(145,78,990,32),world.Notice,caption);
            DrawDuelStage(new Rect(140,115,1000,350),duel,chosen,lane);
            for(int i=0;i<3;i++){
                int y=155+i*110;
                if(Choice(153,y,76,routes[i],lane==i))lane=i;
                string effect=duel.terrain[i]>0?fields[duel.terrain[i]]+" "+duel.terrainTurns[i]+" 回合":(world.CurrentArea==2?"岩地":"草地");
                if(Choice(674,y,119,effect,lane==i))lane=i;
                if(i==duel.intentRow){DuelFill(new Rect(838,y,108,40),new Color(.57f,.13f,.09f));GUI.Label(new Rect(838,y,108,40),"攻击预告",caption);}
            }
            for(int i=0;i<duel.team.Count;i++){
                var p=duel.team[i];
                if(Choice(143+252*i,478,245,WorldCatalog.PetNames[p.id]+"  "+p.hp+"/"+p.maxHp+(p.acted?"  已行动":""),chosen==i,p.hp>0)){chosen=i;lane=p.row;}
            }
            if(Choice(925,478,210,"结束回合",true)){ NextRound();return; }
            var unit=duel.team[chosen];
            bool active=unit.hp>0&&!unit.acted;
            if(Choice(143,531,240,"移到"+routes[lane],false,!unit.moved&&unit.hp>0))Command(3);
            if(Choice(391,531,240,"普通攻击",false,active)){Command(0);return;}
            if(Choice(639,531,240,cast[unit.id]+"  ·  "+routes[lane],false,active)){Command(1);return;}
            if(Choice(887,531,248,"防御",false,active))Command(2);
            for(int i=0;i<5;i++){
                int id=i<2?i:i+1;
                int n=world.State.supplies[id]+world.State.boostedSupplies[id];
                if(Choice(143+199*i,584,193,Catalog.supplyNames[id]+" ×"+n,false,active&&n>0))UseSupply(id);
            }
            GUI.Label(new Rect(137,635,1000,40),"点击路线选定技能目标，再点移动可换路。  湿地增强水系  ·  藤蔓减伤  ·  火区持续灼烧",caption);
        }
    }
}