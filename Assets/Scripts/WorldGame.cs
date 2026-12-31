using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame : MonoBehaviour
    {
        public static WorldGame Instance { get; private set; }
        public WorldState State { get; private set; }
        public Transform PlayerTransform { get; private set; }
        public Vector2 Facing { get; private set; } = Vector2.down;
        public string Notice { get; private set; } = "WASD 移动　6 收获 · 空格使用　P 邀请芽团鼠";
        public int SelectedTool { get; private set; }
        public int SelectedSeed { get; private set; }
        public bool InputBlocked { get; set; }
        public int CurrentArea { get { return State == null ? 0 : State.area; } }
        public int CurrentFloor { get { return State == null ? 1 : State.caveFloor; } }
        public bool CanSpawnBoss { get { return State != null && State.area == 1 && State.questAccepted && State.riverClues >= 3 && !State.bossPacified; } }

        private const int FarmW = 24, FarmH = 18, WildW = 32, WildH = 22;
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private GameObject mapRoot;
        private Camera worldCamera;
        private SpriteRenderer farmerRenderer;
        private SpriteRenderer nightOverlay;
        private string savePath;
        internal Vector2 reelMove;
        internal void FaceDown(){Facing=Vector2.down;}
        private float saveTimer;
        private float inputCooldown;

        private void Awake()
        {
            Instance = this;
            #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(Screen.fullScreen) Screen.SetResolution(1280,720,FullScreenMode.Windowed);
            #endif
            Application.targetFrameRate = 60;
            bool reel=Array.IndexOf(Environment.GetCommandLineArgs(), "-firstRainReel") >= 0;
            bool verify = reel || Array.IndexOf(Environment.GetCommandLineArgs(), "-firstRainSmoke") >= 0;
            savePath = Path.Combine(Application.persistentDataPath, "first_rain_world.json");
            if(verify) { Application.runInBackground=true; savePath = Path.Combine(Application.temporaryCachePath,"FirstRainTest-"+Guid.NewGuid().ToString("N")+".json"); NewGame(); if(reel) gameObject.AddComponent<WorldReel>(); else gameObject.AddComponent<WorldSmoke>(); }
            else Load();
            PrepareExpedition();
            SetupScene();
            WorldCombat combat = GetComponent<WorldCombat>();
            if (combat == null) combat = gameObject.AddComponent<WorldCombat>();
            combat.Init(this);
            if (GetComponent<WorldHUD>() == null) gameObject.AddComponent<WorldHUD>();
        }

        private void OnApplicationQuit() { Save(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            if (State == null || PlayerTransform == null) return;
            TickAmbience();
            TickScenery();
            TickTools();
            UpdateCare();
            float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            float y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            if(reelMove.sqrMagnitude>0){x=reelMove.x;y=reelMove.y;}
            Vector2 direction = InputBlocked ? Vector2.zero : new Vector2(x, y).normalized;
            if (direction.sqrMagnitude > 0.01f)
            {
                Facing = Mathf.Abs(direction.x) > Mathf.Abs(direction.y) ? new Vector2(Mathf.Sign(direction.x), 0) : new Vector2(0, Mathf.Sign(direction.y));
                Vector2 now = PlayerTransform.position;
                Vector2 nextX = now + new Vector2(direction.x * 3.4f * Time.deltaTime, 0);
                if (IsWalkable(nextX)) now.x = nextX.x;
                Vector2 nextY = now + new Vector2(0, direction.y * 3.4f * Time.deltaTime);
                if (IsWalkable(nextY)) now.y = nextY.y;
                PlayerTransform.position = new Vector3(now.x, now.y, -0.2f);
            }
            if (inputCooldown > 0) inputCooldown -= Time.deltaTime;
            if (!InputBlocked && Input.GetKeyDown(KeyCode.E)) TryInteract();
            if (!InputBlocked && Input.GetKeyDown(KeyCode.Space)) UseSelectedTool();
            if (!InputBlocked && Input.GetMouseButtonDown(0) && Input.mousePosition.y > Screen.height*.13f && Input.mousePosition.y < Screen.height*.87f && Input.mousePosition.x < Screen.width)
            {
                Vector3 click = worldCamera.ScreenToWorldPoint(Input.mousePosition);
                Vector2 delta = new Vector2(click.x - PlayerTransform.position.x, click.y - PlayerTransform.position.y);
                if (delta.magnitude <= 1.65f && delta.magnitude > .25f)
                {
                    Facing = Mathf.Abs(delta.x) > Mathf.Abs(delta.y) ? new Vector2(Mathf.Sign(delta.x), 0) : new Vector2(0, Mathf.Sign(delta.y));
                    UseSelectedTool();
                }
            }
            if (Input.GetKeyDown(KeyCode.F5)) { Save(); Say("已保存进度。"); }
            if (!InputBlocked && !WorldCombat.Instance.Threatened) State.timeOfDay += Time.deltaTime / 360f;
            if (State.timeOfDay >= 1f) Sleep();
            State.playerX = PlayerTransform.position.x;
            State.playerY = PlayerTransform.position.y;
            UpdateCamera();
            WorldFarmerArt.Pose(farmerRenderer,Facing,direction.sqrMagnitude>.01f);
            UpdateNight();
            saveTimer += Time.deltaTime;
            if (saveTimer > 20f) { saveTimer = 0; Save(); }
        }

        private void SetupScene()
        {
            worldCamera = Camera.main;
            if (worldCamera == null)
            {
                GameObject cameraObject = new GameObject("World Camera");
                worldCamera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "MainCamera";
            }
            worldCamera.orthographic = true;
            worldCamera.orthographicSize = 6.4f;
            worldCamera.backgroundColor = new Color(0.08f, 0.15f, 0.18f);
            worldCamera.transform.rotation = Quaternion.identity;
            GameObject player = new GameObject("Farmer");
            PlayerTransform = player.transform;
            PlayerTransform.position = new Vector3(State.playerX, State.playerY, -0.2f);
            farmerRenderer = player.AddComponent<SpriteRenderer>();
            farmerRenderer.sortingOrder = 20;
            WorldFarmerArt.Pose(farmerRenderer,Facing,false);
            var foot=new GameObject("Shadow");
            foot.transform.SetParent(PlayerTransform,false);
            foot.transform.localPosition=new Vector3(0,-.59f,0);
            foot.transform.localScale=new Vector3(.52f,.39f,1);
            var shadeRenderer=foot.AddComponent<SpriteRenderer>();
            shadeRenderer.sprite=Shade();
            shadeRenderer.sortingOrder=14;
            GameObject shade = new GameObject("Night tint");
            nightOverlay = shade.AddComponent<SpriteRenderer>();
            nightOverlay.sprite = SolidSprite(Color.white, "night");
            nightOverlay.sortingOrder = 90;
            nightOverlay.transform.localScale = new Vector3(45, 32, 1);
            BuildMap();
        }

        private void UpdateCamera(bool snap=false)
        {
            Vector3 target = PlayerTransform.position;
            float h=worldCamera.orthographicSize,w=h*worldCamera.aspect;
            target.x=Mathf.Clamp(target.x,w-.5f,(State.area==0?FarmW:WildW)-.5f-w);
            target.y=Mathf.Clamp(target.y+(State.area==0?.8f:0f),h-(State.area==0?4.5f:.5f),(State.area==0?FarmH:WildH)-.5f-h);
            target.z=-10;
            worldCamera.transform.position = snap ? target : Vector3.Lerp(worldCamera.transform.position,target,Mathf.Clamp01(Time.deltaTime*12));
            if(cursor!=null) {
                Vector2Int t=TargetTile();
                cursor.transform.position=new Vector3(t.x,t.y,0);
                cursor.enabled=!InputBlocked && (State.area==0 || State.area==2);
            }
            if (nightOverlay != null) nightOverlay.transform.position = new Vector3(worldCamera.transform.position.x, worldCamera.transform.position.y, 0);
        }

        private void UpdateNight()
        {
            float dusk = Mathf.InverseLerp(0.68f, 0.98f, State.timeOfDay);
            float dawn = 1f - Mathf.InverseLerp(0.10f, 0.22f, State.timeOfDay);
            nightOverlay.color = new Color(0.08f, 0.15f, 0.28f, Mathf.Max(dusk * 0.48f, dawn * 0.28f));
        }

        private Color Hex(string html) { ColorUtility.TryParseHtmlString(html, out Color c); return c; }

        private Sprite SolidSprite(Color color, string key)
        {
            if (sprites.TryGetValue(key, out Sprite found)) return found;
            Texture2D t = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            t.filterMode = FilterMode.Point;
            Color[] pixels = new Color[256];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            t.SetPixels(pixels); t.Apply();
            Sprite sprite = Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(.5f, .5f), 16);
            sprites[key] = sprite;
            return sprite;
        }

        private Sprite Art(string name, string fallback)
        {
            if (sprites.TryGetValue(name, out Sprite cached)) return cached;
            Sprite source = Resources.Load<Sprite>("WorldArt/" + name);
            if (source == null) source = Resources.Load<Sprite>("PixelArt/" + name);
            Texture2D tex = source == null ? Resources.Load<Texture2D>("WorldArt/" + name) : source.texture;
            if (tex == null) tex = Resources.Load<Texture2D>("PixelArt/" + name);
            if (tex == null) Debug.LogWarning("Missing art: "+name);
            if (tex == null) return SolidSprite(Hex(fallback), "flat-" + fallback);
            tex.filterMode = FilterMode.Point;
            Sprite sprite = Sprite.Create(tex, source == null ? new Rect(0, 0, tex.width, tex.height) : source.textureRect, new Vector2(.5f, .5f), 16);
            sprites[name] = sprite;
            return sprite;
        }

        public bool IsWalkable(Vector2 position)
        {
            int x = Mathf.RoundToInt(position.x), y = Mathf.RoundToInt(position.y);
            if (State.area == 0) return x > 0 && x < FarmW - 1 && y > 0 && y < FarmH - 1 && !Water(x,y) &&
                !(x>=12 && x<=17 && y>=11 && y<=14) && !(x>=7 && x<=9 && y==13);
            if (x <= 0 || x >= WildW - 1 || y <= 0 || y >= WildH - 1) return false;
            if (State.area == 1) return !(x>=24 && x<=27 && y>=13 && y<=15) && (!Water(x,y) || (y>=10 && y<=12));
            return State.caveTiles[y * WildW + x] == 1;
        }

        private Vector2Int TargetTile()
        {
            Vector2 p = PlayerTransform.position;
            return new Vector2Int(Mathf.RoundToInt(p.x + Facing.x), Mathf.RoundToInt(p.y + Facing.y));
        }

        private bool Near(Vector2Int target)
        {
            return Vector2.Distance(PlayerTransform.position, new Vector2(target.x, target.y)) <= 1.55f;
        }

        private bool FarmTarget(out WorldPlot plot, out int index)
        {
            Vector2Int tile = TargetTile();
            index = tile.y * FarmW + tile.x;
            plot = null;
            if (State.area != 0 || !Near(tile) || !((tile.x>=7 && tile.x<=11 && tile.y>=6 && tile.y<=9) || (tile.x>=3 && tile.x<=16 && tile.y>=1 && tile.y<=2))) return false;
            plot = State.plots[index];
            return true;
        }

        public bool TryTill()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || p.tilled) { Say("在木栅栏之间的草地上开垦。", false); return false; }
            PlayTool(0); p.tilled = true; Say("开垦了一块田。", true); RefreshPlot(index); return true;
        }

        public bool TryPlant()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || !p.tilled || p.crop >= 0) { Say("面向空田地播种。", false); return false; }
            if (SelectedSeed < 0 || SelectedSeed >= 8 || State.seeds[SelectedSeed] <= 0) { Say("这种种子不足。", false); return false; }
            PlayTool(1); p.crop = SelectedSeed; p.growth = 0; p.water = State.weather == 1 ? 1 : 0; p.care = 0;
            p.fertilized = p.weeds = p.pruned = p.hasHarvested = false;
            State.seeds[SelectedSeed]--; Say("种下" + WorldCatalog.CropNames[SelectedSeed] + "。", true); RefreshPlot(index); return true;
        }

        public bool TryWater()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || p.crop < 0 || p.water >= 2) { Say("面向需要浇水的作物。", false); return false; }
            PlayTool(2); p.water++; Say(p.water==2?"土壤湿润，明天仍有余水，收获品质提高。":"浇水完成。再浇一次可蓄水养根。", true); RefreshPlot(index); return true;
        }

        public bool TryHarvest()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || p.crop < 0 || p.growth < WorldCatalog.GrowDays[p.crop]) { Say("作物还未成熟。", false); return false; }
            PlayTool(5);
            int id = p.crop;
            int amount = WorldCatalog.Yield[id];
            if (p.care >= 3 && Roll(100) < 35) amount++;
            int qualityChance = Math.Min(65, 10 + p.care * 10 + (p.fertilized ? 10 : 0) - (p.weeds ? 12 : 0));
            bool quality = Roll(100) < qualityChance;
            int trait = 0;
            int traitChance = Math.Min(50, 20 + p.care * 5 + (p.fertilized ? 10 : 0));
            if (State.farmEvent == 2) traitChance = Math.Min(60, traitChance + 10);
            if (State.pets[0].owned && State.pets[0].form == 2 && State.pets[0].workX >= 0 && Math.Abs(index % FarmW - State.pets[0].workX) <= 1 && Math.Abs(index / FarmW - State.pets[0].workY) <= 1) traitChance = Math.Min(65, traitChance + 15);
            if (Roll(100) < traitChance) trait = WorldCatalog.CropTraits[id, Roll(2)];
            State.produce[id] += amount;
            if (quality) State.qualityCounts[id] += amount;
            if (trait > 0) State.traitCounts[id * 5 + trait] += amount;
            if (Roll(100) < 30) State.seeds[id]++;
            if (trait == 3) State.seeds[id]++;
            if (id == 2) { p.growth = 0; p.care = 0; p.hasHarvested = true; p.pruned = false; p.fertilized = false; }
            else { p.crop = -1; p.growth = p.water = p.care = 0; p.fertilized = p.weeds = p.pruned = p.hasHarvested = false; }
            if (!State.unlocked[3]) { State.unlocked[3] = State.unlocked[6] = true; Say("第一次收获！水芽菜与苔瓜种子已上架。", true); }
            else Say("收获" + WorldCatalog.CropNames[id] + " ×" + amount + "，" + (quality ? "优质" : "普通") + " · " + WorldCatalog.TraitNames[trait] + "。", true);
            RefreshPlot(index); return true;
        }

        public bool TryDig()
        {
            Vector2Int t = TargetTile();
            if (State.area != 2 || t.x <= 0 || t.x >= WildW - 1 || t.y <= 0 || t.y >= WildH - 1 || !Near(t)) { Say("走近洞穴岩壁再挖掘。", false); return false; }
            int index = t.y * WildW + t.x;
            if (State.caveTiles[index] == 1) { Say("这里已经挖通。", false); return false; }
            int extra = State.caveTiles[index] == 2 ? 2 : 0;
            State.caveTiles[index] = 1;
            State.stone += 1 + extra;
            if (Roll(100) < 12) { State.seeds[4]++; State.unlocked[4] = true; }
            if(extra>0) OreReward(t.x,t.y); else Say("挖开岩壁，得到石头" + (1 + extra) + "。", true); BuildMap(); PlayTool(3); return true;
        }

        public void UseSelectedTool()
        {
            if (inputCooldown > 0) return;
            inputCooldown = .18f;
            if (SelectedTool == 0) TryTill();
            else if (SelectedTool == 1) TryPlant();
            else if (SelectedTool == 2) TryWater();
            else if (SelectedTool == 3) TryDig();
            else if (SelectedTool == 4) TryInteract();
            else if (SelectedTool == 5) TryHarvest();
        }

        public void SelectTool(int id) { if (id >= 0 && id <= 5) SelectedTool = id; }
        public void SelectSeed(int id) { if (id >= 0 && id < 8 && State.unlocked[id]) SelectedSeed = id; }
        public void BuySeed(int id)
        {
            if (id < 0 || id >= 8 || !State.unlocked[id] || State.coins < WorldCatalog.SeedCost[id]) { Say("种子尚未解锁，或金币不足。", false); return; }
            State.coins -= WorldCatalog.SeedCost[id]; State.seeds[id]++; Say("购买了" + WorldCatalog.CropNames[id] + "种子。", true);
        }
        public void SellProduce(int id)
        {
            if (id < 0 || id >= 8 || State.produce[id] <= 0) return;
            int money = State.produce[id] * WorldCatalog.SellPrice[id];
            money += Mathf.RoundToInt(State.qualityCounts[id] * WorldCatalog.SellPrice[id] * .25f);
            for (int trait = 1; trait <= 4; trait++) money += Mathf.RoundToInt(State.traitCounts[id * 5 + trait] * WorldCatalog.SellPrice[id] * .1f);
            State.produce[id] = 0; State.qualityCounts[id] = 0;
            for (int trait = 1; trait <= 4; trait++) State.traitCounts[id * 5 + trait] = 0;
            State.coins += money; Say("出售作物，获得 " + money + " 金币。", true);
        }

        public void AssignPetWork(int id)
        {
            if (State.area != 0 || id < 0 || id >= 4 || !State.pets[id].owned) { Say("请在农场为已入住宠物安排工作。", false); return; }
            State.pets[id].workX = Mathf.RoundToInt(PlayerTransform.position.x);
            State.pets[id].workY = Mathf.RoundToInt(PlayerTransform.position.y);
            Say(WorldCatalog.PetNames[id] + "将在附近照料田地。", true); BuildMap();
        }

        public void Sleep()
        {
            int newWeeds = 0;
            bool[] helped=new bool[4];
            Array.Clear(State.gathered,0,State.gathered.Length);
            for (int i = 0; i < State.plots.Length; i++)
            {
                WorldPlot p = State.plots[i];
                if (p.crop < 0) continue;
                for (int pet = 0; pet < 4; pet++)
                {
                    WorldPet worker = State.pets[pet];
                    int range = pet == 0 && worker.form == 1 ? 2 : 1;
                    if (!worker.owned || worker.workX < 0 || Math.Abs(i % FarmW - worker.workX) > range || Math.Abs(i / FarmW - worker.workY) > range) continue;
                    helped[pet]=true;
                    if (pet == 0 || (pet == 3 && State.pond && State.storedWater>0)) p.water = Math.Min(2, p.water + 1);
                    if (pet == 1 && (p.crop == 0 || p.crop == 1 || p.crop == 3)) p.care++;
                    if (pet == 2 && p.crop == 2) p.care++;
                    if (worker.personality == 1) p.care++;
                }
                if(State.riverRestored && (p.crop==3||p.crop==6||p.crop==7)) p.water=Math.Max(1,p.water);
                if (p.water > 0 || p.crop == 1)
                {
                    if (p.growth < WorldCatalog.GrowDays[p.crop]) p.growth++;
                    if (p.water == 2) p.care++;
                    if (p.fertilized) p.care++;
                    if (p.crop == 4 && State.weather == 0) p.care++;
                    if (p.crop == 7 && State.weather == 1 && p.growth < WorldCatalog.GrowDays[p.crop]) p.growth++;
                }
                if (p.water > 0) p.water--;
                if (newWeeds == 0 && !p.weeds && p.growth > 0 && p.growth < WorldCatalog.GrowDays[p.crop] && Roll(100) < 6) { p.weeds = true; newWeeds++; }
            }
            for(int n=0;n<4;n++) if(helped[n])State.pets[n].bond++;
            if(helped[3] && State.weather==0 && State.storedWater>0)State.storedWater--;
            State.playerHp=State.playerMaxHp; State.day++; State.timeOfDay = .22f; State.weather = State.forecast; State.forecast = Roll(100) < 35 ? 1 : 0; State.tripsToday = 0;
            if(State.weather==1 && State.pond)State.storedWater=Math.Min(3,State.storedWater+1);
            State.farmEvent = Roll(100) < 12 ? 1 : Roll(100) < 12 ? 2 : 0;
            if (State.weather == 1) foreach (WorldPlot p in State.plots) if (p.crop >= 0) p.water = Math.Min(2, p.water + 1);
            if (State.farmEvent == 1) foreach (WorldPlot p in State.plots) if (p.crop >= 0) p.water = Math.Min(2, p.water + 1);
            CheckPetVisitors();
            Say("第 " + State.day + " 天。今天" + (State.weather == 1 ? "下雨" : "晴朗") + (State.farmEvent == 1 ? "，晨露滋润田地" : State.farmEvent == 2 ? "，田间生机活跃" : "") + "。", true);
            BuildMap();
        }

        private void CheckPetVisitors()
        {
            bool waterCrop = false, berry = false, bloomingFlower = false; int vegetables = 0;
            foreach (WorldPlot p in State.plots)
            {
                if (p.crop == 3 || p.crop == 6) waterCrop = true;
                if (p.crop == 2) berry = true;
                if (p.crop == 5 && p.growth >= WorldCatalog.GrowDays[5]) bloomingFlower = true;
                if (p.crop == 0 || p.crop == 1 || p.crop == 3) vegetables++;
            }
            bool[] eligible = { State.pond && waterCrop, vegetables >= 3, berry };
            for (int i = 0; i < 3; i++)
            {
                if (!eligible[i] || State.pets[i].owned || State.visitReady[i]) continue;
                State.visitWait[i]++;
                if (State.visitWait[i] >= 3 || Roll(100) < (i == 0 && State.weather == 1 ? 70 : 45) + (bloomingFlower ? 20 : 0)) State.visitReady[i] = true;
            }
        }

        public void TryInvitePet(int id)
        {
            if (id < 0 || id >= 3 || !State.visitReady[id] || State.pets[id].owned) { Say("这只宠物还没有来访。", false); return; }
            State.visitReady[id] = false; State.pets[id].owned = true; State.pets[id].inTeam = TeamCount() < 3; State.pets[id].personality = 1 + Roll(3);
            Say(WorldCatalog.PetNames[id] + "入住农场了！", true); BuildMap();
        }

        public void TogglePetTeam(int id)
        {
            if (id < 0 || id >= 4 || !State.pets[id].owned) return;
            if (!State.pets[id].inTeam && TeamCount() >= 3) { Say("队伍最多 3 只宠物。", false); return; }
            State.pets[id].inTeam = !State.pets[id].inTeam; Say("已调整出战队伍。", true); if(State.area==0) BuildMap();
        }
        private int TeamCount() { int count = 0; foreach (WorldPet p in State.pets) if (p.owned && p.inTeam) count++; return count; }

        bool WouldFlood() => State.area==0 && PlayerTransform.position.x>=16.5f && PlayerTransform.position.x<=20.5f && PlayerTransform.position.y>=4.5f && PlayerTransform.position.y<=7.5f;
        public void BuildPond()
        {
            if (State.pond || State.wood < 4 || State.stone < 2) { Say("浅水池需要 4 木材、2 石头。", false); return; }
            if(WouldFlood()) PlayerTransform.position=new Vector3(16,7,-.2f);
            State.wood -= 4; State.stone -= 2; State.pond = true; State.storedWater=2; Say("浅水池建好了，水生作物可能引来露珠兽。", true); BuildMap();
        }

        public void AcceptQuest() { if (!State.questAccepted) { State.questAccepted = true; Say("主线开始：调查干涸河岸。", true); } }
        public void ExploreRiver()
        {
            if (State.area != 1 || State.tripsToday >= 2) { Say("今天的河岸调查已完成。", false); return; }
            State.tripsToday++;
            for(int id=4;id<=5;id++) if(!State.unlocked[id]) { State.unlocked[id]=true; State.seeds[id]++; }
            if (State.questAccepted && State.riverClues < 3) State.riverClues++;
            Survey();
        }
        public void OnBossPacified() { if (!State.bossPacified) { State.bossPacified = true; State.wood += 3; State.stone += 2; Say("旱壳龟平静下来。回农场准备修复水路。", true); } }
        public void RestoreRiver()
        {
            if (!State.bossPacified || State.riverRestored || State.wood < 4 || State.stone < 2 || State.produce[6] < 1) { Say("修复水路需 4 木材、2 石头、1 苔瓜。", false); return; }
            State.wood -= 4; State.stone -= 2; State.Consume(6,1); State.riverRestored = true; State.unlocked[7] = true; State.seeds[7] += 2;
            Say("河水重新流入谷地！河芦稻已解锁。", true); BuildMap();
        }
        public void TryRecruitBoss()
        {
            if (!State.riverRestored || State.bossRecruited || !State.pond || State.produce[3] < 2) { Say("收服旱壳龟需浅水池和 2 个水芽菜。", false); return; }
            State.Consume(3,2); State.bossRecruited = true; State.pets[3].owned = true; State.pets[3].personality = 1 + Roll(3);
            State.pets[3].inTeam = TeamCount() < 3; Say("旱壳龟成为农场守护者。", true); BuildMap();
        }

        public void TryInteract()
        {
            if (State.area==0 && Vector2.Distance(PlayerTransform.position,new Vector2(8,13))<2.1f) { GetComponent<WorldHUD>().OpenShop(); return; }
            if (State.area==0 && Vector2.Distance(PlayerTransform.position,new Vector2(16,11))<1.6f) { Sleep(); return; }
            if (State.area == 0 && PlayerTransform.position.x > 20.5f && Mathf.Abs(PlayerTransform.position.y - 9) < 3) { EnterRiver(); return; }
            if (State.area == 1 && PlayerTransform.position.x < 3f && Mathf.Abs(PlayerTransform.position.y - 11) < 3) { EnterFarm(); return; }
            if (State.area == 1 && Vector2.Distance(PlayerTransform.position, new Vector2(25, 11)) < 2.2f) { EnterCave(); return; }
            if (State.area == 2 && Vector2.Distance(PlayerTransform.position, new Vector2(2, 11)) < 2.2f) { SwitchFloor(State.caveFloor-1); return; }
            if (State.area == 2 && Vector2.Distance(PlayerTransform.position, new Vector2(25, 15)) < 2.2f) { SwitchFloor(State.caveFloor+1); return; }
            if(State.area==1 && RiverPickup())return;
            if(State.area==0 && Vector2.Distance(PlayerTransform.position,new Vector2(4,11))<2.1f){
                if(!State.questAccepted) AcceptQuest();
                else Say(State.riverRestored?"回响树的新叶指向迷雾树林。":"沿东边的小路去河岸，过桥向北寻找紫晶。");
                return;
            }
            if (State.area == 1 && Vector2.Distance(PlayerTransform.position, new Vector2(21, 15)) < 2.2f) { ExploreRiver(); return; }
            Say("这里没有可交互的物品。", false);
        }

        private void ChangeArea(int area, Vector2 spawn)
        {
            State.area = area; PlayerTransform.position = new Vector3(spawn.x, spawn.y, -.2f);
            State.playerX = spawn.x; State.playerY = spawn.y;
            BuildMap(); Save();
        }
        public void EnterRiver() { if (State.area == 0) { ChangeArea(1, new Vector2(2, 11)); Say("沿路向东过桥，向北调查紫晶，向东进入矿洞。E 互动。", true); } }
        public void EnterFarm() { if (State.area == 1) { ChangeArea(0, new Vector2(20, 9)); Say("回到农场。", true); } }
        public void EnterCave() { if (State.area == 1) { ChangeArea(2, new Vector2(2, 11)); Say("进入地下洞穴。面向岩壁使用镐。", true); } }
        public void ExitCave() { if (State.area == 2) { ChangeArea(1, new Vector2(25, 11)); Say("返回河岸。", true); } }

        public void Say(string text) { Say(text, false); }
        private void Say(string text, bool save) { Notice = text; if (save) Save(); }
        private int Roll(int max) { unchecked { State.rng = (int)((uint)State.rng * 1664525u + 1013904223u); } return (int)((uint)State.rng % (uint)max); }

    }
}