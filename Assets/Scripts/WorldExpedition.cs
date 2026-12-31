using UnityEngine;
using System;

namespace FirstRain
{
    public partial class WorldState
    {
        public int storedWater;
        public int[] mineLevels;
        public bool dragonDefeated, altarClaimed;
        public int[] ore = new int[3];
        public bool[] gathered = new bool[3];
    }

    public partial class WorldGame
    {
        public Sprite WorldSprite(string key) => Art(key,"#8fb85b");
        const int Cells=WildW*WildH;
        void PrepareExpedition()
        {
            NormalizeFarmState();
            if(State.ore==null || State.ore.Length!=3)State.ore=new int[3];
            if(State.gathered==null || State.gathered.Length!=3)State.gathered=new bool[3];
            if(State.mineLevels==null || State.mineLevels.Length!=3*Cells){
                State.caveFloor=1;
                State.mineLevels=new int[Cells*3];
                for(int floor=1;floor<=3;floor++)
                {
                    int start=(floor-1)*Cells;
                    for(int y=0;y<WildH;y++)for(int x=0;x<WildW;x++){
                        bool cave=(x>=1 && x<=7 && y>=8 && y<=14) ||
                           (x>=12 && x<=17 && y>=8 && y<=13) ||
                           (x>=21 && x<=28 && y>=12 && y<=17) ||
                           (x>=7 && x<=12 && y>=10 && y<=11) ||
                           (x>=17 && x<=21 && y>=11 && y<=12) ||
                           (x>=9 && x<=13 && y>=14+floor && y<=17+floor) ||
                           (x>=15 && x<=19 && y>=2+floor && y<7);
                        int i=y*WildW+x;
                        int kind=floor==1?State.caveTiles[i]:(Roll(100)<7+floor*2?2:0);
                        if(cave)kind=1;
                        if(floor>1 && (x==8+floor && y>=10 && y<=11 || x==19 && y>=11 && y<=12))kind=2;
                        State.mineLevels[start+i]=kind;
                    }
                }
                Array.Copy(State.mineLevels,State.caveTiles,Cells);
            }
            State.caveFloor=Mathf.Clamp(State.caveFloor,1,3);
            if(State.version<2){State.version=2;if(State.compost<=0)State.compost=2;}
        }
        void SwitchFloor(int next)
        {
            if(next==0){ExitCave();return;}
            if(next==4)
            {
                if(!State.dragonDefeated){Say("先击退晶翼龙，才能唤醒祭坛。");return;}
                if(State.altarClaimed){Say("祭坛已点亮。沿西侧通道返回。");return;}
                State.altarClaimed=true;State.coins+=120;State.seeds[6]+=4;State.unlocked[6]=true;
                Say("祭坛赠予 120 金币和 4 粒苔瓜种子。",true);return;
            }
            bool down=next>State.caveFloor;
            Array.Copy(State.caveTiles,0,State.mineLevels,(State.caveFloor-1)*Cells,Cells);
            State.caveFloor=next;
            Array.Copy(State.mineLevels,(next-1)*Cells,State.caveTiles,0,Cells);
            ChangeArea(2,down?new Vector2(2,11):new Vector2(25,15));
            Say(next==3?"紫晶深窟 · 到东北方挑战晶翼龙，唤醒祭坛。":"矿洞 "+next+" 层 · 向东破开矿脉，再向北寻找楼梯。");
        }
        void OreReward(int x,int y)
        {
            int pattern=Pattern(x,y)+State.caveFloor*37;
            int id=State.caveFloor==1?(pattern%3==0?0:1):State.caveFloor==2?(pattern%4==0?0:2):(pattern%5==0?1:2);
            State.ore[id]++;
            int value=(id+1)*5;
            State.coins+=value;
            Say("挖得"+new[]{"铜矿","银矿","紫晶"}[id]+"，矿商付给你 "+value+" 金币，另获 3 石头。",true);
        }
        void Survey()
        {
            int w=1+Roll(2),s=1+Roll(2); State.wood+=w; State.stone+=s;
            int encounter=Roll(100);
            string eventName;
            if(encounter<60 && !State.bossPacified){
                WorldCombat.Instance.RiverAmbush();eventName="惊动了枯叶花！";
            } else if(encounter<85){State.coins+=12;eventName="旧钱袋 +12 金币";}
            else {State.seeds[5]+=2;eventName="漂来的金盏花种子 ×2";}
            Say(eventName+"   木材 +"+w+"  石头 +"+s+(State.questAccepted?"   线索 "+State.riverClues+"/3":""),true);
        }
        static readonly Vector2[] sites={new Vector2(8,13),new Vector2(13,8),new Vector2(26,16)};
        bool RiverPickup()
        {
            for(int i=0;i<sites.Length;i++)if(!State.gathered[i] && Vector2.Distance(PlayerTransform.position,sites[i])<1.6f){
                State.gathered[i]=true;
                int seed=Roll(3);int coins=4+Roll(10);
                State.coins+=coins;State.seeds[seed]++;
                Say("漂流木箱里有 "+coins+" 金币和一粒"+WorldCatalog.CropNames[seed]+"种子。",true);
                BuildMap();return true;
            }
            return false;
        }
        void UpdateCare()
        {
            if(InputBlocked||State.area!=0)return;
            if(Input.GetKeyDown(KeyCode.Z) && TryFertilize())PlayTool(7);
            if(Input.GetKeyDown(KeyCode.X) && TryWeed())PlayTool(8);
            if(Input.GetKeyDown(KeyCode.C) && TryPrune())PlayTool(9);
        }
    }
}