using System;
using System.Collections.Generic;

namespace FirstRain
{
    [Serializable]
    public class PlotData
    {
        public bool tilled;
        public int crop = -1;
        public int growth;
        public int water;
        public bool fertilized;
        public bool weeds;
        public bool pruned;
        public bool hasHarvested;
        public int care;
    }

    [Serializable]
    public class HarvestData
    {
        public int crop;
        public int count;
        public int quality;
        public int trait;
    }

    [Serializable]
    public class PetData
    {
        public bool owned;
        public bool inTeam;
        public int level = 1;
        public int xp;
        public int bond;
        public int form;
        public int personality;
        public int workX = -1;
        public int workY = -1;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int day = 1;
        public int weather;
        public int forecast;
        public int coins = 90;
        public int wood = 6;
        public int stone = 4;
        public int compost = 2;
        public int rng = 284743;
        public int[] seeds = new int[8];
        public bool[] unlocked = new bool[8];
        public PlotData[] plots = new PlotData[48];
        public PetData[] pets = new PetData[4];
        public List<HarvestData> harvests = new List<HarvestData>();
        public int[] supplies = new int[6];
        public int[] boostedSupplies = new int[6];
        public bool pond;
        public bool firstHarvest;
        public bool questAccepted;
        public int riverClues;
        public int riverTripsToday;
        public bool bossDefeated;
        public bool riverRestored;
        public bool bossJoined;
        public int storedWater;
        public bool[] visitReady = new bool[3];
        public int[] visitWait = new int[3];
        public int riverRuns;
    }

    public class CropInfo
    {
        public readonly string name;
        public readonly int seedCost;
        public readonly int sellPrice;
        public readonly int yield;
        public readonly int days;
        public readonly int regrow;
        public readonly string note;
        public readonly int[] traits;

        public CropInfo(string name, int seedCost, int sellPrice, int yield, int days, int regrow, string note, params int[] traits)
        {
            this.name = name;
            this.seedCost = seedCost;
            this.sellPrice = sellPrice;
            this.yield = yield;
            this.days = days;
            this.regrow = regrow;
            this.note = note;
            this.traits = traits;
        }
    }

    public static class Catalog
    {
        public static readonly CropInfo[] crops =
        {
            new CropInfo("脆叶菜", 8, 7, 2, 1, 0, "一天成熟 · 快速周转", 1, 3),
            new CropInfo("田豆", 14, 10, 3, 2, 0, "耐旱 · 稳定收入", 3, 4),
            new CropInfo("晨莓", 26, 14, 2, 3, 3, "复收 · 修枝后更快", 2, 3),
            new CropInfo("水芽菜", 18, 18, 2, 3, 0, "喜水 · 可制作蓄水瓶", 1, 2),
            new CropInfo("岩根萝", 20, 20, 2, 3, 0, "根茎 · 防护补给", 4, 3),
            new CropInfo("金盏花", 16, 13, 2, 3, 0, "留在田里能吸引宠物", 2, 1),
            new CropInfo("苔瓜", 30, 33, 2, 4, 0, "喜水 · 栖息地材料", 1, 4),
            new CropInfo("河芦稻", 34, 18, 3, 4, 0, "雨天成长更快", 1, 3)
        };

        public static readonly string[] traitNames = { "普通", "清润", "芳香", "丰实", "坚实" };
        public static readonly string[] petNames = { "露珠兽", "芽团鼠", "炭尾貂", "旱壳龟" };
        public static readonly string[] personalityNames = { "尚未发现", "细心", "勇敢", "沉稳" };
        public static readonly string[] personalityDescriptions =
        {
            "入住后揭晓",
            "照料田地时更容易培育优质收成",
            "生命较低时攻击更有力",
            "受到攻击时减轻少量伤害"
        };
        public static readonly string[] petDescriptions =
        {
            "照料水田，在战斗中制造湿地。",
            "照料菜田，用藤蔓限制敌人。",
            "喜欢晨莓，能点燃战场。",
            "河岸守护者，能改变整片战场。"
        };
        public static readonly string[] supplyNames = { "简易口粮", "田豆饼", "晨莓果酱", "蓄水瓶", "根盾汤", "河芦团" };
        public static readonly int[] supplyCrop = { 0, 1, 2, 3, 4, 7 };
        public static readonly int[] supplyTrait = { 1, 3, 2, 1, 4, 1 };
    }
}
