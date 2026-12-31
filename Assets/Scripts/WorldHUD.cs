using System;
using UnityEngine;

namespace FirstRain
{
    /// <summary>俯视角世界的常驻 HUD。窗口不替换世界场景，只暂时暂停输入。</summary>
    public sealed class WorldHUD : MonoBehaviour
    {
        private enum Window { None, Bag, Pets, Journal, Shop }
        private WorldGame world;
        private WorldCombat battle;
        private Window window;
        private GUIStyle label;
        private GUIStyle small;
        private GUIStyle heading;
        private GUIStyle button;
        private GUIStyle activeButton;
        private Texture2D plain;
        private Texture2D normalButton;
        private Texture2D highlightButton;
        private Texture2D[] toolIcons;
        private float hintTimer;
        private string hint = "";
        private readonly Color ink = new Color(.18f,.125f,.135f,.95f);
        private readonly Color deep = new Color(.31f,.205f,.18f);
        private readonly Color wood = new Color(.25f,.16f,.14f);
        private readonly Color border = new Color(.78f,.51f,.29f);
        private readonly Color ivory = new Color(0.96f, 0.93f, 0.81f);
        private readonly Color gold = new Color(0.93f, 0.77f, 0.40f);
        private readonly Color aqua = new Color(0.35f, 0.69f, 0.75f);
        private readonly Color coral = new Color(0.87f, 0.45f, 0.34f);

        private void Awake()
        {
            world = WorldGame.Instance;
        }

        public void OpenShop() { Toggle(Window.Shop); }

        private void OnDestroy()
        {
            if (world != null) world.InputBlocked = false;
        }

        private void Update()
        {
            if (world == null) world = WorldGame.Instance;
            if (battle == null) battle = WorldCombat.Instance;
            if (world == null || world.State == null) return;
            if (hintTimer > 0f) hintTimer -= Time.unscaledDeltaTime;
            if (Input.GetKeyDown(KeyCode.Escape)) Toggle(Window.None);
            if (Input.GetKeyDown(KeyCode.B)) Toggle(Window.Bag);
            if (Input.GetKeyDown(KeyCode.P)) Toggle(Window.Pets);
            if (Input.GetKeyDown(KeyCode.J)) Toggle(Window.Journal);
            if (window == Window.None)
            {
                KeyCode[] keys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6 };
                for (int i = 0; i < keys.Length; i++) if (Input.GetKeyDown(keys[i])) world.SelectTool(i);
                if (Input.GetKeyDown(KeyCode.Q)) CycleSeed();
                if (Input.GetKeyDown(KeyCode.F) && battle != null) battle.Attack();
            }
            world.InputBlocked = window != Window.None;
        }

        private void Toggle(Window next)
        {
            window = window == next ? Window.None : next;
            hintTimer=0;
            if (world != null) world.InputBlocked = window != Window.None;
        }

        private void CycleSeed()
        {
            int current = world.SelectedSeed;
            for (int step = 1; step <= 8; step++)
            {
                int candidate = (current + step) % 8;
                if (!world.State.unlocked[candidate]) continue;
                world.SelectSeed(candidate);
                ShowHint("已选择 " + WorldCatalog.CropNames[candidate] + " 种子");
                return;
            }
        }

        private void ShowHint(string text)
        {
            hint = text;
            hintTimer = 2.5f;
        }

