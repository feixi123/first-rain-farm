using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private Sprite[] foliageSprites;

        private Sprite FoliageSprite(int id)
        {
            if (foliageSprites == null)
            {
                foliageSprites = new Sprite[9];
                Texture2D atlas = Resources.Load<Texture2D>("WorldArt/Battle/foliage");
                if (atlas == null) return null;
                atlas.filterMode = FilterMode.Point;
                int cellW = atlas.width / 3;
                int cellH = atlas.height / 3;
                for (int index = 0; index < 9; index++)
                {
                    int column = index % 3;
                    int rowFromTop = index / 3;
                    Rect region = new Rect(column * cellW, (2 - rowFromTop) * cellH, cellW, cellH);
                    foliageSprites[index] = Sprite.Create(atlas, region,
                        new Vector2(.5f, .5f), cellW, 0, SpriteMeshType.FullRect);
                    foliageSprites[index].name = "Foliage " + index;
                }
            }
            return id >= 0 && id < foliageSprites.Length ? foliageSprites[id] : null;
        }

        // Atlas order: apple tree, broadleaf tree, green bush, flower bush,
        // mossy rocks, stump, scarecrow, horizontal fence, red mailbox.
        // x/y are the visual centre of the atlas cell; width is its world-space width.
        SpriteRenderer Foliage(int id, float x, float y, float width, int order)
        {
            Sprite sprite = FoliageSprite(id);
            if (sprite == null || mapRoot == null || width <= 0f) return null;
            GameObject node = new GameObject("Foliage " + id);
            node.transform.SetParent(mapRoot.transform, false);
            node.transform.position = new Vector3(x, y, 0f);
            float nativeWidth = sprite.rect.width / sprite.pixelsPerUnit;
            float scale = width / nativeWidth;
            node.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer renderer = node.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }
    }
}
