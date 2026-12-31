using System;
using System.IO;
using UnityEngine;

namespace FirstRain.MeadowPreview
{
    public sealed class MeadowA : MonoBehaviour
    {
        // Positions use the artist's top-left coordinate system. The render camera faces +Z.
        const float W=1672, H=940;
        readonly Sprite[] art=new Sprite[12];
        readonly SpriteRenderer[] actors=new SpriteRenderer[6];
        readonly Transform[] shadows=new Transform[6];
        readonly Vector2[] pos={new Vector2(775,585),new Vector2(598,563),new Vector2(640,665),new Vector2(855,678),new Vector2(1210,387),new Vector2(1485,413)};
        readonly float[] heights={187,123,113,101,115,239};
        readonly int[] cells={0,2,3,4,5,6};
        readonly int[] cropIds={7,8,9,10,11};
        readonly float[] cropHeights={77,79,65,40,88};
        readonly int[] hp={3,8};
        readonly Vector2[] trail=new Vector2[100];
        readonly SpriteRenderer[] beds=new SpriteRenderer[20];
        readonly float[] ready=new float[20];
        readonly Vector2[] bedPositions=new Vector2[20];
        Sprite shade;
        int basket;
        float lastAttack, feedbackUntil;
        string feedback="";
        bool walking, reviewing, showHelp;
        int frame, crossed;
        GUIStyle label;
        static Vector3 World(Vector2 p) => new Vector3(p.x,H-p.y,0);

        SpriteRenderer Draw(string title,Sprite sprite,Vector2 point,float height,int order)
        {
            var obj=new GameObject(title);
            var sr=obj.AddComponent<SpriteRenderer>();
            sr.sprite=sprite;
            obj.transform.position=World(point);
            obj.transform.localScale=Vector3.one*(height/sprite.rect.height);
            sr.sortingOrder=order;
            return sr;
        }
        Transform Shadow(Vector2 p,float width,int order)
        {
            var sr=Draw("Ground shadow",shade,p,1,order);
            sr.color=new Color(.18f,.08f,.16f,.36f);
            sr.transform.localScale=new Vector3(width/32f,width*.2f/8f,1);
            return sr.transform;
        }
        void Awake()
        {
            reviewing=Array.IndexOf(Environment.GetCommandLineArgs(),"-meadowCapture")>=0;
            Application.targetFrameRate=60;
            if(!Application.isEditor && Screen.fullScreen) Screen.SetResolution(1280,720,FullScreenMode.Windowed);
            var cam=GetComponent<Camera>();
            cam.orthographic=true;
            cam.orthographicSize=H/2;
            cam.transform.position=new Vector3(W/2,H/2,-10);
            cam.transform.rotation=Quaternion.identity;
            var bg=Resources.Load<Texture2D>("MeadowA/Valley");
            var sheet=Resources.Load<Texture2D>("MeadowA/Cast");
            Debug.Log("Meadow sprites "+sheet.width+"x"+sheet.height+" map "+bg.width+"x"+bg.height);
            var backdrop=Draw("Applebrook",Sprite.Create(bg,new Rect(0,0,bg.width,bg.height),Vector2.one*.5f,1),new Vector2(W/2,H/2),H,-10);
            backdrop.transform.localScale=new Vector3(W/bg.width,H/bg.height,1);
            var alpha=sheet.GetPixels32();
            for(int i=0;i<12;i++)
            {
                int x0=sheet.width*(i%4)/4, x1=sheet.width*(1+i%4)/4;
                int y0=sheet.height*(2-i/4)/3, y1=sheet.height*(3-i/4)/3;
                int l=x1,r=x0,b=y1,t=y0;
                for(int y=y0;y<y1;y++) for(int x=x0;x<x1;x++)
                {
                    if(alpha[y*sheet.width+x].a<125) continue;
                    l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Max(t,y);b=Math.Min(b,y);
                }
                art[i]=Sprite.Create(sheet,new Rect(l,b,r-l+1,t-b+1),new Vector2(.5f,0),1,0,SpriteMeshType.FullRect);
            }
            var oval=new Texture2D(32,8,TextureFormat.RGBA32,false);
            oval.filterMode=FilterMode.Point;
            for(int y=0;y<8;y++) for(int x=0;x<32;x++)
                oval.SetPixel(x,y,(x-15.5f)*(x-15.5f)+16*(y-3.5f)*(y-3.5f)<252?Color.white:Color.clear);
            oval.Apply();
            shade=Sprite.Create(oval,new Rect(0,0,32,8),Vector2.one*.5f,1);
            for(int i=0;i<6;i++)
            {
                actors[i]=Draw(new[]{"小满","露珠兽","芽团鼠","炭尾貂","晶甲虫","旱壳龟"}[i],art[cells[i]],pos[i],heights[i],100);
                shadows[i]=Shadow(pos[i],heights[i]*(i==5?1.2f:.75f),1);
            }
            for(int i=0;i<trail.Length;i++) trail[i]=pos[0];
            for(int i=0;i<20;i++)
            {
                int row=i/4;
                var p=new Vector2(173+row*3+85*(i%4),542+row*74);
                bedPositions[i]=p;
                Shadow(p,63,0);
                beds[i]=Draw("Plot "+i,art[cropIds[row]],p,cropHeights[row],(int)p.y);
                if(row==3) ready[i]=Time.time+25+i;
            }
        }

