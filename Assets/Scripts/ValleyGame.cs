using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FirstRain
{
    public class CombatPet
    {
        public int id;
        public int hp;
        public int maxHp;
        public int row;
        public bool acted;
        public bool moved;
        public bool guarding;
        public bool strongGuard;
    }

    public class CombatData
    {
        public bool boss;
        public int enemyHp;
        public int enemyMaxHp;
        public int phase = 1;
        public int round = 1;
        public int intentRow = 1;
        public int[] terrain = new int[3];
        public int[] terrainTurns = new int[3];
        public List<CombatPet> team = new List<CombatPet>();
    }

    public partial class ValleyGame : MonoBehaviour
    {
        private SaveData game;
        private CombatData combat;
        private int screen;
        private int tool;
        private int selectedSeed;
        private int workPet = -1;
        private int combatPet;
        private int targetRow = 1;
        private string notice = "欢迎来到苔芽谷。先种下第一批作物吧。";
        private string savePath;

        private void Awake()
        {
            savePath = Path.Combine(Application.persistentDataPath, "first_rain_save.json");
            LoadGame();
        }

        private void NewGame()
        {
            game = new SaveData();
            game.seeds[0] = 3;
            game.seeds[1] = 2;
            game.seeds[2] = 1;
            game.unlocked[0] = game.unlocked[1] = game.unlocked[2] = true;
            for (int i = 0; i < game.plots.Length; i++) game.plots[i] = new PlotData();
            for (int i = 0; i < game.pets.Length; i++) game.pets[i] = new PetData();
            game.plots[18].tilled = true;
            game.plots[19].tilled = true;
            game.plots[26].tilled = true;
            game.forecast = Roll(100) < 35 ? 1 : 0;
            SaveGame();
        }

        private void LoadGame()
        {
            if (!File.Exists(savePath)) { NewGame(); return; }
            if (TryLoadSave(savePath)) return;
            string backupPath = savePath + ".bak";
            if (TryLoadSave(backupPath))
            {
                notice = "已从备份恢复存档。";
                try { File.Copy(backupPath, savePath, true); }
                catch (Exception e) { Debug.LogWarning("恢复备份文件失败：" + e.Message); }
                return;
            }
            try
            {
                File.Copy(savePath, savePath + ".corrupt", true);
            }
            catch (Exception e) { Debug.LogWarning("备份损坏存档失败：" + e.Message); }
            NewGame();
            notice = "原存档无法读取，已保留损坏文件并开始新游戏。";
        }

        private bool TryLoadSave(string path)
        {
            if (!File.Exists(path)) return false;
            try
            {
                SaveData loaded = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (loaded == null || loaded.plots == null || loaded.plots.Length != 48 || loaded.pets == null || loaded.pets.Length != 4)
                    throw new Exception("存档格式不完整");
                game = loaded;
                if (game.harvests == null) game.harvests = new List<HarvestData>();
                if (game.seeds == null) game.seeds = new int[8];
                if (game.unlocked == null) game.unlocked = new bool[8];
                if (game.supplies == null) game.supplies = new int[6];
                if (game.boostedSupplies == null) game.boostedSupplies = new int[6];
                if (game.visitWait == null) game.visitWait = new int[3];
                if (game.visitReady == null) game.visitReady = new bool[3];
                Array.Resize(ref game.seeds, 8);
                Array.Resize(ref game.unlocked, 8);
                Array.Resize(ref game.supplies, 6);
                Array.Resize(ref game.boostedSupplies, 6);
                Array.Resize(ref game.visitWait, 3);
                Array.Resize(ref game.visitReady, 3);
                for (int i = 0; i < game.plots.Length; i++) if (game.plots[i] == null) game.plots[i] = new PlotData();
                for (int i = 0; i < game.pets.Length; i++) if (game.pets[i] == null) game.pets[i] = new PetData();
                for (int i = 0; i < game.pets.Length; i++)
                    if (game.pets[i].owned && game.pets[i].personality == 0)
                        game.pets[i].personality = 1 + Roll(3);
                game.harvests.RemoveAll(h => h == null || h.crop < 0 || h.crop >= Catalog.crops.Length || h.count <= 0);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("读取存档失败（" + path + "）：" + e.Message);
                return false;
            }
        }

        private void SaveGame()
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                string temporaryPath = savePath + ".tmp";
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(game, true));
                if (File.Exists(savePath)) File.Copy(savePath, savePath + ".bak", true);
                File.Copy(temporaryPath, savePath, true);
                File.Delete(temporaryPath);
            }
            catch (Exception e) { Debug.LogWarning("保存失败：" + e.Message); }
        }

        private int Roll(int max)
        {
            unchecked { game.rng = (int)((uint)game.rng * 1664525u + 1013904223u); }
            return (int)((uint)game.rng % (uint)max);
        }

        private void Say(string message)
        {
            notice = message;
            SaveGame();
        }

        private int CountCrop(int id)
        {
            int result = 0;
            foreach (HarvestData h in game.harvests) if (h.crop == id) result += h.count;
            return result;
        }

        private void AddCrop(int id, int count, int quality, int trait)
        {
            foreach (HarvestData h in game.harvests)
            {
                if (h.crop == id && h.quality == quality && h.trait == trait) { h.count += count; return; }
            }
            game.harvests.Add(new HarvestData { crop = id, count = count, quality = quality, trait = trait });
        }

        private bool SpendCrop(int id, int count, int desiredTrait, out bool boosted)
        {
            boosted = false;
            if (CountCrop(id) < count) return false;
            for (int pass = 0; pass < 3 && count > 0; pass++)
            {
                for (int i = game.harvests.Count - 1; i >= 0 && count > 0; i--)
                {
                    HarvestData h = game.harvests[i];
                    if (h.crop != id) continue;
                    if (pass == 0 && h.trait != desiredTrait) continue;
                    if (pass == 1 && (h.trait == desiredTrait || h.quality == 0)) continue;
                    int take = Math.Min(count, h.count);
                    count -= take;
                    h.count -= take;
                    if (h.trait == desiredTrait || h.quality > 0) boosted = true;
                    if (h.count == 0) game.harvests.RemoveAt(i);
                }
            }
            return true;
        }

        private bool HasCropPlanted(int id)
        {
            foreach (PlotData p in game.plots) if (p.crop == id) return true;
            return false;
        }

        private bool HasBloomingFlower()
        {
            foreach (PlotData p in game.plots) if (p.crop == 5 && p.growth >= Catalog.crops[5].days) return true;
            return false;
        }

        private bool InWorkRange(int pet, int plotIndex, int radius)
        {
            PetData worker = game.pets[pet];
            return worker.owned && worker.workX >= 0 &&
                   Math.Abs(plotIndex % 8 - worker.workX) <= radius &&
                   Math.Abs(plotIndex / 8 - worker.workY) <= radius;
        }

        private int VegetablePlots()
        {
            int count = 0;
            foreach (PlotData p in game.plots) if (p.crop == 0 || p.crop == 1 || p.crop == 3) count++;
            return count;
        }

        private void ClickPlot(int index)
        {
            PlotData p = game.plots[index];
            int x = index % 8;
            int y = index / 8;
            if (workPet >= 0)
            {
                game.pets[workPet].workX = x;
                game.pets[workPet].workY = y;
                Say(Catalog.petNames[workPet] + "开始照料附近田地。");
                workPet = -1;
                return;
            }
            switch (tool)
            {
                case 0:
                    if (p.tilled || p.crop >= 0) { Say("这里已经是田地。请选择播种或照料工具。"); return; }
                    p.tilled = true;
                    if (Roll(3) == 0) game.wood++;
                    Say("开垦了一块田地。");
                    break;
                case 1:
                    if (!p.tilled || p.crop >= 0) { Say("请在空田地上播种。"); return; }
                    if (game.seeds[selectedSeed] <= 0) { Say("没有这种种子了，可在右侧购买。"); return; }
                    game.seeds[selectedSeed]--;
                    p.crop = selectedSeed;
                    p.growth = p.water = p.care = 0;
                    p.fertilized = p.weeds = p.pruned = p.hasHarvested = false;
                    if (game.weather == 1) p.water = 1;
                    Say("种下了" + Catalog.crops[selectedSeed].name + "。");
                    break;
                case 2:
                    if (p.crop < 0) { Say("这里还没有作物。"); return; }
                    if (p.water >= 2) { Say("土壤已经饱水。"); return; }
                    p.water++;
                    Say("浇过水了。土壤现在" + (p.water == 2 ? "饱水" : "湿润") + "。");
                    break;
                case 3:
                    if (p.crop < 0 || p.fertilized || game.compost <= 0) { Say("这块田不能再施肥，或堆肥不足。"); return; }
                    game.compost--;
                    p.fertilized = true;
                    p.care++;
                    Say("施了堆肥，优质收成和特殊属性更容易出现。");
                    break;
                case 4:
                    if (!p.weeds) { Say("这块田没有杂草。"); return; }
                    p.weeds = false;
                    p.care++;
                    Say("清除了杂草。");
                    break;
                case 5:
                    HarvestPlot(p);
                    break;
                case 6:
                    if (p.crop != 2 || !p.hasHarvested || p.growth >= Catalog.crops[2].days || p.pruned) { Say("只有收获后的晨莓植株可以修枝。"); return; }
                    p.pruned = true;
                    p.growth = Math.Min(Catalog.crops[2].days, p.growth + 1);
                    Say("已为晨莓修枝，下次复收会更快。");
                    break;
            }
        }

        private void HarvestPlot(PlotData p)
        {
            if (p.crop < 0 || p.growth < Catalog.crops[p.crop].days) { Say("这块田的作物还没有成熟。"); return; }
            int id = p.crop;
            CropInfo info = Catalog.crops[id];
            int quality = Roll(100) < Math.Min(65, 10 + p.care * 10 + (p.fertilized ? 10 : 0)) ? 1 : 0;
            int specialChance = Math.Min(50, 20 + p.care * 5 + (p.fertilized ? 10 : 0));
            int plotIndex = Array.IndexOf(game.plots, p);
            if (plotIndex >= 0 && game.pets[0].form == 2 && InWorkRange(0, plotIndex, 1))
                specialChance = Math.Min(65, specialChance + 15);
            int trait = Roll(100) < specialChance ? info.traits[Roll(info.traits.Length)] : 0;
            if (trait != 0 && (id == 3 || id == 6 || id == 7) && game.weather == 1 && Roll(3) == 0) trait = 1;
            int amount = info.yield;
            AddCrop(id, amount, quality, trait);
            game.seeds[id] += Roll(3) == 0 ? 1 : 0;
            if (trait == 3) game.seeds[id]++;
            if (info.regrow > 0)
            {
                p.growth = info.days - info.regrow;
                p.hasHarvested = true;
                p.pruned = false;
                p.fertilized = false;
                p.care = 0;
            }
            else { p.crop = -1; p.growth = p.water = p.care = 0; p.fertilized = p.weeds = p.hasHarvested = false; }
            if (!game.firstHarvest)
            {
                game.firstHarvest = true;
                game.unlocked[3] = game.unlocked[6] = true;
                Say("第一次收获！回响树传来微弱的求助声，水芽菜和苔瓜种子已上架。");
            }
            else Say("收获" + info.name + " ×" + amount + "，品质：" + (quality == 1 ? "优质" : "普通") + "，属性：" + Catalog.traitNames[trait] + "。");
        }

        private void BuySeed(int id)
        {
            if (!game.unlocked[id]) { Say("这种作物尚未发现。"); return; }
            if (game.coins < Catalog.crops[id].seedCost) { Say("金币不足。"); return; }
            game.coins -= Catalog.crops[id].seedCost;
            game.seeds[id]++;
            Say("购买了" + Catalog.crops[id].name + "种子。");
        }

        private void SellHarvest(int index)
        {
            if (index < 0 || index >= game.harvests.Count) return;
            HarvestData h = game.harvests[index];
            int price = Catalog.crops[h.crop].sellPrice;
            int each = Mathf.RoundToInt(price * (h.quality == 1 ? 1.25f : 1f) * (h.trait > 0 ? 1.1f : 1f));
            int total = each * h.count;
            string name = Catalog.crops[h.crop].name;
            game.coins += total;
            game.harvests.RemoveAt(index);
            Say("出售" + name + "，获得 " + total + " 金币。");
        }

        private void Craft(int id)
        {
            int crop = Catalog.supplyCrop[id];
            bool boost;
            if (!SpendCrop(crop, 2, Catalog.supplyTrait[id], out boost)) { Say("需要 2 个" + Catalog.crops[crop].name + "。"); return; }
            if (boost) game.boostedSupplies[id]++; else game.supplies[id]++;
            Say("制作了" + (boost ? "精选" : "普通") + Catalog.supplyNames[id] + "。");
        }

        private void BuildPond()
        {
            if (game.pond) { Say("浅水池已经建好。"); return; }
            if (game.wood < 4 || game.stone < 2) { Say("建造浅水池需要 4 木材、2 石头。"); return; }
            game.wood -= 4;
            game.stone -= 2;
            game.pond = true;
            Say("浅水池建好了。种些水芽菜或苔瓜，可能会迎来露珠兽。");
        }

        private void NextDay()
        {
            int weedCount = 0;
            for (int i = 0; i < game.plots.Length; i++)
            {
                PlotData p = game.plots[i];
                if (p.crop < 0) continue;
                bool petWatered = false;
                for (int pet = 0; pet < 4; pet++)
                {
                    PetData companion = game.pets[pet];
                    if (!companion.owned || companion.workX < 0) continue;
                    int range = pet == 0 && companion.form == 1 ? 2 : 1;
                    if (Math.Abs(i % 8 - companion.workX) <= range && Math.Abs(i / 8 - companion.workY) <= range)
                    {
                        if (pet == 0) { p.water = Math.Min(2, p.water + 1); petWatered = true; }
                        if (pet == 1 && (p.crop == 0 || p.crop == 1 || p.crop == 3)) p.care++;
                        if (pet == 2 && p.crop == 2) p.care++;
                        if (pet == 3 && game.storedWater > 0) { p.water = Math.Min(2, p.water + 1); petWatered = true; }
                        if (companion.personality == 1) p.care++;
                    }
                }
                bool canGrow = p.water > 0 || p.crop == 1;
                if (canGrow && p.growth < Catalog.crops[p.crop].days)
                {
                    p.growth++;
                    if (p.water == 2 || petWatered || p.fertilized) p.care++;
                    if (p.crop == 4 && game.weather == 0) p.care++;
                    if (p.crop == 7 && game.weather == 1 && p.growth < Catalog.crops[p.crop].days) p.growth++;
                }
                if (p.water > 0) p.water--;
                if (!p.weeds && weedCount == 0 && p.growth > 0 && p.growth < Catalog.crops[p.crop].days && Roll(100) < 7)
                {
                    p.weeds = true;
                    weedCount++;
                }
            }
            if (game.storedWater > 0 && game.weather == 0 && game.pets[3].owned && game.pets[3].workX >= 0) game.storedWater--;
            game.day++;
            game.riverTripsToday = 0;
            game.weather = game.forecast;
            game.forecast = Roll(100) < 35 ? 1 : 0;
            if (game.weather == 1)
            {
                foreach (PlotData p in game.plots) if (p.crop >= 0) p.water = Math.Min(2, p.water + 1);
                if (game.pets[3].owned) game.storedWater = Math.Min(3, game.storedWater + 1);
            }
            CheckVisitors();
            Say("第 " + game.day + " 天。今天" + WeatherName(game.weather) + "，明天预报" + WeatherName(game.forecast) + "。");
        }

        private string WeatherName(int value) { return value == 1 ? "有雨" : "晴朗"; }

        private void CheckVisitors()
        {
            bool[] habitat = { game.pond && (HasCropPlanted(3) || HasCropPlanted(6)), VegetablePlots() >= 3, HasCropPlanted(2) };
            int flowerBonus = HasBloomingFlower() ? 20 : 0;
            for (int i = 0; i < 3; i++)
            {
                if (game.pets[i].owned || game.visitReady[i] || !habitat[i]) continue;
                game.visitWait[i]++;
                int chance = (i == 0 && game.weather == 1 ? 70 : 45) + flowerBonus;
                if (game.visitWait[i] >= 3 || Roll(100) < chance) game.visitReady[i] = true;
            }
        }

        private void InvitePet(int id)
        {
            if (!game.visitReady[id] || game.pets[id].owned) { Say("这只宠物还没有来访。"); return; }
            if (id == 0 && (!game.pond || !(HasCropPlanted(3) || HasCropPlanted(6)))) { Say("露珠兽需要浅水池和水生作物。"); return; }
            game.pets[id].owned = true;
            game.pets[id].personality = 1 + Roll(3);
            game.visitReady[id] = false;
            if (TeamCount() < 3) game.pets[id].inTeam = true;
            Say(Catalog.petNames[id] + "愿意留在农场了！它的个性是" + Catalog.personalityNames[game.pets[id].personality] + "。");
        }

        private int TeamCount()
        {
            int count = 0;
            foreach (PetData pet in game.pets) if (pet.owned && pet.inTeam) count++;
            return count;
        }

        private void ToggleTeam(int id)
        {
            if (!game.pets[id].owned) return;
            if (!game.pets[id].inTeam && TeamCount() >= 3) { Say("出战队伍最多 3 只。先让一只宠物休息。"); return; }
            game.pets[id].inTeam = !game.pets[id].inTeam;
            Say(Catalog.petNames[id] + (game.pets[id].inTeam ? "加入出战队伍。" : "留在农场休息。"));
        }

        private void GiveGift(int id, int crop)
        {
            if (!game.pets[id].owned) return;
            bool boost;
            if (!SpendCrop(crop, 1, 2, out boost)) { Say("没有可赠送的" + Catalog.crops[crop].name + "。"); return; }
            game.pets[id].bond += boost ? 2 : 1;
            Say(Catalog.petNames[id] + "很喜欢礼物，亲密度增加" + (boost ? " 2" : " 1") + "。");
        }

        private void GiveJam(int id)
        {
            if (!game.pets[id].owned) return;
            bool boost = game.boostedSupplies[2] > 0;
            if (!boost && game.supplies[2] <= 0) { Say("没有晨莓果酱，可在制作台制作。"); return; }
            if (boost) game.boostedSupplies[2]--; else game.supplies[2]--;
            game.pets[id].bond += boost ? 3 : 2;
            Say(Catalog.petNames[id] + "吃了果酱，亲密度增加" + (boost ? " 3" : " 2") + "。");
        }

        private void EvolveDew(int form)
        {
            PetData p = game.pets[0];
            if (!p.owned || p.level < 3 || p.bond < 3) { Say("露珠兽需要达到 3 级和 3 点亲密度。"); return; }
            p.form = form;
            Say("露珠兽切换为" + (form == 1 ? "泉灵" : "雾灵") + "形态。");
        }

        private void StartQuest()
        {
            if (game.questAccepted) return;
            game.questAccepted = true;
            Say("主线已接取：调查干涸河岸。你可以随时回农场继续生活。");
        }

        private void RiverTrip()
        {
            if (game.riverTripsToday >= 2) { Say("今天已探索两次，休息后再来吧。"); return; }
            if (TeamCount() == 0) { Say("先邀请一只宠物并将它编入队伍。"); return; }
            game.riverTripsToday++;
            game.riverRuns++;
            game.wood += 1 + Roll(2);
            game.stone += 1 + Roll(2);
            if (!game.unlocked[4]) { game.unlocked[4] = game.unlocked[5] = true; game.seeds[4]++; game.seeds[5]++; }
            if (game.questAccepted && game.riverClues < 3) game.riverClues++;
            if (Roll(100) < 60) StartBattle(false);
            else Say("在河岸找到了木材、石头和水路的线索。探索线索 " + game.riverClues + "/3。");
            SaveGame();
        }

        private void RestoreRiver()
        {
            if (!game.bossDefeated || game.riverRestored) return;
            if (game.wood < 4 || game.stone < 2 || CountCrop(6) < 1) { Say("修复水路需要 4 木材、2 石头和 1 个苔瓜。"); return; }
            bool ignored;
            SpendCrop(6, 1, -1, out ignored);
            game.wood -= 4;
            game.stone -= 2;
            game.riverRestored = true;
            game.unlocked[7] = true;
            game.seeds[7] += 2;
            Say("河水重新流进谷地！河芦稻已解锁，回响树留下了迷雾树林的线索。");
        }

        private void RecruitBoss()
        {
            if (!game.riverRestored || game.bossJoined) return;
            if (!game.pond || CountCrop(3) < 2) { Say("邀请旱壳龟需要浅水池和 2 个水芽菜。"); return; }
            bool ignored;
            SpendCrop(3, 2, -1, out ignored);
            game.bossJoined = true;
            game.pets[3].owned = true;
            game.pets[3].personality = 1 + Roll(3);
            Say("旱壳龟成为农场守护者！它的个性是" + Catalog.personalityNames[game.pets[3].personality] + "。");
        }

        private void StartBattle(bool boss)
        {
            if (TeamCount() == 0) { Say("请先编入至少一只宠物。"); return; }
            if (boss && (!game.questAccepted || game.riverClues < 3 || game.bossDefeated))
            {
                Say("先完成河岸调查，再挑战旱壳龟。");
                return;
            }
            combat = new CombatData { boss = boss, enemyMaxHp = boss ? 130 : 52, enemyHp = boss ? 130 : 52 };
            for (int i = 0; i < game.pets.Length; i++)
                if (game.pets[i].owned && game.pets[i].inTeam)
                    combat.team.Add(new CombatPet { id = i, maxHp = 34 + game.pets[i].level * 7, hp = 34 + game.pets[i].level * 7, row = combat.team.Count });
            combat.intentRow = Roll(3);
            combatPet = 0;
            targetRow = 1;
            Say(boss ? "旱壳龟挡住水路。它的动作会提前标记在战场上。" : "河岸的失衡生物出现了。观察预告，再安排宠物行动。");
        }

        private CombatPet SelectedFighter()
        {
            if (combat == null || combatPet < 0 || combatPet >= combat.team.Count) return null;
            return combat.team[combatPet];
        }

        private void MoveFighter(int row)
        {
            CombatPet pet = SelectedFighter();
            if (pet == null || pet.hp <= 0 || pet.moved) { Say("这只宠物本回合不能再移动。"); return; }
            pet.row = row;
            pet.moved = true;
            Say(Catalog.petNames[pet.id] + "移动到了" + LaneName(row) + "。");
        }

        private string LaneName(int row) { return row == 0 ? "上路" : row == 1 ? "中路" : "下路"; }

        private void CombatAction(int action)
        {
            CombatPet pet = SelectedFighter();
            if (pet == null || pet.hp <= 0 || pet.acted) { Say("这只宠物本回合已经行动。"); return; }
            int power = 10 + game.pets[pet.id].level * 3;
            if (game.pets[pet.id].personality == 2 && pet.hp <= pet.maxHp / 2) power += 4;
            string actionName = "普通攻击";
            if (action == 1)
            {
                power += pet.id == 2 ? 8 : 5;
                if (pet.id == 0 || pet.id == 3)
                {
                    combat.terrain[targetRow] = 1;
                    combat.terrainTurns[targetRow] = pet.id == 0 && game.pets[0].form == 1 ? 3 : 2;
                    actionName = "涌泉";
                }
                else if (pet.id == 1) { combat.terrain[targetRow] = 2; combat.terrainTurns[targetRow] = 2; actionName = "藤缚"; }
                else { combat.terrain[targetRow] = 3; combat.terrainTurns[targetRow] = 2; actionName = "火尾"; }
            }
            if (action == 2)
            {
                pet.guarding = true;
                pet.strongGuard = false;
                pet.acted = true;
                Say(Catalog.petNames[pet.id] + "做好了防御准备。");
                return;
            }
            if (pet.row == targetRow) power += 3;
            if (combat.terrain[targetRow] == 1 && (pet.id == 0 || pet.id == 3)) power += 5;
            if (combat.terrain[targetRow] == 2) power += 3;
            if (combat.terrain[targetRow] == 3 && pet.id == 2) power += 5;
            if (combat.boss && combat.phase == 1 && combat.terrain[targetRow] != 1) power = Mathf.Max(1, power - 4);
            combat.enemyHp = Mathf.Max(0, combat.enemyHp - power);
            pet.acted = true;
            Say(Catalog.petNames[pet.id] + "使用" + actionName + "，造成 " + power + " 点伤害。");
            CheckEnemyHp();
        }

        private void UseSupply(int id)
        {
            CombatPet pet = SelectedFighter();
            if (pet == null || pet.hp <= 0 || pet.acted) { Say("请先选择能够行动的宠物。"); return; }
            bool boost = game.boostedSupplies[id] > 0;
            if (!boost && game.supplies[id] <= 0) { Say("背包里没有" + Catalog.supplyNames[id] + "。"); return; }
            if (boost) game.boostedSupplies[id]--; else game.supplies[id]--;
            int extra = boost ? 8 : 0;
            if (id == 0) pet.hp = Math.Min(pet.maxHp, pet.hp + 10 + extra);
            if (id == 1) pet.hp = Math.Min(pet.maxHp, pet.hp + 17 + extra);
            if (id == 2) game.pets[pet.id].bond += boost ? 2 : 1;
            if (id == 3) { combat.terrain[targetRow] = 1; combat.terrainTurns[targetRow] = boost ? 3 : 2; }
            if (id == 4) { pet.guarding = true; pet.strongGuard = boost; }
            if (id == 5) foreach (CombatPet ally in combat.team) ally.hp = Math.Min(ally.maxHp, ally.hp + 8 + extra);
            pet.acted = true;
            Say("使用了" + (boost ? "精选" : "") + Catalog.supplyNames[id] + "。");
        }

        private void CheckEnemyHp()
        {
            if (combat == null) return;
            if (combat.enemyHp <= 0)
            {
                bool wasBoss = combat.boss;
                combat = null;
                foreach (PetData p in game.pets)
                {
                    if (!p.owned || !p.inTeam) continue;
                    p.xp += wasBoss ? 3 : 1;
                    p.bond++;
                    while (p.xp >= p.level * 2) { p.xp -= p.level * 2; p.level++; }
                }
                game.wood += wasBoss ? 3 : 1;
                game.stone += wasBoss ? 2 : 1;
                if (wasBoss) { game.bossDefeated = true; Say("旱壳龟平静下来。回农场准备材料，修复水路吧！"); }
                else Say("战斗胜利！宠物获得经验，河岸材料已放入仓库。");
                return;
            }
            if (combat.boss && combat.phase == 1 && combat.enemyHp <= combat.enemyMaxHp / 2)
            {
                combat.phase = 2;
                for (int i = 0; i < 3; i++) { combat.terrain[i] = 1; combat.terrainTurns[i] = 2; }
                Say("旱壳龟进入急流阶段！水流将改变宠物站位。");
            }
        }

        private void EndCombatRound()
        {
            if (combat == null) return;
            int damage = combat.boss ? (combat.phase == 1 ? 15 : 17) : 10;
            int hits = 0;
            foreach (CombatPet pet in combat.team)
            {
                if (pet.hp <= 0 || pet.row != combat.intentRow) continue;
                int actual = pet.guarding ? (pet.strongGuard ? damage / 4 : damage / 2) : damage;
                if (combat.terrain[combat.intentRow] == 2) actual = Mathf.Max(1, actual - 4);
                if (game.pets[pet.id].personality == 3) actual = Mathf.Max(1, actual - 3);
                pet.hp = Math.Max(0, pet.hp - actual);
                hits++;
            }
            bool alive = false;
            foreach (CombatPet pet in combat.team) if (pet.hp > 0) alive = true;
            if (!alive)
            {
                combat = null;
                Say("队伍暂时撤退了。材料和农场进度均已保留，可以再次挑战。");
                return;
            }
            if (combat.boss && combat.phase == 2)
                foreach (CombatPet pet in combat.team) if (pet.hp > 0) pet.row = (pet.row + 1) % 3;
            for (int i = 0; i < 3; i++)
            {
                if (combat.terrainTurns[i] > 0) combat.terrainTurns[i]--;
                if (combat.terrainTurns[i] == 0) combat.terrain[i] = 0;
            }
            foreach (CombatPet pet in combat.team) { pet.acted = pet.moved = pet.guarding = pet.strongGuard = false; }
            combat.round++;
            combat.intentRow = Roll(3);
            Say("第 " + combat.round + " 回合。敌人下一次攻击" + LaneName(combat.intentRow) + "；上一回合命中 " + hits + " 只宠物。");
        }
    }
}
