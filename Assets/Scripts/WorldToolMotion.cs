using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private class ToolSpark
        {
            public GameObject node;
            public Vector3 start;
            public Vector3 destination;
            public float age;
            public float life;
            public float arc;
            public float spin;
        }

        private readonly List<ToolSpark> toolSparks = new List<ToolSpark>();
        private Sprite toolPixel;
        private Sprite hoeSprite;
        private Sprite pickSprite;
        private Transform heldTool;
        private SpriteRenderer heldRenderer;
        private float heldAge;
        private float heldLife;
        private float heldStartAngle;
        private float heldSweep;
        private Vector3 heldOffset;

        private Sprite ToolPixel()
        {
            if (toolPixel != null) return toolPixel;
            Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) texture.SetPixel(x, y, Color.white);
            texture.Apply();
            toolPixel = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f), 16);
            return toolPixel;
        }

        private Sprite LoadToolArt(string name)
        {
            Sprite loaded = Resources.Load<Sprite>("WorldArt/" + name);
            if (loaded != null) return loaded;
            Texture2D texture = Resources.Load<Texture2D>("WorldArt/" + name);
            if (texture == null) return ToolPixel();
            texture.filterMode = FilterMode.Point;
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 16);
        }

        private void Particle(Vector3 from, Vector3 to, Color color, float life, float arc, float size, float spin = 0)
        {
            GameObject obj = new GameObject("Tool particle");
            obj.transform.position = from;
            obj.transform.localScale = Vector3.one * size;
            SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = ToolPixel();
            renderer.color = color;
            renderer.sortingOrder = 35;
            toolSparks.Add(new ToolSpark { node = obj, start = from, destination = to, life = life, arc = arc, spin = spin });
        }

        private void Swing(Sprite sprite, Color color, float duration, float startAngle, float sweep, float size)
        {
            if (heldTool != null) Destroy(heldTool.gameObject);
            GameObject obj = new GameObject("Tool swing");
            heldTool = obj.transform;
            heldRenderer = obj.AddComponent<SpriteRenderer>();
            heldRenderer.sprite = sprite;
            heldRenderer.color = color;
            heldRenderer.sortingOrder = 42;
            heldTool.localScale = Vector3.one * size;
            heldLife = duration;
            heldAge = 0;
            heldStartAngle = startAngle;
            heldSweep = sweep;
            heldOffset = new Vector3(Facing.x * .48f, Facing.y * .48f, 0);
        }

        public void PlayTool(int tool)
        {
            if (PlayerTransform == null) return;
            Vector3 origin = PlayerTransform.position;
            origin.z = -.25f;
            Vector2Int cell = TargetTile();
            Vector3 target = new Vector3(cell.x, cell.y, -.25f);
            Vector2 side = new Vector2(-Facing.y, Facing.x);
            switch (tool)
            {
                case 0: // Hoe: descending head, three short square clods.
                    if (hoeSprite == null) hoeSprite = LoadToolArt("tool_hoe");
                    Swing(hoeSprite, Color.white, .22f, 60f, -140f, 1.15f);
                    for (int i = 0; i < 5; i++)
                    {
                        float lateral = (i - 2) * .15f;
                        Particle(target, target + new Vector3(side.x * lateral, side.y * lateral + .15f, 0),
                            i % 2 == 0 ? new Color(.73f, .50f, .30f) : new Color(.86f, .69f, .43f), .22f + i * .015f, .19f, .27f);
                    }
                    break;
                case 1: // Seeds tumble into soil.
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 from = origin + new Vector3(side.x * (i - 1.5f) * .08f, side.y * (i - 1.5f) * .08f + .32f, 0);
                        Vector3 to = target + new Vector3(side.x * (i - 1.5f) * .12f, side.y * (i - 1.5f) * .12f, 0);
                        Particle(from, to, i % 2 == 0 ? new Color(.98f, .82f, .43f) : new Color(.72f, .80f, .44f), .22f + i * .035f, .22f, .25f, 220f);
                    }
                    break;
                case 2: // Water droplets follow staggered parabolas.
                    Swing(Art("tool_watering_can","#2f90af"),Color.white,.36f,10f,-35f,1f);
                    for (int i = 0; i < 9; i++)
                    {
                        float spread = (i - 4) * .085f;
                        Vector3 to = target + new Vector3(side.x * spread, side.y * spread, 0);
                        Particle(origin + Vector3.up * .35f, to,
                            i % 3 == 0 ? new Color(.77f, .95f, 1f) : new Color(.34f, .75f, .91f),
                            .20f + i * .018f, .35f + i * .02f, i % 2 == 0 ? .20f : .30f);
                    }
                    break;
                case 3: // Pick strike and angular sparks.
                    if (pickSprite == null) pickSprite = LoadToolArt("tool_pickaxe");
                    Swing(pickSprite, Color.white, .25f, 68f, -160f, 1.15f);
                    for (int i = 0; i < 7; i++)
                    {
                        float angle = i * 6.28318f / 7f;
                        Vector3 to = target + new Vector3(Mathf.Cos(angle) * .38f, Mathf.Sin(angle) * .38f, 0);
                        Particle(target, to, i % 2 == 0 ? new Color(1f, .88f, .42f) : new Color(.89f, .63f, .30f), .17f + i * .015f, .12f, .21f);
                    }
                    break;
                case 4: // Interaction ping.
                    Particle(target, target + Vector3.up * .45f, new Color(.99f, .88f, .52f), .36f, .08f, .55f, 120f);
                    break;
                case 5: // Crops hop toward the farmer.
                    Swing(Art("tool_sickle","#EEEAC8"),Color.white,.23f,65f,-145f,1f);
                    int crop=State.plots[cell.y*FarmW+cell.x].crop;
                    if(crop>=0){
                        Particle(target,origin+Vector3.up*.3f,Color.white,.51f,.95f,.86f,12);
                        toolSparks[toolSparks.Count-1].node.GetComponent<SpriteRenderer>().sprite=WorldHarvestArt.Mature(crop);
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        float spread = (i - 1.5f) * .13f;
                        Particle(target + new Vector3(side.x * spread, side.y * spread, 0), origin + Vector3.up * .30f,
                            i % 2 == 0 ? new Color(.67f, .86f, .42f) : new Color(.98f, .76f, .39f),
                            .28f + i * .025f, .40f, .34f, 90f);
                    }
                    break;
                case 6: // Slash arc in the current facing direction.
                    Swing(Art("tool_sickle","#eeeac8"), Color.white, .18f, Facing.x < 0 ? -20f : 160f, Facing.x < 0 ? 190f : -190f, 1.5f);
                    for (int i = 0; i < 5; i++)
                    {
                        float t = i / 4f;
                        Vector3 to = origin + new Vector3(Facing.x * (1.0f + t * .2f) + side.x * (t - .5f) * .7f,
                            Facing.y * (1.0f + t * .2f) + side.y * (t - .5f) * .7f, 0);
                        Particle(origin + new Vector3(Facing.x * .6f, Facing.y * .6f, 0), to, new Color(1f, .97f, .76f, .9f), .12f + t * .04f, 0, .22f);
                    }
                    break;
                case 7: // Compost scatters.
                case 8: // Weeds pull free.
                case 9: // Pruning sends leaves upward.
                    Color accent = tool == 7 ? new Color(.64f, .43f, .28f) : new Color(.65f, .88f, .42f);
                    for (int i = 0; i < 6; i++)
                    {
                        float theta = i * 6.28318f / 6f;
                        Particle(target, target + new Vector3(Mathf.Cos(theta) * .25f, Mathf.Sin(theta) * .25f + .25f, 0), accent, .25f + i * .02f, .28f, .26f, i * 40f);
                    }
                    break;
            }
        }

        public void TickTools()
        {
            for (int i = toolSparks.Count - 1; i >= 0; i--)
            {
                ToolSpark spark = toolSparks[i];
                if (spark.node == null) { toolSparks.RemoveAt(i); continue; }
                spark.age += Time.deltaTime;
                float t = Mathf.Clamp01(spark.age / spark.life);
                Vector3 position = Vector3.Lerp(spark.start, spark.destination, t);
                position.y += spark.arc * 4f * t * (1f - t);
                spark.node.transform.position = position;
                spark.node.transform.rotation = Quaternion.Euler(0, 0, spark.spin * t);
                SpriteRenderer renderer = spark.node.GetComponent<SpriteRenderer>();
                if (renderer != null) { Color tint = renderer.color; tint.a = 1f - t; renderer.color = tint; }
                if (t < 1f) continue;
                Destroy(spark.node);
                toolSparks.RemoveAt(i);
            }
            if (heldTool == null || PlayerTransform == null) return;
            heldAge += Time.deltaTime;
            float progress = Mathf.Clamp01(heldAge / heldLife);
            heldTool.position = PlayerTransform.position + heldOffset + new Vector3(0, .12f, -.3f);
            heldTool.rotation = Quaternion.Euler(0, 0, heldStartAngle + heldSweep * Mathf.SmoothStep(0, 1, progress));
            if (heldRenderer != null) { Color color = heldRenderer.color; color.a = 1f - Mathf.Clamp01((progress - .70f) / .30f); heldRenderer.color = color; }
            if (progress >= 1f) { Destroy(heldTool.gameObject); heldTool = null; }
        }
    }
}