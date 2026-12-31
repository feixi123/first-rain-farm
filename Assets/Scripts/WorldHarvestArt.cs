using UnityEngine;

namespace FirstRain
{
    /// <summary>Eight mature crops in a four-column, two-row transparent atlas.</summary>
    public static class WorldHarvestArt
    {
        private const string ResourcePath = "WorldArt/Battle/harvest";
        private static Texture2D atlas;
        private static readonly Sprite[] cached = new Sprite[8];

        public static Sprite Mature(int id)
        {
            if (id < 0 || id >= cached.Length) return null;
            if (cached[id] != null) return cached[id];
            if (atlas == null)
            {
                atlas = Resources.Load<Texture2D>(ResourcePath);
                if (atlas == null)
                {
                    Sprite imported = Resources.Load<Sprite>(ResourcePath);
                    if (imported != null) atlas = imported.texture;
                }
                if (atlas == null) return null;
                atlas.filterMode = FilterMode.Point;
            }

            int column = id % 4;
            int rowFromTop = id / 4;
            int x0 = Mathf.FloorToInt(atlas.width * column / 4f);
            int x1 = Mathf.FloorToInt(atlas.width * (column + 1) / 4f);
            int y0 = Mathf.FloorToInt(atlas.height * (1 - rowFromTop) / 2f);
            int y1 = Mathf.FloorToInt(atlas.height * (2 - rowFromTop) / 2f);
            Rect cell = new Rect(x0, y0, x1 - x0, y1 - y0);
            float pixelsPerUnit = Mathf.Max(cell.width, cell.height) / 0.97f;
            cached[id] = Sprite.Create(atlas, cell, new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
            cached[id].name = "Harvest_" + id;
            return cached[id];
        }
    }
}
