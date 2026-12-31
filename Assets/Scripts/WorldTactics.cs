using UnityEngine;
namespace FirstRain
{
    public partial class WorldPet { public int xp; }
    public sealed partial class WorldCombat
    {
        CombatData duel;
        Enemy opponent;
        int chosen, lane;
        float shieldTime, skillTime, valveTime;
        public bool Tactical => duel!=null;
        public bool Threatened { get {
            if(Tactical) return true;
            foreach(var e in enemies) if(e.node!=null && Vector2.Distance(world.PlayerTransform.position,e.node.transform.position)<5f) return true;
            return false;
        }}
        static readonly string[] monsterKeys={"chomper","spider","","bat","dragon"};
        static readonly string[] monsterNames={"枯叶花","岩穴蛛","旱壳龟","夜翼蝠","晶翼龙"};
        static readonly string[] partnerKeys={"blue_slime","mushroom","ember_slime"};
        Sprite EnemyFrame(int kind) => kind==2?RiverGuardian.SpriteFor(true):world.WorldSprite("Battle/"+monsterKeys[kind]+"_idle"+(1+(int)(Time.time*4)%3));
        void TickEffects()
        {
            shieldTime=Mathf.Max(0,shieldTime-Time.deltaTime);
            skillTime=Mathf.Max(0,skillTime-Time.deltaTime);
            valveTime=Mathf.Max(0,valveTime-Time.deltaTime);
            foreach(var e in enemies)
            {
                e.renderer.sprite=EnemyFrame(e.kind);
                if(e.kind==2 && e.phase==2 && e.windup<=0) e.renderer.color=new Color(.65f,.9f,1);
            }
            foreach(var a in allies) if(a.id<3)
            {
                var sr=a.node.GetComponent<SpriteRenderer>();
                sr.sprite=world.WorldSprite("Battle/"+partnerKeys[a.id]+"_idle"+(1+(int)(Time.time*4+a.id)%3));
                var p=world.State.pets[a.id];
                sr.color=p.form==1?new Color(.82f,1,.87f):p.form==2?new Color(1,.83f,1):Color.white;
                sr.transform.localScale=Vector3.one*(p.form==0?1:1.17f);
            }
        }
        public void RiverAmbush()
        {
            if(activeArea==1 && enemies.Count<5) SpawnEnemy(0,new Vector2(23,14));
        }
        void TeamSkill()
        {
            if(world.CurrentArea==0 || allies.Count==0 || !Threatened){world.Say("带上伙伴，在敌人附近按 G 发动协同技。");return;}
            if(skillTime>0){world.Say("协同技还需 "+Mathf.CeilToInt(skillTime)+" 秒。");return;}
            skillTime=8;
            foreach(var a in allies)
            {
                if(a.id==0 || a.id==3) wetTimer=6;
                if(a.id==3 || (a.id==0 && world.State.pets[0].form==2)) shieldTime=4;
                SpawnEffect(a.node.transform.position,world.WorldSprite(a.id==1?"bush_small":a.id==2?"Battle/campfire":"Battle/watering_drop"),Vector2.one,.55f);
                foreach(var e in enemies.ToArray()) if(Vector2.Distance(world.PlayerTransform.position,e.node.transform.position)<5f)
                {
                    if(a.id==1) e.slow=3;
                    if(a.id==2) e.burn=4;
                    DamageEnemy(e,7+world.State.pets[a.id].level*2,false);
                }
            }
            if(enemies.Count>0 && !world.State.bossPacified) world.Say("伙伴发动协同技！8 秒后可再次使用。");
        }
        void Valve()
        {
            if(world.CurrentArea!=1 || Vector2.Distance(world.PlayerTransform.position,new Vector2(23,12))>3f){world.Say("水阀在矿洞西侧，靠近木桶按 R。");return;}
            if(valveTime>0){world.Say("水阀正在蓄水。");return;}
            valveTime=14; wetTimer=8;
            foreach(var e in enemies) e.slow=2;
            SpawnEffect(new Vector2(23,12),splashSprite,Vector2.one*3,.8f);
            world.Say("水阀放水，旱壳龟的干裂防护削弱 8 秒。");
        }
        public void UseSupply(int id)
        {
            if(id<0 || id>=6 || id==2) return;
            if(!Tactical && (id==0 || id==1 || id==5)){world.UseHealingSupply(id);return;}
            if(world.CurrentArea==0){world.Say("这种补给要在野外使用。");return;}
            if(Tactical && !CanAct()) return;
            var s=world.State;
            bool boosted=s.boostedSupplies[id]>0;
            if(!boosted && s.supplies[id]<=0){world.Say("请先在制作台备好"+Catalog.supplyNames[id]);return;}
            if(boosted) s.boostedSupplies[id]--; else s.supplies[id]--;
            if(Tactical)
            {
                var pet=duel.team[chosen];
                int extra=boosted?8:0;
                if(id==0 || id==1) pet.hp=Mathf.Min(pet.maxHp,pet.hp+(id==0?10:17)+extra);
                if(id==3) TerrainAt(lane,1,boosted?3:2);
                if(id==4){pet.guarding=true;pet.strongGuard=boosted;}
                if(id==5) foreach(var p in duel.team) p.hp=Mathf.Min(p.maxHp,p.hp+8+extra);
                pet.acted=true;
            }
            else if(id==3){wetTimer=boosted?12:7;foreach(var e in enemies)e.slow=2;SpawnEffect(world.PlayerTransform.position,splashSprite,Vector2.one*2,.75f);}
            else if(id==4) shieldTime=boosted?14:8;
            world.Say("使用"+(boosted?"精选":"")+Catalog.supplyNames[id]+(Tactical?"":id==3?"，敌人减速，干裂防护削弱。":"，受到的伤害降低。"));
            world.Save();
        }
        public bool StartDuel()
        {
            if(Tactical || world.InputBlocked || world.CurrentArea==0) return false;
            Enemy target=null;
            float radius=6.8f;
            foreach(var e in enemies)
            {
                float d=Vector2.Distance(e.node.transform.position,world.PlayerTransform.position);
                if(d<radius){target=e;radius=d;}
            }
            if(target==null){world.Say("靠近敌人再按 T 进入战术对战。");return false;}
            var battle=new CombatData {boss=target.kind==2,enemyHp=target.hp,enemyMaxHp=target.maxHp,phase=target.phase,intentRow=Random.Range(0,3)};
            for(int i=0;i<4;i++){
                var p=world.State.pets[i];if(!p.owned || !p.inTeam) continue;
                int hp=34+p.level*7;
                battle.team.Add(new CombatPet{id=i,row=battle.team.Count,hp=hp,maxHp=hp});
            }
            if(battle.team.Count==0){world.Say("按 P 编入伙伴后再指挥战斗。");return false;}
            duel=battle;opponent=target;chosen=0;lane=0;
            if(wetTimer>0) for(int i=0;i<3;i++) TerrainAt(i,1,2);
            world.InputBlocked=true;
            world.Say("选择伙伴和目标路线。每回合可移动一次、行动一次。红色为敌方攻击预告。");
            return true;
        }
        void TerrainAt(int row,int type,int turns){duel.terrain[row]=type;duel.terrainTurns[row]=turns;}
        bool CanAct()
        {
            var p=duel.team[chosen];
            if(p.hp>0 && !p.acted)return true;
            world.Say("请选择还能行动的伙伴，或结束回合。");return false;
        }
        public void Command(int action)
        {
            if(!Tactical) return;
            var p=duel.team[chosen];
            if(action==3){
                if(p.moved || p.hp<=0){world.Say("本回合不能再次换路。");return;}
                p.row=lane;p.moved=true;world.Say("已移到"+routes[lane]);return;
            }
            if(!CanAct())return;
            p.acted=true;
            if(action==2){p.guarding=true;world.Say("本回合防御，受到的伤害减半。");return;}
            var partner=world.State.pets[p.id];
            int power=10+partner.level*3+(partner.personality==2 && p.hp<=p.maxHp/2?4:0);
            int element=p.id==3?1:p.id+1;
            if(action==1)
            {
                power+=p.id==2?8:5;
                TerrainAt(lane,element,partner.form==1?3:2);
                if(p.id==3)for(int i=0;i<3;i++)TerrainAt(i,1,2);
                if(partner.form==2){if(p.id==0)p.guarding=true;else power+=4;}
            }
            if(p.row==lane)power+=3;
            if(duel.terrain[lane]==element)power+=5;
            if(duel.boss && duel.phase==1 && duel.terrain[lane]!=1)power-=4;
            int last=opponent.phase;
            DamageEnemy(opponent,power,false);
            if(opponent.hp==0){EndDuel(true);return;}
            duel.enemyHp=opponent.hp;duel.phase=opponent.phase;
            if(last!=duel.phase){for(int i=0;i<3;i++)TerrainAt(i,1,3);world.Say("急流涌出！回合结束时全队向下移动一路。");}
            else world.Say(WorldCatalog.PetNames[p.id]+"造成 "+power+" 点伤害。");
        }
        public void NextRound()
        {
            if(!Tactical)return;
            int row=duel.intentRow;
            bool alive=false;
            foreach(var p in duel.team)
            {
                if(p.row==row && p.hp>0){
                    int damage=duel.boss?(duel.phase==2?17:15):opponent.kind==4?16:10;
                    if(p.guarding)damage/=p.strongGuard?4:2;
                    if(duel.terrain[row]==2)damage-=4;
                    if(world.State.pets[p.id].personality==3)damage-=3;
                    p.hp=Mathf.Max(0,p.hp-Mathf.Max(1,damage));
                }
                if(p.hp>0) alive=true;
                if(duel.phase==2 && p.hp>0)p.row=(p.row+1)%3;
                p.moved=p.acted=p.guarding=p.strongGuard=false;
            }
            if(!alive){EndDuel(false);return;}
            for(int i=0;i<3;i++)
            {
                if(duel.terrain[i]==3) DamageEnemy(opponent,3,false);
                if(opponent.hp==0){EndDuel(true);return;}
                if(duel.terrainTurns[i]>0 && --duel.terrainTurns[i]==0)duel.terrain[i]=0;
            }
            duel.enemyHp=opponent.hp;duel.phase=opponent.phase;
            duel.round++;duel.intentRow=Random.Range(0,3);
            chosen=duel.team.FindIndex(p=>p.hp>0);lane=duel.team[chosen].row;
            world.Say("敌方刚攻击"+routes[row]+"，下一次瞄准"+routes[duel.intentRow]+"。"+(duel.phase==2?"急流推动了全队。":""));
        }
        void EndDuel(bool victory)
        {
            world.InputBlocked=false;duel=null;opponent=null;
            if(!victory){world.PlayerTransform.position=new Vector3(2,11,0);RebuildArea();world.Say("已撤回入口，保留材料与经验。");}
            hurtCooldown=1.2f;world.Save();
        }
    }
}