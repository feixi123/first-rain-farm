using System;
using System.IO;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private static void MapLegacyPlot(int i, out int x, out int y)
        {
            if (i < 20) { x = 7 + i % 5; y = 6 + i / 5; }
            else { int second = i - 20; x = 3 + second % 14; y = 1 + second / 14; }
        }

        // Called only when no first_rain_world.json exists. The legacy file is read-only.
        private bool ImportLegacy()
        {
            string oldPath = Path.Combine(Application.persistentDataPath, "first_rain_save.json");
            if (File.Exists(savePath) || !File.Exists(oldPath)) return false;
            try
            {
                SaveData old = JsonUtility.FromJson<SaveData>(File.ReadAllText(oldPath));
                if (old == null || old.plots == null || old.plots.Length != 48 || old.pets == null || old.pets.Length != 4)
                    return false;

                WorldState converted = new WorldState();
                converted.day = Math.Max(1, old.day);
                converted.weather = old.weather;
                converted.forecast = old.forecast;
                converted.coins = Math.Max(0, old.coins);
                converted.wood = Math.Max(0, old.wood);
                converted.stone = Math.Max(0, old.stone);
                converted.compost = Math.Max(0, old.compost);
                converted.rng = old.rng == 0 ? 284743 : old.rng;
                converted.storedWater = Math.Max(0, old.storedWater);
                converted.pond = old.pond;
                converted.questAccepted = old.questAccepted;
                converted.riverClues = Math.Max(0, old.riverClues);
                converted.tripsToday = Math.Max(0, old.riverTripsToday);
                converted.bossPacified = old.bossDefeated;
                converted.riverRestored = old.riverRestored;
                converted.bossRecruited = old.bossJoined;
                converted.area = 0;
                converted.playerX = 12;
                converted.playerY = 9;

                for (int i = 0; i < 8; i++)
                {
                    converted.seeds[i] = old.seeds != null && i < old.seeds.Length ? Math.Max(0, old.seeds[i]) : 0;
                    converted.unlocked[i] = old.unlocked != null && i < old.unlocked.Length && old.unlocked[i];
                }
                converted.unlocked[0] = converted.unlocked[1] = converted.unlocked[2] = true;
                if (old.firstHarvest) converted.unlocked[3] = converted.unlocked[6] = true;
                if (old.riverRestored) converted.unlocked[7] = true;

                for (int i = 0; i < converted.plots.Length; i++) converted.plots[i] = new WorldPlot();
                for (int i = 0; i < 48; i++)
                {
                    MapLegacyPlot(i, out int x, out int y);
                    PlotData source = old.plots[i];
                    if (source == null) continue;
                    WorldPlot target = converted.plots[y * 24 + x];
                    target.tilled = source.tilled;
                    target.crop = source.crop >= 0 && source.crop < 8 ? source.crop : -1;
                    target.growth = Math.Max(0, source.growth);
                    target.water = Math.Min(2, Math.Max(0, source.water));
                    target.care = Math.Max(0, source.care);
                    target.fertilized = source.fertilized;
                    target.weeds = source.weeds;
                    target.pruned = source.pruned;
                    target.hasHarvested = source.hasHarvested;
                }

                for (int i = 0; i < 4; i++)
                {
                    PetData source = old.pets[i];
                    WorldPet target = new WorldPet();
                    if (source != null)
                    {
                        target.owned = source.owned;
                        target.inTeam = source.owned && source.inTeam;
                        target.level = Math.Max(1, source.level);
                        target.xp = Math.Max(0, source.xp);
                        target.bond = Math.Max(0, source.bond);
                        target.form = Math.Max(0, source.form);
                        target.personality = source.personality;
                        target.workX = target.workY = -1;
                        if (source.workX >= 0 && source.workX < 8 && source.workY >= 0 && source.workY < 6)
                            MapLegacyPlot(source.workY * 8 + source.workX, out target.workX, out target.workY);
                    }
                    converted.pets[i] = target;
                }
                if (old.bossJoined) converted.pets[3].owned = true;
                for (int i = 0; i < 3; i++)
                {
                    converted.visitReady[i] = old.visitReady != null && i < old.visitReady.Length && old.visitReady[i];
                    converted.visitWait[i] = old.visitWait != null && i < old.visitWait.Length ? Math.Max(0, old.visitWait[i]) : 0;
                }
                for (int i = 0; i < 6; i++)
                {
                    converted.supplies[i] = old.supplies != null && i < old.supplies.Length ? Math.Max(0, old.supplies[i]) : 0;
                    converted.boostedSupplies[i] = old.boostedSupplies != null && i < old.boostedSupplies.Length ? Math.Max(0, old.boostedSupplies[i]) : 0;
                }
                if (old.harvests != null)
                {
                    foreach (HarvestData h in old.harvests)
                    {
                        if (h == null || h.crop < 0 || h.crop >= 8 || h.count <= 0) continue;
                        converted.produce[h.crop] += h.count;
                        if (h.quality > 0) converted.qualityCounts[h.crop] += h.count;
                        if (h.trait > 0 && h.trait <= 4) converted.traitCounts[h.crop * 5 + h.trait] += h.count;
                    }
                }

                State = converted;
                GenerateCave();
                Notice = "已导入旧版农场存档；原存档仍保留。";
                return true;
            }
            catch (Exception error)
            {
                Debug.LogWarning("旧版存档导入失败：" + error.Message);
                return false;
            }
        }
    }
}