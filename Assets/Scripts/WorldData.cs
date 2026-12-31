using System;

namespace FirstRain
{
    [Serializable] public partial class WorldPlot
    {
        public bool tilled;
        public int crop = -1;
        public int growth;
        public int water;
        public int care;
    }

    [Serializable] public partial class WorldPet
    {
        public bool owned;
        public bool inTeam;
        public int level = 1;
        public int bond;
        public int personality;
        public int form;
        public int workX = -1;
        public int workY = -1;
    }

    [Serializable] public partial class WorldState
    {
        public int version = 1;
        public int day = 1;
        public int weather;
        public int forecast;
        public float timeOfDay = 0.22f;
        public int area;
        public int caveFloor = 1;
        public float playerX = 12f;
        public float playerY = 9f;
        public int coins = 90;
        public int wood = 6;
        public int stone = 4;
        public int playerHp = 100;
        public int playerMaxHp = 100;
        public int rng = 284743;
        public int[] seeds = new int[8];
        public int[] produce = new int[8];
        public int[] qualityCounts = new int[8];
        public int[] traitCounts = new int[8 * 5];
        public bool[] unlocked = new bool[8];
        public WorldPlot[] plots = new WorldPlot[24 * 18];
        public int[] caveTiles = new int[32 * 22];
        public WorldPet[] pets = new WorldPet[4];
        public bool pond;
        public bool questAccepted;
        public int riverClues;
        public bool bossPacified;
        public bool bossRecruited;
        public bool riverRestored;
        public int[] visitWait = new int[3];
        public bool[] visitReady = new bool[3];
        public int tripsToday;

        public bool Consume(int id, int count)
        {
            if (id < 0 || id >= 8 || count <= 0 || produce == null || produce.Length <= id || produce[id] < count) return false;
            produce[id] -= count;
            if (qualityCounts != null && qualityCounts.Length > id) qualityCounts[id] = Math.Min(qualityCounts[id], produce[id]);
            if (traitCounts != null && traitCounts.Length >= (id + 1) * 5)
            {
                int total = 0;
                for (int trait = 1; trait <= 4; trait++) total += traitCounts[id * 5 + trait];
                int remove = Math.Max(0, total - produce[id]);
                for (int trait = 1; trait <= 4 && remove > 0; trait++)
                {
                    int index = id * 5 + trait;
                    int taken = Math.Min(remove, traitCounts[index]);
                    traitCounts[index] -= taken;
                    remove -= taken;
                }
            }
            return true;
        }

        public bool SetPetForm(int id, int form)
        {
            if (pets == null || id < 0 || id >= pets.Length || !pets[id].owned || pets[id].level < 3 || pets[id].bond < 3) return false;
            if (id == 0 && (form == 1 || form == 2)) { pets[id].form = form; return true; }
            if (id == 1 && (form == 1 || form == 2)) { pets[id].form = form; return true; }
            if (id == 2 && (form == 1 || form == 2)) { pets[id].form = form; return true; }
            return false;
        }
    }

    public static class WorldCatalog
    {
        public static readonly string[] CropNames = { "脆叶菜", "田豆", "晨莓", "水芽菜", "岩根萝", "金盏花", "苔瓜", "河芦稻" };
        public static readonly int[] SeedCost = { 8, 14, 26, 18, 20, 16, 30, 34 };
        public static readonly int[] SellPrice = { 7, 10, 14, 18, 20, 13, 33, 18 };
        public static readonly int[] GrowDays = { 1, 2, 3, 3, 3, 3, 4, 4 };
        public static readonly int[] Yield = { 2, 3, 2, 2, 2, 2, 2, 3 };
        public static readonly string[] PetNames = { "露珠兽", "芽团鼠", "炭尾貂", "旱壳龟" };
        public static readonly string[] TraitNames = { "普通", "清润", "芳香", "丰实", "坚实" };
        public static readonly int[,] CropTraits = { { 1, 3 }, { 3, 4 }, { 2, 3 }, { 1, 2 }, { 4, 3 }, { 2, 1 }, { 1, 4 }, { 1, 3 } };
    }
}