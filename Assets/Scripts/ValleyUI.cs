using System;
using UnityEngine;

namespace FirstRain
{
    public partial class ValleyGame
    {
        private const float UiWidth = 1280f;
        private const float UiHeight = 720f;
        private Texture2D uiPixel;
        private Texture2D buttonTex;
        private Texture2D hoverTex;
        private Texture2D selectedTex;
        private GUIStyle textStyle;
        private GUIStyle smallStyle;
        private GUIStyle titleStyle;
        private GUIStyle headingStyle;
        private GUIStyle buttonStyle;
        private GUIStyle selectedStyle;
        private GUIStyle hitStyle;
        private int storePage;
        private Texture2D grassSprite;
        private Texture2D soilSprite;
        private Texture2D wetSoilSprite;
        private Texture2D waterSprite;
        private Texture2D crackSprite;
        private Texture2D riverbankSprite;
        private Texture2D seedlingSprite;
        private Texture2D growingSprite;
        private Texture2D[] cropSprites;
        private Texture2D[] petSprites;
        private Texture2D moteSprite;
        private Texture2D bossSprite;
        private Texture2D sunIcon;
        private Texture2D rainIcon;

        private readonly Color night = new Color(0.071f, 0.137f, 0.173f);
        private readonly Color panel = new Color(0.113f, 0.220f, 0.251f);
        private readonly Color panelLight = new Color(0.159f, 0.290f, 0.310f);
        private readonly Color rim = new Color(0.329f, 0.478f, 0.431f);
        private readonly Color ivory = new Color(0.946f, 0.918f, 0.792f);
        private readonly Color muted = new Color(0.705f, 0.792f, 0.737f);
        private readonly Color sun = new Color(0.925f, 0.772f, 0.376f);
        private readonly Color meadow = new Color(0.384f, 0.580f, 0.365f);
        private readonly Color meadowDark = new Color(0.239f, 0.431f, 0.322f);
        private readonly Color soil = new Color(0.490f, 0.333f, 0.255f);
        private readonly Color soilLight = new Color(0.608f, 0.439f, 0.306f);
        private readonly Color river = new Color(0.306f, 0.663f, 0.702f);
        private readonly Color riverDark = new Color(0.157f, 0.423f, 0.510f);
        private readonly Color warning = new Color(0.882f, 0.467f, 0.345f);

        private void InitializeUi()
        {
            if (uiPixel != null) return;
            uiPixel = MakeTexture(Color.white);
            buttonTex = MakeTexture(panelLight);
            hoverTex = MakeTexture(new Color(0.22f, 0.40f, 0.40f));
            selectedTex = MakeTexture(new Color(0.38f, 0.44f, 0.29f));
            Font font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Noto Sans CJK SC", "Arial" }, 20);
            textStyle = new GUIStyle(GUI.skin.label) { font = font, fontSize = 19, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            textStyle.normal.textColor = ivory;
            smallStyle = new GUIStyle(textStyle) { fontSize = 15 };
            smallStyle.normal.textColor = muted;
            titleStyle = new GUIStyle(textStyle) { fontSize = 30, fontStyle = FontStyle.Bold };
            titleStyle.normal.textColor = ivory;
            headingStyle = new GUIStyle(textStyle) { fontSize = 22, fontStyle = FontStyle.Bold };
            headingStyle.normal.textColor = sun;
            buttonStyle = new GUIStyle(GUI.skin.button) { font = font, fontSize = 17, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            buttonStyle.normal.background = buttonTex;
            buttonStyle.hover.background = hoverTex;
            buttonStyle.active.background = hoverTex;
            buttonStyle.normal.textColor = ivory;
            buttonStyle.hover.textColor = ivory;
            buttonStyle.active.textColor = ivory;
            selectedStyle = new GUIStyle(buttonStyle);
            selectedStyle.normal.background = selectedTex;
            selectedStyle.hover.background = selectedTex;
            hitStyle = new GUIStyle(GUI.skin.button);
            hitStyle.normal.background = null;
            hitStyle.hover.background = null;
            hitStyle.active.background = null;
            hitStyle.border = new RectOffset(0, 0, 0, 0);
            grassSprite = LoadArt("tile_grass");
            soilSprite = LoadArt("tile_soil");
            wetSoilSprite = LoadArt("tile_soil_wet");
            waterSprite = LoadArt("tile_water");
            crackSprite = LoadArt("tile_dry_crack");
            riverbankSprite = LoadArt("tile_riverbank");
            seedlingSprite = LoadArt("crop_seedling");
            growingSprite = LoadArt("crop_growing");
            sunIcon = LoadArt("icon_sun");
            rainIcon = LoadArt("icon_rain");
            string[] cropNames = { "crop_crisp_leaf", "crop_field_bean", "crop_morning_berry", "crop_water_sprout", "crop_rock_root", "crop_marigold", "crop_moss_melon", "crop_river_rice" };
            cropSprites = new Texture2D[cropNames.Length];
            for (int i = 0; i < cropNames.Length; i++) cropSprites[i] = LoadArt(cropNames[i]);
            string[] petNames = { "pet_dew", "pet_sprout", "pet_ember", "pet_turtle" };
            petSprites = new Texture2D[petNames.Length];
            for (int i = 0; i < petNames.Length; i++) petSprites[i] = LoadArt(petNames[i]);
            moteSprite = LoadArt("enemy_dry_mote");
            bossSprite = LoadArt("boss_drought_turtle");
        }

        private Texture2D LoadArt(string name)
        {
            Texture2D texture = Resources.Load<Texture2D>("PixelArt/" + name);
            if (texture == null)
            {
                Sprite sprite = Resources.Load<Sprite>("PixelArt/" + name);
                if (sprite != null) texture = sprite.texture;
            }
            if (texture != null) texture.filterMode = FilterMode.Point;
            return texture;
        }

        private bool DrawArt(float x, float y, float width, float height, Texture2D texture)
        {
            if (texture == null) return false;
            GUI.DrawTexture(new Rect(x, y, width, height), texture, ScaleMode.StretchToFill, true);
            return true;
        }

        private Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, color);
            texture.filterMode = FilterMode.Point;
            texture.Apply();
            return texture;
        }

