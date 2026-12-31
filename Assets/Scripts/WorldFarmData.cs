namespace FirstRain
{
    public partial class WorldPlot
    {
        public bool fertilized;
        public bool weeds;
        public bool pruned;
        public bool hasHarvested;
    }

    public partial class WorldState
    {
        public int compost = 2;
        public int[] supplies = new int[6];
        public int[] boostedSupplies = new int[6];
        public int farmEvent;
    }
}
