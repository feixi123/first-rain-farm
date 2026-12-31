using UnityEngine;

namespace FirstRain
{
    /// <summary>An original, hand-pixeled river tortoise generated once at runtime.</summary>
    public static class RiverGuardian
    {
        private static Sprite bossSprite;
        private static Sprite petSprite;
        private static readonly Color32 Ink = Hex("202e37");
        private static readonly Color32 Deep = Hex("3e5b4c");
        private static readonly Color32 Shell = Hex("607b50");
        private static readonly Color32 Moss = Hex("88a65b");
        private static readonly Color32 Light = Hex("b7c780");
        private static readonly Color32 Skin = Hex("a0aa76");
        private static readonly Color32 Belly = Hex("d9c994");
        private static readonly Color32 Aqua = Hex("4d93a9");
        private static readonly Color32 Blue = Hex("78c6d0");
        private static readonly Color32 Glint = Hex("d7f3df");
        private static readonly Color32 Gold = Hex("edcb65");

        public static Sprite SpriteFor(bool boss)
        {
            if (boss)
            {
                if (bossSprite == null) bossSprite = Build(36, 32, false);
                return bossSprite;
            }
            if (petSprite == null) petSprite = Build(18, 16, true);
            return petSprite;
        }

        private static Color32 Hex(string hex)
        {
            return new Color32(
                System.Convert.ToByte(hex.Substring(0, 2), 16),
                System.Convert.ToByte(hex.Substring(2, 2), 16),
                System.Convert.ToByte(hex.Substring(4, 2), 16), 255);
        }

        private static Sprite Build(int width, int height, bool small)
        {
            var pixels = new Color32[width * height];
            // Draw in a logical 36x32 grid; the companion samples every second pixel.
            var logical = new Color32[36 * 32];
            Ellipse(logical, 4, 18, 8, 9, 5, Ink);       // shadowed left foot
            Ellipse(logical, 30, 18, 8, 9, 5, Ink);      // shadowed right foot
            Ellipse(logical, 4, 17, 7, 8, 4, Skin);
            Ellipse(logical, 30, 17, 7, 8, 4, Skin);
            Ellipse(logical, 8, 25, 6, 5, 4, Ink);
            Ellipse(logical, 28, 25, 6, 5, 4, Ink);
            Ellipse(logical, 8, 24, 5, 4, 3, Deep);
            Ellipse(logical, 28, 24, 5, 4, 3, Deep);
            // Wide, domed shell with asymmetric moss and visible cracked plates.
            Ellipse(logical, 18, 15, 16, 12, 11, Ink);
            Ellipse(logical, 18, 14, 15, 11, 10, Deep);
            Ellipse(logical, 18, 13, 14, 10, 9, Shell);
            Ellipse(logical, 18, 10, 10, 6, 5, Moss);
            Ellipse(logical, 9, 13, 4, 4, 3, Moss);
            Ellipse(logical, 27, 12, 4, 4, 3, Moss);
            Ellipse(logical, 18, 8, 6, 3, 2, Light);
            Line(logical, 11, 9, 15, 12, Ink);
            Line(logical, 15, 12, 13, 17, Ink);
            Line(logical, 13, 17, 10, 20, Ink);
            Line(logical, 21, 7, 20, 12, Ink);
            Line(logical, 20, 12, 24, 15, Ink);
            Line(logical, 24, 15, 26, 19, Ink);
            Line(logical, 21, 18, 19, 22, Ink);
            Line(logical, 19, 22, 22, 24, Ink);
            // Two water crystals grow from cracks in the carapace.
            Crystal(logical, 12, 6, 3);
            Crystal(logical, 25, 5, 4);
            Ellipse(logical, 18, 24, 11, 7, 7, Ink);   // head outline
            Ellipse(logical, 18, 23, 10, 6, 6, Skin);
            Ellipse(logical, 18, 26, 7, 3, 3, Belly);
            Ellipse(logical, 13, 22, 2, 2, 2, Ink);
            Ellipse(logical, 23, 22, 2, 2, 2, Ink);
            Put(logical, 13, 23, Gold); Put(logical, 23, 23, Gold);
            Put(logical, 12, 24, Glint); Put(logical, 22, 24, Glint);
            Put(logical, 16, 27, Deep); Put(logical, 20, 27, Deep);
            Line(logical, 16, 29, 20, 29, Deep);
            Put(logical, 10, 16, Light); Put(logical, 28, 18, Light);
            Put(logical, 6, 17, Light); Put(logical, 30, 17, Light);

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int sx = small ? x * 2 : x;
                int sy = small ? y * 2 : y;
                pixels[(height - y - 1) * width + x] = logical[sy * 36 + sx];
            }
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            texture.name = small ? "River Guardian Companion" : "River Guardian Boss";
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(.5f, .5f), 16f, 0, SpriteMeshType.FullRect);
        }

        private static void Put(Color32[] a, int x, int y, Color32 c)
        {
            if (x >= 0 && x < 36 && y >= 0 && y < 32) a[y * 36 + x] = c;
        }
        private static void Ellipse(Color32[] a, int cx, int cy, int rx, int ry, int unused, Color32 c)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (x - cx) / (float)rx;
                float dy = (y - cy) / (float)ry;
                if (dx * dx + dy * dy <= 1f) Put(a, x, y, c);
            }
        }
        private static void Line(Color32[] a, int x0, int y0, int x1, int y1, Color32 c)
        {
            int dx = System.Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -System.Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            while (true)
            {
                Put(a, x0, y0, c);
                if (x0 == x1 && y0 == y1) break;
                int twice = 2 * error;
                if (twice >= dy) { error += dy; x0 += sx; }
                if (twice <= dx) { error += dx; y0 += sy; }
            }
        }
        private static void Crystal(Color32[] a, int x, int y, int size)
        {
            for (int row = 0; row <= size + 2; row++)
            {
                int half = row < 2 ? row : System.Math.Max(0, size + 2 - row);
                for (int xx = x - half; xx <= x + half; xx++) Put(a, xx, y + row, Ink);
                for (int xx = x - half + 1; xx < x + half; xx++) Put(a, xx, y + row, row < 2 ? Glint : Aqua);
                Put(a, x, y + row, row < 3 ? Glint : Blue);
            }
        }
    }
}