        private void Fill(float x, float y, float width, float height, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, width, height), uiPixel);
            GUI.color = previous;
        }

        private void Frame(float x, float y, float width, float height, Color inside)
        {
            Fill(x, y, width, height, rim);
            Fill(x + 3, y + 3, width - 6, height - 6, inside);
        }

        private void Label(float x, float y, float width, float height, string value, GUIStyle style = null)
        {
            GUI.Label(new Rect(x, y, width, height), value, style ?? textStyle);
        }

        private bool Button(float x, float y, float width, float height, string value, bool selected = false, bool enabled = true)
        {
            bool before = GUI.enabled;
            GUI.enabled = enabled;
            Fill(x, y, width, height, selected ? sun : rim);
            bool clicked = GUI.Button(new Rect(x + 2, y + 2, width - 4, height - 4), value, selected ? selectedStyle : buttonStyle);
            GUI.enabled = before;
            return clicked;
        }

        private void OnGUI()
        {
            if (game == null) return;
            InitializeUi();
            if (Event.current.type == EventType.KeyDown)
            {
                if (Event.current.keyCode == KeyCode.F5) { SaveGame(); notice = "游戏已保存。"; Event.current.Use(); }
                else if (Event.current.keyCode == KeyCode.Escape && combat == null) { screen = 0; Event.current.Use(); }
            }
            float scale = Mathf.Min(Screen.width / UiWidth, Screen.height / UiHeight);
            float ox = (Screen.width - UiWidth * scale) * 0.5f;
            float oy = (Screen.height - UiHeight * scale) * 0.5f;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(ox, oy, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            Fill(0, 0, UiWidth, UiHeight, night);
            DrawHeader();
            if (combat == null)
            {
                DrawTabs();
                switch (screen)
                {
                    case 0: DrawFarm(); break;
                    case 1: DrawRiver(); break;
                    case 2: DrawPets(); break;
                    case 3: DrawWorkshop(); break;
                    default: DrawJournal(); break;
                }
            }
            else DrawCombat();
            DrawFooter();
            GUI.matrix = previous;
        }

        private void DrawHeader()
        {
            Fill(0, 0, UiWidth, 85, panel);
            Fill(0, 82, UiWidth, 3, sun);
            if (!DrawArt(28, 20, 35, 35, game.weather == 1 ? rainIcon : sunIcon)) DrawDrop(31, 21, 30, game.weather == 1 ? river : sun);
            Label(74, 10, 420, 45, "苔芽谷 · 初雨", titleStyle);
            Label(77, 51, 420, 24, "干涸河岸  /  v0.1", smallStyle);
            Label(522, 15, 185, 32, "第 " + game.day + " 天  " + WeatherName(game.weather));
            Label(525, 50, 190, 24, "明天：" + WeatherName(game.forecast), smallStyle);
            Label(740, 20, 145, 44, "金币  " + game.coins, headingStyle);
            Label(895, 20, 130, 44, "木材  " + game.wood);
            Label(1022, 20, 130, 44, "石头  " + game.stone);
            Label(1152, 20, 125, 44, "堆肥  " + game.compost);
        }

        private void DrawTabs()
        {
            string[] names = { "农场", "干涸河岸", "宠物", "制作与仓库", "回响树" };
            for (int i = 0; i < names.Length; i++)
                if (Button(28 + i * 247, 100, 235, 42, names[i], screen == i)) screen = i;
        }

        private void DrawFooter()
        {
            Fill(0, 663, UiWidth, 57, panel);
            Fill(0, 663, UiWidth, 3, rim);
            Label(29, 671, 1075, 40, notice, textStyle);
            Label(1112, 676, 155, 27, "F5 保存  ·  Esc 农场", smallStyle);
        }

        private void DrawDrop(float x, float y, float size, Color color)
        {
            Fill(x + size * 0.42f, y, size * 0.17f, size * 0.3f, color);
            Fill(x + size * 0.3f, y + size * 0.23f, size * 0.4f, size * 0.25f, color);
            Fill(x + size * 0.18f, y + size * 0.42f, size * 0.64f, size * 0.25f, color);
            Fill(x + size * 0.3f, y + size * 0.65f, size * 0.4f, size * 0.17f, color);
        }

        private void DrawFarm()
        {
            Frame(28, 154, 686, 498, panelLight);
            Label(48, 164, 385, 34, game.riverRestored ? "水回到了田边" : "荒地与第一片田", headingStyle);
            Label(420, 166, 200, 28, workPet >= 0 ? "请点击工作中心田块" : "点击田块使用工具", smallStyle);
            Fill(55, 198, 604, 400, meadowDark);
            for (int i = 0; i < 48; i++) DrawPlot(i);
            DrawFarmDecor();
            Label(51, 606, 610, 32, workPet >= 0 ? "正在安排 " + Catalog.petNames[workPet] + " 的工作范围" : "当前工具：" + ToolName(tool) + (tool == 1 ? " · " + Catalog.crops[selectedSeed].name : ""), smallStyle);

            Frame(728, 154, 524, 498, panel);
            Label(748, 167, 450, 30, "田间工具", headingStyle);
            string[] tools = { "开垦", "播种", "浇水", "施肥", "除草", "收获", "修枝" };
            for (int i = 0; i < tools.Length; i++)
                if (Button(746 + (i % 4) * 121, 205 + (i / 4) * 42, 114, 36, tools[i], tool == i && workPet < 0)) { tool = i; workPet = -1; }
            Label(748, 292, 340, 30, "种子与商店", headingStyle);
            for (int i = 0; i < Catalog.crops.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                string caption = game.unlocked[i]
                    ? Catalog.crops[i].name + "  ×" + game.seeds[i] + "  /  " + Catalog.crops[i].seedCost + "金"
                    : "未发现的种子";
                if (Button(746 + col * 245, 326 + row * 49, 236, 43, caption, tool == 1 && selectedSeed == i, game.unlocked[i]))
                {
                    selectedSeed = i;
                    tool = 1;
                }
            }
            Label(748, 526, 484, 22, "点击选择种子；用下方按钮购买选中的种子。", smallStyle);
            if (Button(746, 552, 237, 39, "购买 " + Catalog.crops[selectedSeed].name + "种子", false, game.unlocked[selectedSeed])) BuySeed(selectedSeed);
            if (Button(993, 552, 237, 39, game.pond ? "浅水池已建" : "建浅水池  木4 石2", game.pond, !game.pond)) BuildPond();
            if (Button(746, 601, 484, 39, "入睡 · 推进到下一天")) NextDay();
        }

        private string ToolName(int id)
        {
            string[] names = { "开垦", "播种", "浇水", "施肥", "除草", "收获", "修枝" };
            return id >= 0 && id < names.Length ? names[id] : "开垦";
        }

        private void DrawPlot(int index)
        {
            int x = index % 8;
            int y = index / 8;
            PlotData p = game.plots[index];
            float px = 75 + x * 70;
            float py = 205 + y * 62;
            Color ground = (x + y) % 2 == 0 ? meadow : meadowDark;
            Fill(px, py, 66, 58, ground);
            DrawArt(px + 4, py, 58, 58, grassSprite);
            if ((x * 7 + y * 11) % 4 == 0)
            {
                Fill(px + 7, py + 42, 4, 8, new Color(0.63f, 0.73f, 0.39f));
                Fill(px + 52, py + 10, 3, 6, new Color(0.63f, 0.73f, 0.39f));
            }
            if (p.tilled)
            {
                if (!DrawArt(px + 5, py + 3, 52, 52, p.water > 0 ? wetSoilSprite : soilSprite))
                {
                    Fill(px + 3, py + 3, 60, 52, soil);
                    Fill(px + 4, py + 4, 58, 5, soilLight);
                    Fill(px + 6, py + 37, 54, 3, soilLight);
                }
                if (p.water > 0) Fill(px + 5, py + 43, 56, 6, p.water == 2 ? river : riverDark);
                if (p.crop >= 0)
                {
                    DrawPlant(px + 18, py + 9, p.crop, p.growth, Catalog.crops[p.crop].days);
                    if (p.growth >= Catalog.crops[p.crop].days) Fill(px + 48, py + 8, 8, 8, sun);
                    if (p.weeds) { Fill(px + 4, py + 12, 6, 18, meadowDark); Fill(px + 54, py + 25, 6, 15, meadowDark); }
                    if (p.fertilized) Fill(px + 7, py + 8, 5, 5, sun);
                }
            }
            if (GUI.Button(new Rect(px, py, 66, 58), "", hitStyle)) ClickPlot(index);
        }

        private void DrawFarmDecor()
        {
            Fill(646, 250, 35, 145, game.pond || game.riverRestored ? riverDark : soil);
            if (game.pond)
            {
                if (!DrawArt(638, 312, 50, 58, waterSprite)) Fill(638, 312, 50, 58, river);
                Fill(644, 319, 36, 5, ivory);
                Fill(656, 345, 14, 5, ivory);
            }
            else Fill(646, 318, 35, 28, soilLight);
            for (int i = 0; i < 3; i++)
            {
                PetData pet = game.pets[i];
                if (!pet.owned || pet.workX < 0) continue;
                float x = 75 + pet.workX * 70 + 2;
                float y = 205 + pet.workY * 62 + 27;
                DrawCreature(x, y, 3, i);
            }
        }

        private void DrawPlant(float x, float y, int id, int growth, int days)
        {
            Texture2D sprite = growth == 0 ? seedlingSprite : growth >= days ? cropSprites[id] : growingSprite;
            if (DrawArt(x, y + 1, 40, 40, sprite)) return;
            Color stem = new Color(0.22f, 0.52f, 0.27f);
            Color leaf = new Color(0.56f, 0.75f, 0.36f);
            Color fruit = id == 2 ? warning : id == 5 ? sun : id == 6 ? new Color(0.54f, 0.69f, 0.40f) : id == 4 ? new Color(0.89f, 0.59f, 0.36f) : river;
            if (growth == 0)
            {
                Fill(x + 12, y + 32, 12, 5, leaf);
                Fill(x + 16, y + 25, 4, 10, stem);
                return;
            }
            Fill(x + 16, y + 14, 5, 31, stem);
            Fill(x + 4, y + 19, 12, 7, leaf);
            Fill(x + 20, y + 23, 13, 7, leaf);
            if (growth >= days)
            {
                Fill(x + 8, y + 6, 20, 17, fruit);
                Fill(x + 12, y + 3, 12, 4, fruit);
                if (id == 5) { Fill(x + 15, y + 10, 5, 5, soil); Fill(x + 7, y + 14, 4, 7, sun); }
                if (id == 7) { Fill(x + 4, y + 5, 5, 24, sun); Fill(x + 26, y + 5, 5, 24, sun); }
            }
            else Fill(x + 12, y + 10, 12, 7, leaf);
        }

        private void DrawRiver()
        {
            Frame(28, 154, 755, 498, panelLight);
            Label(49, 168, 500, 34, game.riverRestored ? "重新流动的河岸" : "干涸河岸", headingStyle);
            Label(52, 205, 660, 40, game.riverRestored ? "水沿着旧河道流向农场。这里仍可探索、采集和练习战斗。" : "河床留下了干裂的纹路。每次探索可能遇到失衡生物，也会发现材料和新种子。", textStyle);
            DrawRiverScene();
            Frame(800, 154, 452, 498, panel);
            Label(820, 170, 390, 35, "探索记录", headingStyle);
            Label(820, 213, 405, 30, "今日探索  " + game.riverTripsToday + " / 2");
            Label(820, 248, 405, 30, "河岸线索  " + game.riverClues + " / 3");
            Label(820, 284, 405, 58, "携带队伍：" + TeamCount() + " 只宠物\n探索会得到木材、石头与宠物经验。", smallStyle);
            if (Button(820, 355, 408, 44, "探索河岸", false, game.riverTripsToday < 2 && TeamCount() > 0)) RiverTrip();
            if (Button(820, 410, 408, 44, game.bossDefeated ? "旱壳龟已经安静下来" : "挑战旱壳龟", false, game.questAccepted && game.riverClues >= 3 && !game.bossDefeated && TeamCount() > 0)) StartBattle(true);
            if (Button(820, 465, 408, 44, game.riverRestored ? "水路已修复" : "修复水路  木4 石2 苔瓜1", game.riverRestored, game.bossDefeated && !game.riverRestored)) RestoreRiver();
            if (Button(820, 520, 408, 44, game.bossJoined ? "旱壳龟已入住" : "邀请旱壳龟  水芽菜2", game.bossJoined, game.riverRestored && !game.bossJoined)) RecruitBoss();
            Label(823, 579, 397, 58, game.questAccepted ? "主线由你决定何时推进。战败不会损失农场进度。" : "想推进故事时，到回响树主动接取主线。", smallStyle);
        }

        private void DrawRiverScene()
        {
            Fill(59, 261, 682, 336, new Color(0.43f, 0.57f, 0.38f));
            Fill(68, 273, 660, 310, new Color(0.56f, 0.61f, 0.39f));
            Color bed = game.riverRestored ? riverDark : soilLight;
            Color center = game.riverRestored ? river : new Color(0.72f, 0.60f, 0.39f);
            Fill(81, 380, 642, 90, bed);
            Fill(82, 399, 642, 50, center);
            for (int i = 0; i < 10; i++)
                DrawArt(86 + i * 64, 391, 64, 64, game.riverRestored ? waterSprite : crackSprite);
            Fill(138, 380, 30, 90, bed);
            Fill(308, 390, 22, 65, bed);
            Fill(541, 385, 26, 70, bed);
            if (game.riverRestored)
            {
                for (int i = 0; i < 9; i++) Fill(102 + i * 67, 415 + i % 2 * 14, 35, 4, ivory);
            }
            else
            {
                for (int i = 0; i < 10; i++) Fill(110 + i * 58, 415 + i % 3 * 12, 27, 4, soil);
            }
            DrawTree(117, 296, 1f);
            DrawTree(604, 294, 0.85f);
            if (!DrawArt(338, 280, 150, 150, bossSprite)) DrawCreature(338, 288, 18, 3);
            Label(293, 545, 220, 30, game.bossDefeated ? "旧巢恢复了平静" : "旱壳龟守着旧巢", smallStyle);
        }

        private void DrawTree(float x, float y, float scale)
        {
            Fill(x + 27 * scale, y + 42 * scale, 17 * scale, 80 * scale, soil);
            Fill(x, y + 18 * scale, 73 * scale, 53 * scale, meadowDark);
            Fill(x + 13 * scale, y, 49 * scale, 43 * scale, meadow);
            Fill(x + 12 * scale, y + 15 * scale, 10 * scale, 10 * scale, new Color(0.60f, 0.73f, 0.41f));
        }

        private void DrawPets()
        {
            for (int id = 0; id < 4; id++)
            {
                int col = id % 2;
                int row = id / 2;
                DrawPetCard(id, 28 + col * 622, 158 + row * 249);
            }
        }

        private void DrawPetCard(int id, float x, float y)
        {
            PetData pet = game.pets[id];
            Frame(x, y, 604, 236, panel);
            DrawCreature(x + 22, y + 55, 9, id);
            Label(x + 125, y + 16, 290, 34, Catalog.petNames[id], headingStyle);
            Label(x + 125, y + 52, 460, 45, Catalog.petDescriptions[id], smallStyle);
            if (pet.owned)
            {
                Label(x + 125, y + 99, 277, 26, "等级 " + pet.level + "  ·  亲密 " + pet.bond + "  ·  " + (pet.inTeam ? "出战" : "休息"));
                int personality = Math.Max(0, Math.Min(pet.personality, Catalog.personalityNames.Length - 1));
                Label(x + 125, y + 124, 450, 22, "个性：" + Catalog.personalityNames[personality] + " · " + Catalog.personalityDescriptions[personality], smallStyle);
                string detail = pet.workX >= 0 ? "工作田块 " + (pet.workX + 1) + "," + (pet.workY + 1) : "尚未安排田间工作";
                if (id == 0 && pet.form > 0) detail += " · " + (pet.form == 1 ? "泉灵" : "雾灵") + "形态";
                Label(x + 125, y + 145, 455, 19, detail, smallStyle);
                if (Button(x + 18, y + 165, 136, 40, pet.inTeam ? "退出队伍" : "加入队伍")) ToggleTeam(id);
                if (Button(x + 160, y + 165, 136, 40, "安排田间工作")) { workPet = id; screen = 0; Say("请在农场点击一块田，设置" + Catalog.petNames[id] + "的工作中心。"); }
                if (Button(x + 302, y + 165, 136, 40, "赠送金盏花", false, CountCrop(5) > 0)) GiveGift(id, 5);
                if (Button(x + 444, y + 165, 136, 40, "赠送果酱", false, game.supplies[2] + game.boostedSupplies[2] > 0)) GiveJam(id);
                if (id == 0 && pet.level >= 3 && pet.bond >= 3)
                {
                    if (Button(x + 406, y + 104, 82, 39, "泉灵", pet.form == 1)) EvolveDew(1);
                    if (Button(x + 493, y + 104, 82, 39, "雾灵", pet.form == 2)) EvolveDew(2);
                }
            }
            else
            {
                string hint = id == 0 ? "建造浅水池，并种下水芽菜或苔瓜。" : id == 1 ? "种植至少 3 块菜田。" : id == 2 ? "让晨莓在农场生长。" : "战胜旱壳龟、修复水路，再准备浅水池和水芽菜。";
                Label(x + 125, y + 109, 440, 45, hint, smallStyle);
                if (id < 3 && game.visitReady[id])
                {
                    Label(x + 123, y + 151, 240, 28, "正在农场来访！", headingStyle);
                    if (Button(x + 380, y + 164, 200, 40, "邀请入住")) InvitePet(id);
                }
                else Label(x + 125, y + 166, 400, 27, "调整农场环境，等待来访。", smallStyle);
            }
        }

        private void DrawCreature(float x, float y, int pixel, int id)
        {
            if (petSprites != null && id >= 0 && id < petSprites.Length && DrawArt(x, y, pixel * 8, pixel * 8, petSprites[id])) return;
            string[] rows;
            Color main;
            Color light;
            if (id == 0)
            {
                rows = new[] { "...aa...", "..aaaa..", ".aaaaaa.", "aaaaaaaa", "aaabbaaa", "aabbaaba", ".aaaaaa.", "..aaaa.." };
                main = river;
                light = new Color(0.67f, 0.88f, 0.83f);
            }
            else if (id == 1)
            {
                rows = new[] { "..a..a..", ".aaaaaa.", "aaaaaaaa", "aaabbaaa", "aabbaaba", "aaaaaaaa", ".aaaaaa.", "..a..a.." };
                main = meadow;
                light = new Color(0.72f, 0.83f, 0.43f);
            }
            else if (id == 2)
            {
                rows = new[] { "a......a", "aa....aa", ".aaaaaa.", "aaaaaaaa", "aaabbaaa", "aabbaaba", ".aaaaaa.", "..a..a.." };
                main = warning;
                light = sun;
            }
            else
            {
                rows = new[] { "..aaaa..", ".aaaaaa.", "aaaaaaaa", "aaabbaaa", "aabbaaba", "aaaaaaaa", ".aa..aa.", "aa....aa" };
                main = soilLight;
                light = sun;
            }
            Fill(x - pixel * 0.6f, y + pixel * 7.3f, pixel * 9.2f, pixel * 0.7f, night);
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < rows[row].Length; col++)
                {
                    char mark = rows[row][col];
                    if (mark == '.') continue;
                    Fill(x + col * pixel, y + row * pixel, pixel, pixel, mark == 'a' ? main : mark == 'b' ? night : light);
                }
            Fill(x + pixel * 2, y + pixel * 1.1f, pixel, pixel, light);
        }

        private void DrawWorkshop()
        {
            Frame(28, 154, 602, 498, panel);
            Label(48, 168, 540, 34, "简易制作台", headingStyle);
            Label(48, 205, 540, 27, "收成能变成旅途中的补给。精选原料会强化效果。", smallStyle);
            string[] effects = { "单体少量恢复", "单体中量恢复", "增加宠物亲密度", "制造一格湿地", "单体一回合防护", "全队少量恢复" };
            for (int i = 0; i < 6; i++)
            {
                float y = 244 + i * 64;
                Fill(47, y, 565, 56, panelLight);
                Label(60, y + 4, 326, 25, Catalog.supplyNames[i] + "  ·  " + Catalog.crops[Catalog.supplyCrop[i]].name + " ×2");
                Label(60, y + 30, 326, 21, effects[i] + "  |  库存 " + (game.supplies[i] + game.boostedSupplies[i]), smallStyle);
                if (Button(423, y + 8, 170, 40, "制作", false, CountCrop(Catalog.supplyCrop[i]) >= 2)) Craft(i);
            }
            Frame(646, 154, 606, 498, panel);
            Label(666, 168, 520, 34, "收获仓库", headingStyle);
            Label(667, 204, 530, 28, "每批作物保留自己的品质与随机属性。", smallStyle);
            int pageCount = Math.Max(1, (game.harvests.Count + 6) / 7);
            storePage = Math.Max(0, Math.Min(storePage, pageCount - 1));
            if (game.harvests.Count == 0) Label(671, 276, 480, 72, "仓库还是空的。去农场收获作物吧。", textStyle);
            for (int row = 0; row < 7; row++)
            {
                int index = storePage * 7 + row;
                if (index >= game.harvests.Count) break;
                HarvestData h = game.harvests[index];
                float y = 244 + row * 48;
                Fill(665, y, 566, 43, panelLight);
                string caption = Catalog.crops[h.crop].name + " ×" + h.count + "  " + (h.quality == 1 ? "优质" : "普通") + " / " + Catalog.traitNames[h.trait];
                Label(677, y + 4, 360, 35, caption, smallStyle);
                if (Button(1085, y + 4, 132, 35, "全部出售")) { SellHarvest(index); return; }
            }
            if (Button(669, 592, 165, 40, "上一页", false, storePage > 0)) storePage--;
            Label(875, 596, 116, 32, (storePage + 1) + " / " + pageCount, textStyle);
            if (Button(1050, 592, 170, 40, "下一页", false, storePage < pageCount - 1)) storePage++;
        }

        private void DrawJournal()
        {
            Frame(28, 154, 755, 498, panel);
            Label(52, 173, 668, 37, "回响树的记录", headingStyle);
            DrawTree(326, 225, 1.7f);
            Label(52, 458, 680, 126,
                game.riverRestored ? "水路已经恢复。谷地再次听见流水声。迷雾树林仍有异样，下一次更新将继续这段故事。"
                : game.bossDefeated ? "旱壳龟不再阻拦水路。带着木材、石头和苔瓜去河岸修复它。"
                : game.questAccepted ? "调查干涸河岸，寻找三条线索。旱壳龟似乎把最后的水藏在旧巢里。"
                : "谷地的季节出了错，河岸逐渐干涸。准备好之后，再决定是否调查。",
                textStyle);
            Frame(800, 154, 452, 498, panel);
            Label(823, 175, 391, 35, "主线进度", headingStyle);
            string stage = !game.questAccepted ? "尚未接取" : game.riverRestored ? "第一章已完成" : game.bossDefeated ? "等待修复水路" : game.riverClues >= 3 ? "可以挑战旱壳龟" : "调查线索 " + game.riverClues + "/3";
            Label(823, 221, 385, 42, stage);
            if (!game.questAccepted && Button(822, 283, 406, 48, "接取：调查干涸河岸")) StartQuest();
            Label(824, 357, 390, 176,
                "你可以随时暂停主线，继续种田、收集宠物和探索。\n\n修复水路需要木材 4、石头 2、苔瓜 1。\n\n战胜 Boss 后，还可以选择修建栖息地，邀请它加入农场。",
                textStyle);
            Label(824, 578, 390, 45, "没有任务期限，也不会错过关键线索。", smallStyle);
        }

        private void DrawCombat()
        {
            if (combat == null) return;
            Frame(28, 101, 770, 551, panelLight);
            Label(50, 118, 600, 35, combat.boss ? "守护者 · 旱壳龟" : "河岸遭遇 · 失衡生物", headingStyle);
            Label(52, 159, 430, 29, "回合 " + combat.round + "   /   " + (combat.boss ? "阶段 " + combat.phase : "普通遭遇"));
            Label(513, 158, 250, 29, "敌方生命 " + combat.enemyHp + "/" + combat.enemyMaxHp);
            Fill(50, 195, 708, 15, night);
            Fill(50, 195, 708 * (float)combat.enemyHp / combat.enemyMaxHp, 15, warning);
            for (int row = 0; row < 3; row++)
            {
                float y = 225 + row * 126;
                bool target = targetRow == row;
                Fill(49, y, 710, 115, target ? new Color(0.35f, 0.48f, 0.38f) : meadowDark);
                Fill(53, y + 4, 702, 107, combat.terrain[row] == 1 ? riverDark : combat.terrain[row] == 2 ? meadow : combat.terrain[row] == 3 ? soil : soilLight);
                Label(60, y + 5, 190, 24, LaneName(row) + "   " + TerrainName(combat.terrain[row]), smallStyle);
                if (combat.intentRow == row)
                {
                    Fill(52, y + 106, 705, 6, warning);
                    Label(515, y + 6, 230, 24, "下回合受攻击", smallStyle);
                }
                for (int i = 0; i < combat.team.Count; i++)
                {
                    CombatPet pet = combat.team[i];
                    if (pet.hp <= 0 || pet.row != row) continue;
                    float x = 170 + i * 112;
                    DrawCreature(x, y + 30, 7, pet.id);
                    Label(x - 12, y + 87, 112, 24, pet.hp + "/" + pet.maxHp + (pet.acted ? " 已行动" : ""), smallStyle);
                }
                if (row == 1 && !DrawArt(641, y + 22, 89, 89, combat.boss ? bossSprite : moteSprite)) DrawCreature(650, y + 35, 7, combat.boss ? 3 : 1);
                if (GUI.Button(new Rect(53, y + 30, 100, 72), "", hitStyle)) targetRow = row;
            }
            Frame(815, 101, 437, 551, panel);
            Label(836, 117, 380, 35, "队伍与行动", headingStyle);
            for (int i = 0; i < combat.team.Count; i++)
            {
                CombatPet pet = combat.team[i];
                if (Button(835 + i * 132, 162, 123, 39, Catalog.petNames[pet.id] + " " + pet.hp, combatPet == i, pet.hp > 0)) combatPet = i;
            }
            CombatPet active = SelectedFighter();
            Label(838, 215, 380, 29, "目标：" + LaneName(targetRow) + "  ·  " + (active == null ? "" : "当前 " + Catalog.petNames[active.id]), smallStyle);
            for (int row = 0; row < 3; row++)
                if (Button(835 + row * 132, 250, 123, 38, LaneName(row), targetRow == row)) targetRow = row;
            if (Button(835, 297, 387, 39, "移动当前宠物到目标路", false, active != null && !active.moved && active.hp > 0)) { MoveFighter(targetRow); return; }
            if (Button(835, 344, 120, 43, "普通攻击", false, active != null && !active.acted)) { CombatAction(0); return; }
            if (Button(969, 344, 120, 43, "宠物技能", false, active != null && !active.acted)) { CombatAction(1); return; }
            if (Button(1103, 344, 120, 43, "防御", false, active != null && !active.acted)) { CombatAction(2); return; }
            Label(837, 398, 360, 26, "探索补给", headingStyle);
            for (int i = 0; i < 6; i++)
            {
                int col = i % 2;
                int row = i / 2;
                int count = game.supplies[i] + game.boostedSupplies[i];
                if (Button(835 + col * 196, 427 + row * 43, 186, 38, Catalog.supplyNames[i] + " ×" + count, false, active != null && !active.acted && count > 0)) { UseSupply(i); return; }
            }
            if (Button(835, 575, 386, 45, "结束回合 · 执行敌方攻击")) { EndCombatRound(); return; }
        }

        private string TerrainName(int kind)
        {
            return kind == 1 ? "湿地" : kind == 2 ? "藤蔓" : kind == 3 ? "火区" : "普通地形";
        }
    }
}
