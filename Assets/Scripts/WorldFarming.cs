using System;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        public void NormalizeFarmState()
        {
            if (State == null) return;
            if (State.supplies == null || State.supplies.Length != 6) State.supplies = new int[6];
            if (State.boostedSupplies == null || State.boostedSupplies.Length != 6) State.boostedSupplies = new int[6];
            if (State.plots == null) return;
            foreach (WorldPlot plot in State.plots) if (plot != null && plot.crop < -1) plot.crop = -1;
        }

        public bool TryFertilize()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || p.crop < 0 || p.fertilized || State.compost <= 0)
            { Say("面向生长中的作物施肥；每轮种植限一次。", false); return false; }
            State.compost--;
            p.fertilized = true;
            p.care++;
            Say("施了堆肥，优质作物与特殊属性更容易出现。", true);
            RefreshPlot(index);
            return true;
        }

        public bool TryWeed()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || !p.weeds)
            { Say("面向长有杂草的田地。", false); return false; }
            p.weeds = false;
            p.care++;
            Say("清除杂草，作物照料改善。", true);
            RefreshPlot(index);
            return true;
        }

        public bool TryPrune()
        {
            if (!FarmTarget(out WorldPlot p, out int index) || p.crop != 2 || !p.hasHarvested || p.pruned || p.growth >= WorldCatalog.GrowDays[2])
            { Say("收过一次的晨莓，在下一轮成熟前可修枝。", false); return false; }
            p.pruned = true;
            p.growth = Math.Min(WorldCatalog.GrowDays[2], p.growth + 1);
            Say("晨莓完成修枝，下次收获提前一天。", true);
            RefreshPlot(index);
            return true;
        }

        public void MakeCompost()
        {
            if (State.produce[0] < 1 || State.wood < 1) { Say("制作堆肥需要 1 脆叶菜与 1 木材。", false); return; }
            State.Consume(0, 1);
            State.wood--;
            State.compost++;
            Say("制成一份堆肥。", true);
        }

        public void CraftSupply(int id)
        {
            int[] crop = { 0, 1, 2, 3, 4, 7 };
            string[] names = { "简易口粮", "田豆饼", "晨莓果酱", "蓄水瓶", "根盾汤", "河芦团" };
            if (id < 0 || id >= crop.Length) return;
            int usedCrop = crop[id];
            if (State.produce[usedCrop] < 2) { Say("制作" + names[id] + "需要 2 个" + WorldCatalog.CropNames[usedCrop] + "。", false); return; }
            int specialTrait = id == 2 ? 2 : id == 1 ? 3 : id == 4 ? 4 : 1;
            int specialIndex = usedCrop * 5 + specialTrait;
            bool boosted = State.traitCounts[specialIndex] > 0 || State.qualityCounts[usedCrop] > 0;
            if (boosted)
            {
                State.produce[usedCrop]--;
                if (State.traitCounts[specialIndex] > 0) State.traitCounts[specialIndex]--;
                else State.qualityCounts[usedCrop]--;
                State.Consume(usedCrop, 1);
            }
            else State.Consume(usedCrop, 2);
            if (boosted) State.boostedSupplies[id]++; else State.supplies[id]++;
            Say("制成" + (boosted ? "精选" : "") + names[id] + "。", true);
        }

        public bool UseHealingSupply(int id)
        {
            if (id != 0 && id != 1 && id != 5) return false;
            bool boosted = State.boostedSupplies[id] > 0;
            if (!boosted && State.supplies[id] <= 0) { Say("没有这种补给。", false); return false; }
            if (State.playerHp >= State.playerMaxHp) { Say("体力已满。", false); return false; }
            if (boosted) State.boostedSupplies[id]--; else State.supplies[id]--;
            State.playerHp = Math.Min(State.playerMaxHp, State.playerHp + (id == 0 ? 12 : id == 1 ? 22 : 30) + (boosted ? 8 : 0));
            Say("使用补给，恢复了体力。", true);
            return true;
        }
    }
}
