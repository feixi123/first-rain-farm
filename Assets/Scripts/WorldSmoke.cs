using UnityEngine;
using System.IO;
namespace FirstRain
{
    // Standalone integration check: WorldGame disables persistence for this run.
    public sealed class WorldSmoke : MonoBehaviour
    {
        int frame;
        void Require(bool pass, string action)
        {
            if(pass) return;
            Debug.LogError("Smoke failed: "+action);
            Application.Quit(2);
        }
        void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(Application.temporaryCachePath, name+".png"));
        void Update()
        {
            var g=WorldGame.Instance;
            var s=g.State;
            switch(++frame)
            {
                case 30:
                    Debug.Log("Smoke display "+Screen.width+"x"+Screen.height+" "+Screen.fullScreenMode+" output "+Application.temporaryCachePath);
                    Require(!Screen.fullScreen,"window");
                    Shot("Farm");
                    break;
                case 50:
                    g.TryInvitePet(1);
                    Require(s.pets[1].inTeam,"pet");
                    g.PlayerTransform.position=new Vector3(7,8,0);
                    Require(g.TryTill() && g.TryPlant() && g.TryWater(),"farming");
                    g.Sleep();
                    Require(g.TryHarvest() && s.produce[0]>=2,"harvest");
                    int money=s.coins;
                    g.SellProduce(0);
                    Require(s.coins>money && s.produce[0]==0,"sale");
                    g.AcceptQuest();
                    g.PlayerTransform.position=new Vector3(21,9,0);
                    g.TryInteract();
                    Require(s.area==1,"river");
                    g.PlayerTransform.position=new Vector3(20,14,0);
                    g.TryInteract(); g.TryInteract(); g.Sleep(); g.TryInteract();
                    Require(s.riverClues==3,"investigation");
                    break;
                case 100:
                    Require(WorldCombat.Instance.BossActive,"boss");
                    Shot("River");
                    break;
                case 125:
                    g.PlayerTransform.position=new Vector3(25,11,0);
                    g.TryInteract();
                    g.PlayerTransform.position=new Vector3(5,8,0);
                    int stone=s.stone;
                    Require(s.area==2 && g.TryDig() && s.stone>stone,"dig");
                    g.SelectTool(3);
                    break;
                case 170:
                    Shot("Mine");
                    break;
                case 195:
                    g.PlayerTransform.position=new Vector3(2,11,0);
                    g.TryInteract();
                    Require(s.area==1,"exit cave");
                    Debug.Log("Smoke completed");
                    Application.Quit();
                    break;
            }
        }
    }
}