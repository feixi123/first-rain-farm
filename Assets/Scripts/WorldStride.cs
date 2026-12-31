using UnityEngine;

namespace FirstRain
{
    /// <summary>Four right-facing running frames for the three ordinary companions.</summary>
    public static class WorldStride
    {
        private const string AtlasPath = "WorldArt/Battle/stride";
        private static readonly float[] WidthInWorld = { 1.73f, 1.72f, 1.84f };
        private static readonly Sprite[,] Cache = new Sprite[3, 4];
        private static Texture2D atlas;

        public static Sprite Frame(int id, int phase)
        {
            if (id < 0 || id >= 3) return null;
            phase = ((phase % 4) + 4) % 4;
            if (Cache[id, phase] != null) return Cache[id, phase];
            if (atlas == null)
            {
                atlas = Resources.Load<Texture2D>(AtlasPath);
                if (atlas == null)
                {
                    Sprite imported = Resources.Load<Sprite>(AtlasPath);
                    if (imported != null) atlas = imported.texture;
                }
                if (atlas == null) return null;
                atlas.filterMode = FilterMode.Point;
            }

            // Sprite texture coordinates start at the bottom; art rows are ordered from the top.
            int x0 = Mathf.FloorToInt(atlas.width * phase / 4f);
            int x1 = Mathf.FloorToInt(atlas.width * (phase + 1) / 4f);
            int y0 = Mathf.FloorToInt(atlas.height * (2 - id) / 3f);
            int y1 = Mathf.FloorToInt(atlas.height * (3 - id) / 3f);
            Rect cell = new Rect(x0, y0, x1 - x0, y1 - y0);
            float pixelsPerUnit = cell.width / WidthInWorld[id];
            Cache[id, phase] = Sprite.Create(atlas, cell, new Vector2(.514f-.012f*phase,id==1?.50f:.48f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
            Cache[id, phase].name = "Stride_" + id + "_" + phase;
            return Cache[id, phase];
        }
    }
}