        private Texture2D Solid(Color color)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, color);
            tex.filterMode = FilterMode.Point;
            tex.Apply();
            return tex;
        }

        private void EnsureStyles()
        {
            if (plain != null) return;
            plain = Solid(Color.white);
            normalButton = Solid(deep);
            highlightButton = Solid(new Color(.27f,.42f,.31f));
            Font font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Noto Sans CJK SC", "Arial" }, 18);
            label = new GUIStyle(GUI.skin.label) { font = font, fontSize = 17, alignment = TextAnchor.MiddleLeft, wordWrap = true };
            label.normal.textColor = ivory;
            small = new GUIStyle(label) { fontSize = 14 };
            small.normal.textColor = new Color(.99f,.94f,.8f);
            heading = new GUIStyle(label) { fontSize = 23, fontStyle = FontStyle.Bold };
            heading.normal.textColor = gold;
            button = new GUIStyle(GUI.skin.button) { font = font, fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            button.normal.background = normalButton;
            button.hover.background = highlightButton;
            button.active.background = highlightButton;
            button.normal.textColor = ivory;
            button.hover.textColor = ivory;
            button.active.textColor = ivory;
            activeButton = new GUIStyle(button);
            activeButton.normal.background = highlightButton;
            toolIcons = new[]
            {
                LoadIcon("WorldArt/tool_hoe"), LoadIcon("WorldArt/tool_seed_bag"),
                LoadIcon("WorldArt/tool_watering_can"), LoadIcon("WorldArt/tool_pickaxe"),
                LoadIcon("WorldArt/mailbox"), LoadIcon("WorldArt/tool_sickle")
            };
        }

        private Texture2D LoadIcon(string path)
        {
            Texture2D tex = Resources.Load<Texture2D>(path);
            if (tex == null)
            {
                Sprite sprite = Resources.Load<Sprite>(path);
                if (sprite != null) tex = sprite.texture;
            }
            if (tex != null) tex.filterMode = FilterMode.Point;
            return tex;
        }

        private void Fill(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, plain);
            GUI.color = old;
        }

        private void Frame(Rect rect, Color color)
        {
            Fill(new Rect(rect.x-3,rect.y-3,rect.width+6,rect.height+8),new Color(.13f,.08f,.105f,.91f));
            Fill(rect, border);
            Fill(new Rect(rect.x,rect.y,rect.width,2),gold);
            Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4), color);
        }

        private bool Press(Rect rect, string text, bool selected = false, bool enabled = true)
        {
            bool old = GUI.enabled;
            GUI.enabled = enabled;
            Fill(rect, selected ? gold : border);
            bool pressed = GUI.Button(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4), text, selected ? activeButton : button);
            GUI.enabled = old;
            return pressed;
        }

        private void Text(Rect rect, string value, GUIStyle style = null)
        {
            GUI.Label(rect, value, style ?? label);
        }

        private void OnGUI()
        {
            if (world == null || world.State == null) return;
            EnsureStyles();
            float w = 1280, h = 720;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / w, Screen.height / h, 1));
            WorldState state = world.State;
            DrawTop(w, state);
            if(window==Window.None) {
                DrawToast(w,h);
                DrawBottom(w,h,state);
            }
            if (window != Window.None) DrawWindow(w, h, state);
        }

        private void DrawTop(float width, WorldState state)
        {
            Frame(new Rect(19,17,252,73), ink);
            string area=state.area==0?"苔芽农场":state.area==1?(state.riverRestored?"初雨河岸":"干涸河岸"):"地下矿洞";
            Text(new Rect(34,22,150,31),area,heading);
            Text(new Rect(183,24,90,30),"第 "+state.day+" 天",label);
            Text(new Rect(34,56,226,25),TimeName(state.timeOfDay)+"   "+(state.weather==1?"雨":"晴")+"     明日"+(state.forecast==1?"有雨":"晴朗"),small);
            Frame(new Rect(1036,17,225,73),ink);
            Text(new Rect(1050,23,210,26),"金币 "+state.coins+"    木 "+state.wood+"    石 "+state.stone,small);
            Text(new Rect(1050,51,91,29),"生命 "+state.playerHp,small);
            Fill(new Rect(1137,59,109,12),deep);
            Fill(new Rect(1137,59,109f*state.playerHp/state.playerMaxHp,12),coral);
            if(battle!=null && battle.BossActive) {
                Frame(new Rect(464,17,352,52),ink);
                Text(new Rect(482,24,324,31),"旱壳龟   阶段 "+battle.BossPhase,label);
                Fill(new Rect(617,34,182,14),deep);
                Fill(new Rect(617,34,182f*battle.BossHp/battle.BossMaxHp,14),coral);
            }
        }

        private string TimeName(float time)
        {
            if (time < 0.35f) return "清晨";
            if (time < 0.58f) return "白天";
            if (time < 0.78f) return "傍晚";
            return "夜晚";
        }

        private void DrawToast(float width, float height)
        {
            string message = hintTimer > 0f ? hint : world.Notice;
            if (string.IsNullOrEmpty(message)) return;
            if(world.SelectedTool==1) message=WorldCatalog.CropNames[world.SelectedSeed]+" ×"+world.State.seeds[world.SelectedSeed]+"   "+message;
            Frame(new Rect(19,575,422,43),ink);
            Text(new Rect(32,576,398,41),message,small);
        }

        private void DrawBottom(float width, float height, WorldState state)
        {
            float y = height-85;
            string[] tools = { "开垦","播种","浇水","挖掘","互动","收获" };
            Frame(new Rect(19,y,640,67),ink);
            for(int i=0;i<6;i++)
            {
                float x=28+i*104;
                if(Press(new Rect(x,y+8,100,51),"",world.SelectedTool==i)) world.SelectTool(i);
                if(toolIcons[i]!=null) GUI.DrawTexture(new Rect(x+5,y+17,32,32),toolIcons[i]);
                Text(new Rect(x+40,y+12,57,41),(i+1)+" "+tools[i],small);
            }
            Frame(new Rect(680,y,581,67),ink);
            if(Press(new Rect(689,y+8,109,51),"Q  换种")) CycleSeed();
            if(Press(new Rect(802,y+8,109,51),"F  攻击") && battle!=null) battle.Attack();
            if(Press(new Rect(915,y+8,109,51),"B  背包")) Toggle(Window.Bag);
            if(Press(new Rect(1028,y+8,109,51),"P  伙伴")) Toggle(Window.Pets);
            if(Press(new Rect(1141,y+8,109,51),"J  日志")) Toggle(Window.Journal);
        }

        private void DrawWindow(float width, float height, WorldState state)
        {
            Fill(new Rect(0, 0, width, height), new Color(0, 0, 0, 0.53f));
            float w = Mathf.Min(810, width - 70);
            float h = Mathf.Min(610, height - 105);
            float x = (width - w) * 0.5f;
            float y = (height - h) * 0.5f;
            Frame(new Rect(x, y, w, h), ink);
            string title = window == Window.Bag ? "背包与收成" : window == Window.Pets ? "农场伙伴" : window == Window.Shop ? "种子铺" : "回响树与任务";
            Text(new Rect(x + 21, y + 14, w - 110, 38), title, heading);
            if (Press(new Rect(x + w - 63, y + 14, 42, 39), "×")) { Toggle(Window.None); return; }
            Text(new Rect(x+210,y+12,w-287,42),hintTimer>0f ? hint : world.Notice,small);
            if (window == Window.Bag) DrawBag(x, y, w, h, state);
            else if (window == Window.Pets) DrawPetWindow(x, y, w, h, state);
            else if (window == Window.Shop) DrawShop(x, y, w, h, state);
            else DrawJournal(x, y, w, h, state);
        }

        private void DrawBag(float x, float y, float w, float h, WorldState state)
        {
            Text(new Rect(x + 22, y + 60, w - 45, 26), "点击出售整批作物；优质加价 25%，随机特性加价 10%。", small);
            float rowH = Mathf.Min(55, (h - 154) / 8f);
            for (int i = 0; i < 8; i++)
            {
                float ry = y + 92 + i * rowH;
                Fill(new Rect(x + 21, ry, w - 42, rowH - 5), i % 2 == 0 ? deep : wood);
                int quality = state.qualityCounts != null && state.qualityCounts.Length > i ? state.qualityCounts[i] : 0;
                string details="";
                for(int t=1;t<=4;t++) if(state.traitCounts[i*5+t]>0) details+=" "+WorldCatalog.TraitNames[t]+state.traitCounts[i*5+t];
                Text(new Rect(x+32,ry+4,w-300,rowH-15),WorldCatalog.CropNames[i]+" ×"+state.produce[i]+"   单价 "+WorldCatalog.SellPrice[i]+"    优质 "+quality+"  "+details,small);
                if (Press(new Rect(x + w - 231, ry + 4, 95, rowH - 14), "出售", false, state.produce[i] > 0)) world.SellProduce(i);
                if (Press(new Rect(x + w - 126, ry + 4, 95, rowH - 14), "购种", false, state.unlocked[i])) world.BuySeed(i);
            }
            if (Press(new Rect(x + 23, y + h - 53, 244, 39), "蓄水瓶 · 水芽菜 ×2", false, state.produce[3] >= 2 && state.area != 0 && battle != null)) battle.UseWaterBottle();
            if (Press(new Rect(x + w - 233, y + h - 53, 210, 39), "前往种子铺")) Toggle(Window.Shop);
        }

        private void DrawShop(float x, float y, float w, float h, WorldState state)
        {
            Text(new Rect(x + 23, y + 60, w - 46, 30), "选择作物，购买一包种子。农场和河岸进度会解锁新品种。", small);
            float rowH = Mathf.Min(55, (h - 154) / 8f);
            for (int i = 0; i < 8; i++)
            {
                float ry = y + 95 + i * rowH;
                Fill(new Rect(x + 22, ry, w - 44, rowH - 6), i % 2 == 0 ? deep : wood);
                string name = state.unlocked[i] ? WorldCatalog.CropNames[i] : "尚未发现";
                Text(new Rect(x + 34, ry + 3, w - 260, rowH - 10), name + "   生长 "+WorldCatalog.GrowDays[i]+" 天   种子库存 " + state.seeds[i] + "   /   " + WorldCatalog.SeedCost[i] + " 金", small);
                if (Press(new Rect(x + w - 205, ry + 4, 175, rowH - 14), "购买并选中", false, state.unlocked[i] && state.coins >= WorldCatalog.SeedCost[i]))
                {
                    world.BuySeed(i);
                    world.SelectSeed(i);
                }
            }
            if (Press(new Rect(x + w - 214, y + h - 51, 190, 37), "返回背包")) Toggle(Window.Bag);
        }

        private void DrawPetWindow(float x, float y, float w, float h, WorldState state)
        {
            Text(new Rect(x + 22, y + 58, w - 40, 28), "最多 3 只宠物协战；在农场所站的位置安排田间工作。", small);
            float rowH = Mathf.Min(108, (h - 143) / 4f);
            for (int i = 0; i < 4; i++)
            {
                WorldPet pet = state.pets[i];
                float ry = y + 94 + i * rowH;
                Fill(new Rect(x + 22, ry, w - 44, rowH - 7), i % 2 == 0 ? deep : wood);
                string status = pet.owned ? "等级 " + pet.level + "  ·  亲密 " + pet.bond + "  ·  " + (pet.inTeam ? "出战" : "休息") : "尚未入住";
                Text(new Rect(x + 35, ry + 5, 455, 30), WorldCatalog.PetNames[i] + "   " + status, label);
                string personality = pet.owned ? "个性：" + PersonalityName(pet.personality) : VisitHint(i, state);
                if (pet.owned && i < 3) personality += pet.form == 0 ? "  ·  形态待觉醒" : "  ·  " + FormName(i, pet.form);
                Text(new Rect(x + 35, ry + 32, w - 290, 30), personality, small);
                if (pet.owned && i < 3)
                    Text(new Rect(x + 35, ry + 59, w - 355, 23), pet.level >= 3 && pet.bond >= 3 ? "可切换已解锁的进化形态" : "进化条件：等级 3、亲密 3", small);
                float by = ry + rowH - 48;
                if (pet.owned)
                {
                    if (Press(new Rect(x + w - 314, by, 92, 37), pet.inTeam ? "休息" : "出战")) world.TogglePetTeam(i);
                    if (Press(new Rect(x + w - 216, by, 98, 37), "安排工作", false, state.area == 0)) world.AssignPetWork(i);
                    if (i < 3 && Press(new Rect(x + w - 112, by, 84, 37), "进化", false, pet.level >= 3 && pet.bond >= 3))
                    {
                        int next = pet.form == 1 ? 2 : 1;
                        if (state.SetPetForm(i, next)) { world.Save(); ShowHint(WorldCatalog.PetNames[i] + "切换为" + FormName(i, next) + "。再次点击可切换另一形态。"); }
                    }
                }
                else if (i < 3 && state.visitReady[i] && Press(new Rect(x + w - 185, by, 158, 37), "邀请入住")) world.TryInvitePet(i);
            }
        }

        private string PersonalityName(int id)
        {
            if (id == 1) return "细心，照料作物更好";
            if (id == 2) return "勇敢，受伤时攻击更强";
            if (id == 3) return "沉稳，受到伤害更少";
            return "相处后显现";
        }

        private string FormName(int id, int form)
        {
            if (id == 0) return form == 1 ? "泉灵" : "雾灵";
            if (id == 1) return form == 1 ? "藤冠" : "丰穗";
            return form == 1 ? "赤焰" : "暖炉";
        }

        private string VisitHint(int id, WorldState state)
        {
            if (id == 0) return "浅水池与水生作物会吸引它。";
            if (id == 1) return "种下足够的菜田。";
            if (id == 2) return "种植晨莓。";
            return state.riverRestored ? "准备水芽菜和浅水池，可在日志邀请。" : "先安抚旱壳龟并修复河岸。";
        }

        private void DrawJournal(float x, float y, float w, float h, WorldState state)
        {
            string story = !state.questAccepted ? "河岸逐渐干涸。你可以继续经营农场，准备好后再开始调查。"
                : state.riverRestored ? "河岸重新流动。迷雾树林的线索仍待追寻。"
                : state.bossPacified ? "旱壳龟已经平静。修复水路需要木材 4、石头 2、苔瓜 1。"
                : state.riverClues >= 3 ? "线索已齐。前往河岸深处面对旱壳龟，留意它的两种攻击阶段。"
                : "前往河岸标记处调查，线索 " + state.riverClues + "/3。";
            Text(new Rect(x + 25, y + 75, w - 50, 105), story, label);
            float by = y + 204;
            if (!state.questAccepted && Press(new Rect(x + 25, by, w - 50, 48), "主动接取：调查干涸河岸")) world.AcceptQuest();
            else if (state.bossPacified && !state.riverRestored && Press(new Rect(x + 25, by, w - 50, 48), "修复水路 · 木材4 石头2 苔瓜1")) world.RestoreRiver();
            else if (state.riverRestored && !state.bossRecruited && Press(new Rect(x + 25, by, w - 50, 48), "邀请旱壳龟 · 浅水池与水芽菜2")) world.TryRecruitBoss();
            Text(new Rect(x + 27, y + 283, w - 54, 142), "沿农场小路向东，路牌旁按 E 前往河岸。过桥后向北找紫晶，向东进矿洞。\n每天可调查两次。农舍门前按 E 入睡，蓝色摊位前按 E 购种。\n美术素材  cookomn · Cozy Village / Farm / RPG Characters / Bestiary / Dungeon Crypt", small);
            if (state.area == 0 && Press(new Rect(x + 24, y + h - 105, 237, 43), state.pond ? "浅水池已建" : "建浅水池 · 木4 石2", state.pond, !state.pond)) world.BuildPond();
            if (state.area == 0 && Press(new Rect(x + w - 257, y + h - 105, 232, 43), "入睡 · 迎接明天")) world.Sleep();
            if (Press(new Rect(x + w - 257, y + h - 52, 232, 37), "打开种子铺")) Toggle(Window.Shop);
        }
    }
}