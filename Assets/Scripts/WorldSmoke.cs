using UnityEngine;
using System.IO;

namespace FirstRain
{
    public partial class WorldGame
    {
        internal void CheckPersistence()
        {
            if(!savePath.StartsWith(Application.temporaryCachePath) || !Path.GetFileName(savePath).StartsWith("FirstRainTest-")) return;
            Save();
            State.stone=-1;
            Load();
            PrepareExpedition();
        }
    }
    public sealed partial class WorldCombat
    {
        bool skipFinish;
        internal void CheckRound()
        {
            skipFinish=true;
            lane=(duel.intentRow+1)%3;Command(3);Command(1);NextRound();
            skipFinish=false;
        }
    }
    // Uses a unique temporary save and never opens the player's farm.
    public sealed class WorldSmoke : MonoBehaviour
    {
        int frame;
        bool phaseTwo;
        float readyAt;
        void Start(){ readyAt=Time.realtimeSinceStartup+1.25f; }
        void Require(bool pass,string action)
        {
            if(pass)return;
            Debug.LogError("Smoke failed: "+action);
            enabled=false;Application.Quit(2);
            throw new System.Exception(action);
        }
        void Shot(string name)=>ScreenCapture.CaptureScreenshot(Path.Combine(Application.temporaryCachePath,name+".png"));
        void Update()
        {
            var g=WorldGame.Instance;
            var s=g.State;
            var fight=WorldCombat.Instance;
            void Go(int x,int y){g.PlayerTransform.position=new Vector3(x,y,0);}
            if (frame == 0 && Time.realtimeSinceStartup < readyAt) return;
            switch(++frame)
            {
                case 30:
                    Debug.Log("Smoke display "+Screen.width+"x"+Screen.height+" "+Screen.fullScreenMode+" output "+Application.temporaryCachePath);
                    Require(!Screen.fullScreen,"window");
                    Require(g.IsWalkable(new Vector2(16,10)) && g.IsWalkable(new Vector2(8,12)),"door and market access");
                    Shot("Farm");break;
                case 45:
                    g.TryInvitePet(1); Require(s.pets[1].inTeam,"invitation");
                    Go(7,8);
                    Require(g.TryTill() && g.TryPlant() && g.TryWater() && g.TryFertilize(),"cultivate");
                    g.AssignPetWork(1);
                    s.plots[7*24+7].weeds=true;
                    Require(g.TryWeed(),"weed");
                    g.Sleep();
                    Require(g.TryHarvest() && s.produce[0]>=2 && s.pets[1].bond>0,"harvest");
                    int money=s.coins;g.SellProduce(0);
                    Require(s.coins>money && s.produce[0]==0,"sale");
                    Go(8,10);Require(g.TryHarvest() && g.TryPrune(),"berry regrowth");
                    s.produce[2]=2;s.traitCounts[12]=1;
                    g.CraftSupply(2);Require(s.boostedSupplies[2]==1,"boosted jam");
                    int bond=s.pets[1].bond;g.GivePetJam(1);Require(s.pets[1].bond>bond,"gift");
                    for(int i=0;i<6;i++){s.produce[Catalog.supplyCrop[i]]=2;g.CraftSupply(i);}
                    s.playerHp=43;fight.UseSupply(1);Require(s.playerHp>43,"food");
                    g.GetComponent<WorldHUD>().PreviewWorkshop();break;
                case 54: Shot("Workshop");break;
                case 65:
                    g.GetComponent<WorldHUD>().PreviewWorkshop();
                    g.AcceptQuest();Go(21,9);g.TryInteract();Require(s.area==1,"river");
                    for(int x=12;x<=25;x++)Require(g.IsWalkable(new Vector2(x,11)),"bridge and mine approach");
                    Go(20,14);g.TryInteract();g.TryInteract();g.Sleep();g.TryInteract();
                    Require(s.riverClues==3,"investigation");
                    Go(26,11);break;
                case 101:
                    Require(fight.BossActive,"boss");Shot("River");break;
                case 108:
                    Require(fight.StartDuel(),"tactics");
                    fight.UseSupply(3);fight.NextRound();break;
                case 115:Shot("Battle");break;
                case 126:
                    for(int n=0;n<36 && fight.Tactical;n++){
                        fight.CheckRound();
                        phaseTwo|=fight.BossPhase==2;
                    }
                    Require(phaseTwo && s.bossPacified && !s.bossRecruited,"two phases");
                    Go(25,11);g.TryInteract();Go(5,8);
                    int stone=s.stone;
                    Require(s.area==2 && g.TryDig() && s.stone>stone,"dig");
                    g.SelectTool(3);break;
                case 151:Shot("Mine");break;
                case 160:
                    Go(25,15);g.TryInteract();Require(s.caveFloor==2,"floor two");
                    Go(10,11);Require(g.TryDig(),"second floor vein");
                    g.CheckPersistence();Require(g.State.caveFloor==2 && g.State.stone>0 && g.State.caveTiles[10*32+10]==1,"save reload");
                    break;
                case 186:Shot("Mine2");break;
                case 194:Go(25,15);g.TryInteract();Go(24,14);Require(s.caveFloor==3,"floor three");break;
                case 229:Shot("Mine3");break;
                case 233: Require(fight.StartDuel(),"cave fight");break;
                case 240: Shot("Dragon");break;
                case 248:
                    for(int i=0;i<24 && fight.Tactical;i++)fight.CheckRound();
                    Require(s.dragonDefeated,"guardian");Go(25,15);g.TryInteract();Require(s.altarClaimed,"altar");
                    Go(2,11);g.TryInteract();Require(s.caveFloor==2 && s.caveTiles[10*32+10]==1,"return floor two");
                    Go(2,11);g.TryInteract();Require(s.caveFloor==1 && s.caveTiles[7*32+5]==1,"return floor one");
                    Go(2,11);g.TryInteract();Require(s.area==1,"exit cave");
                    g.EnterFarm();g.BuildPond();s.produce[6]=1;s.produce[3]=2;
                    g.RestoreRiver();g.TryRecruitBoss();
                    Require(s.riverRestored && s.pets[3].owned && s.unlocked[7],"restoration and recruitment");
                    Debug.Log("Smoke completed: farming, workshop, gift, tactics, both phases, three mine floors, save reload, altar, restoration and recruitment");
                    Application.Quit();break;
            }
        }
    }
}