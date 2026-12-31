using UnityEngine;
using System.IO;

namespace FirstRain
{
    public sealed partial class WorldCombat
    {
        internal void PreviewAction(int pet)
        {
            if(!Tactical)return;
            chosen=pet;lane=duel.team[pet].row;
            Command(1);
        }
        internal void PreviewLeave(){if(Tactical)EndDuel(false);}
    }

    // Opt-in capture mode. WorldGame has already selected a unique temporary save before this is added.
    public sealed class WorldReel : MonoBehaviour
    {
        int frame=-192;
        string folder;
        void Start()
        {
            Time.captureFramerate=24;
            folder=Path.Combine(Application.temporaryCachePath,"Reel-"+System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            Debug.Log("Reel folder "+folder);
        }
        void Update()
        {
            var g=WorldGame.Instance;
            var s=g.State;
            var c=WorldCombat.Instance;
            void Go(float x,float y){g.PlayerTransform.position=new Vector3(x,y,-.2f);}
            int f=frame++;
            switch(f){
                case -189:
                    for(int i=0;i<3;i++){s.visitReady[i]=true;g.TryInvitePet(i);}
                    Go(12.5f,9);g.Say("苔芽谷 · 初雨");break;
                case -82:g.reelMove=Vector2.right;break;
                case -58:g.reelMove=Vector2.left;break;
                case -16:g.reelMove=Vector2.zero;g.FaceDown();Go(10,9);break;
                case 10:g.SelectTool(1);g.TryPlant();break;
                case 26:g.SelectTool(2);g.TryWater();break;
                case 45:Go(9,10);g.SelectTool(5);g.TryHarvest();break;
                case 66:g.GetComponent<WorldHUD>().PreviewPets();break;
                case 94:
                    g.GetComponent<WorldHUD>().PreviewPets();
                    g.AcceptQuest();s.riverClues=3;g.EnterRiver();Go(23.5f,11);break;
                case 140:c.Attack();break;
                case 156:Go(25.7f,11);break;
                case 158:if(!c.StartDuel())Debug.LogError("Reel duel missing");break;
                case 171:c.PreviewAction(0);break;
                case 192:c.PreviewAction(1);break;
                case 212:c.PreviewAction(2);break;
                case 233:c.NextRound();break;
                case 263:c.PreviewLeave();g.EnterCave();Go(5,8);g.SelectTool(3);break;
                case 277:g.TryDig();break;
                case 298:Go(7,11);break;
                case 333:Go(25,15);g.TryInteract();Go(8,11);break;
                case 365:Go(25,15);g.TryInteract();Go(21.5f,14);break;
                case 401:c.Attack();break;
                case 425:Debug.Log("Reel completed");Application.Quit();return;
            }
            if(f>=-144 && f<420) ScreenCapture.CaptureScreenshot(Path.Combine(folder,(f+144).ToString("D4")+".png"));
        }
    }
}