        bool CanStand(Vector2 p)
        {
            if(p.x<140 || p.x>1590 || p.y<241 || p.y>853) return false;
            if(p.x>=1010 && p.x<=1265 && p.y>=518 && p.y<=581) return true;
            if(p.x>1190 && p.y<=406) return true;
            if(p.x>1340 && p.x<1535 && p.y<527) return true;
            if(p.x>1265 && p.x<1480 && p.y>=476 && p.y<610) return true;
            if(p.x>1000 && p.y<516 || p.x>1060 && p.y>581) return false;
            if(p.x<635 && p.y<416 || p.x<825 && p.y<293) return false;
            if(p.y<460 && p.x>850 || p.y<373 && p.x>727) return false;
            if(p.y>710 && p.x>562 && p.x<828) return false;
            return true;
        }

        void Say(string message)
        {
            feedback=message;
            feedbackUntil=Time.time+1.8f;
        }
        void Tend(int i)
        {
            if(i<0 || Vector2.Distance(pos[0],bedPositions[i])>185) { Say("走近田地再操作"); return; }
            if(ready[i]==0)
            {
                basket++;
                beds[i].enabled=false;
                ready[i]=-1;
                Say("收获入篮　·　再按 E 播种");
            }
            else if(ready[i]<0)
            {
                beds[i].enabled=true;
                beds[i].sprite=art[10];
                beds[i].transform.localScale=Vector3.one*(40/art[10].rect.height);
                ready[i]=Time.time+14;
                Say("种下新苗　·　按 E 浇水");
            }
            else
            {
                ready[i]=Mathf.Min(ready[i],Time.time+2);
                Say("浇水完成");
            }
        }
        void Move(Vector2 dir)
        {
            Vector2 p=pos[0], step=dir.normalized*(Time.deltaTime*300);
            if(CanStand(p+new Vector2(step.x,0))) p.x+=step.x;
            if(CanStand(p+new Vector2(0,step.y))) p.y+=step.y;
            pos[0]=p;
            walking=dir.sqrMagnitude>.01f;
            if(dir.x!=0) actors[0].flipX=dir.x<0;
            if(Vector2.Distance(p,trail[0])>9)
            {
                for(int i=trail.Length-1;i>0;i--) trail[i]=trail[i-1];
                trail[0]=p;
            }
            if(walking || trail[0]!=trail[99])
            {
                for(int i=1;i<=3;i++)
                {
                    Vector2 goal=trail[i*10];
                    if(trail[i*10]==trail[99]) goal+=new Vector2((i-2)*114, i==2?88:40);
                    Vector2 next=Vector2.MoveTowards(pos[i],goal,Time.deltaTime*355);
                    if(Mathf.Abs(goal.x-pos[i].x)>8) actors[i].flipX=goal.x<pos[i].x;
                    pos[i]=next;
                }
            }
        }
        void Update()
        {
            float now=Time.time;
            Vector2 dir=new Vector2((Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0),
                (Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0)-(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0));
            if(reviewing)
            {
                if(now<2f) return;
                frame++;
                dir=frame<=25?Vector2.zero:pos[0].y>552?Vector2.down:pos[0].x<1320?Vector2.right:Vector2.zero;
                if(frame==20)
                {
                    Debug.Log("Meadow display "+Screen.width+" x "+Screen.height+" "+Screen.fullScreenMode);
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath("Meadow-Farm.png"));
                }
                if(pos[0].x>=1320) crossed++;
                if(crossed==12) { ScreenCapture.CaptureScreenshot(Path.GetFullPath("Meadow-Bridge.png")); Debug.Log("Meadow landed at "+pos[0]); }
                if(crossed>=36 || now>18) Application.Quit();
            }
            Move(dir);
            if(Input.GetKeyDown(KeyCode.H)) showHelp=!showHelp;
            int closest=-1; float range=9999;
            bool clicking=Input.GetMouseButtonDown(0);
            Vector2 look=clicking?new Vector2(Input.mousePosition.x*W/Screen.width,H-Input.mousePosition.y*H/Screen.height):pos[0];
            for(int i=0;i<beds.Length;i++)
            {
                float d=Vector2.Distance(look,bedPositions[i]-new Vector2(0,clicking?31:0));
                if(d<range) {range=d;closest=i;}
                if(ready[i]>0 && now>=ready[i])
                {
                    ready[i]=0;
                    int row=i/4==3?1:i/4;
                    beds[i].sprite=art[cropIds[row]];
                    beds[i].transform.localScale=Vector3.one*(cropHeights[row]/beds[i].sprite.rect.height);
                }
            }
            if((clicking && range<52) || Input.GetKeyDown(KeyCode.E)) Tend(closest);
            pos[4].x=1210+Mathf.Sin(now*1.5f)*36;
            if(Input.GetKeyDown(KeyCode.F) && now-lastAttack>.3f)
            {
                lastAttack=now;
                int enemy=hp[0]>0 && Vector2.Distance(pos[0],pos[4])<192?0:hp[1]>0 && Vector2.Distance(pos[0],pos[5])<242?1:-1;
                if(enemy>=0)
                {
                    hp[enemy]--;
                    if(hp[enemy]==0)
                    {
                        actors[4+enemy].gameObject.SetActive(false);
                        shadows[4+enemy].gameObject.SetActive(false);
                        Say(enemy==0?"晶甲虫已退去":"旱壳龟已平静");
                    }
                    else Say((enemy==0?"晶甲虫":"旱壳龟")+"　剩余体力 "+hp[enemy]);
                }
                else Say("走近河岸的怪物");
            }
            actors[0].sprite=art[walking?((int)(now*7))%2:0];
            for(int i=0;i<actors.Length;i++)
            {
                var p=pos[i];
                float lift=i==0?(walking?Mathf.Abs(Mathf.Sin(now*19))*6:0):Mathf.Abs(Mathf.Sin(now*(i==5?1.5f:3f)+i))*(walking && i<4?10:3);
                actors[i].transform.position=World(p-new Vector2(0,lift));
                actors[i].sortingOrder=(int)p.y+5;
                shadows[i].position=World(p+new Vector2(0,-4));
            }
        }

        void OnGUI()
        {
            if(label==null)
            {
                label=new GUIStyle(GUI.skin.label){font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},16),fontSize=16,alignment=TextAnchor.MiddleCenter};
                label.normal.textColor=new Color(1,.96f,.80f);
            }
            string text=feedbackUntil>Time.time?feedback:showHelp?"WASD 移动    E 收获 / 播种 / 浇水    F 攻击    H 收起":"初雨  ·  春日     |     收成  "+basket+"     |     H 帮助";
            float w=label.CalcSize(new GUIContent(text)).x+36;
            var box=new Rect(Screen.width-w-19,16,w,36);
            GUI.color=new Color(.18f,.12f,.11f,.87f);
            GUI.DrawTexture(box,Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.Label(box,text,label);
        }
    }
}