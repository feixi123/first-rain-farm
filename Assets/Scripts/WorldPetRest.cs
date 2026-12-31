using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    /// <summary>Small, localized idle overlays for the three companion portraits.</summary>
    public static class WorldPetRest
    {
        private sealed class RestState
        {
            public SpriteRenderer body;
            public SpriteRenderer leftEye;
            public SpriteRenderer rightEye;
            public SpriteRenderer accent;
            public float phase;
        }

        private static readonly Dictionary<SpriteRenderer, RestState> states = new Dictionary<SpriteRenderer, RestState>();
        private static Sprite dewLid, sproutLid, emberLid, drop, leaf, spark;
        private static float nextSweep;

        private static Sprite Paint(int w, int h, string[] rows, Color32[] palette)
        {
            Texture2D texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                char key = rows[h - 1 - y][x];
                pixels[y * w + x] = key == '.' ? new Color32(0, 0, 0, 0) : palette[key - '0'];
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(.5f, .5f), w);
        }

        private static void EnsureSprites()
        {
            if (dewLid != null) return;
            // These are tiny overlays, matching the actual image's eye/fur positions.
            dewLid = Paint(7, 7, new[] { ".11111.", "1111111", "1111111", "1011101", "1100011", "1111111", ".11111." },
                new[] { new Color32(32, 42, 50, 255), new Color32(105, 169, 210, 255) });
            sproutLid = Paint(7, 7, new[] { ".11111.", "1111111", "1111111", "1011101", "1100011", "1111111", ".11111." },
                new[] { new Color32(65, 39, 33, 255), new Color32(179, 101, 61, 255) });
            emberLid = Paint(7, 7, new[] { ".11111.", "1111111", "1111111", "1011101", "1100011", "1111111", ".11111." },
                new[] { new Color32(54, 34, 34, 255), new Color32(223, 113, 58, 255) });
            drop = Paint(6, 8, new[] { "..0...", "..10..", ".1110.", ".11110", "011110", "011110", ".0000.", "......" },
                new[] { new Color32(44, 106, 141, 255), new Color32(151, 226, 241, 255) });
            leaf = Paint(8, 6, new[] { "......0.", "....0110", "..011110", ".011110.", "011100..", ".000...." },
                new[] { new Color32(53, 100, 54, 255), new Color32(171, 209, 91, 255) });
            spark = Paint(7, 8, new[] { "..1....", ".010...", ".0110..", "011110.", "0111110", ".01110.", "..000..", "......." },
                new[] { new Color32(207, 75, 35, 255), new Color32(255, 226, 105, 255) });
        }

        private static SpriteRenderer Child(SpriteRenderer body, string name, Sprite sprite)
        {
            GameObject node = new GameObject(name);
            node.transform.SetParent(body.transform, false);
            SpriteRenderer sr = node.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = body.sortingLayerID;
            sr.sortingOrder = body.sortingOrder + 1;
            return sr;
        }

        private static RestState StateFor(SpriteRenderer body, int id)
        {
            var key=body;
            if (states.TryGetValue(key, out RestState state) && state.body == body) return state;
            EnsureSprites();
            Sprite lid = id == 0 ? dewLid : id == 1 ? sproutLid : emberLid;
            state = new RestState
            {
                body = body,
                leftEye = Child(body, "Blink left", lid),
                rightEye = Child(body, "Blink right", lid),
                accent = Child(body, "Idle accent", id == 0 ? drop : id == 1 ? leaf : spark),
                phase = id*.87f+.18f
            };
            states[key] = state;
            return state;
        }

        /// <summary>Call each frame. Leaves walking and attack sprites untouched when idle is false.</summary>
        public static void Animate(SpriteRenderer body, int id, bool idle)
        {
            if (body == null || id < 0 || id > 2) return;
            if (Time.unscaledTime >= nextSweep)
            {
                nextSweep = Time.unscaledTime + 8f;
                var expired = new List<SpriteRenderer>();
                foreach (var pair in states) if (pair.Value.body == null) expired.Add(pair.Key);
                foreach (var key in expired) states.Remove(key);
            }
            RestState state = StateFor(body, id);
            if (!idle)
            {
                state.leftEye.enabled = state.rightEye.enabled = state.accent.enabled = false;
                return;
            }
            Sprite standing = WorldCreatures.Pet(id);
            if (body.sprite != standing) body.sprite = standing;
            // SpriteRenderer.flipX does not flip child transforms, so mirror the local anchors.
            float mirror = body.flipX ? -1f : 1f;
            bool blink = Mathf.Repeat(Time.time + state.phase, 4.1f) < .13f;
            state.leftEye.transform.localScale=state.rightEye.transform.localScale=Vector3.one*.152f;
            state.accent.transform.localScale=Vector3.one*(id==2?.113f:.09f);
            state.leftEye.enabled = blink;
            state.rightEye.enabled = blink && id != 2;
            state.accent.enabled = true;
            state.leftEye.transform.localPosition = new Vector3((id == 0 ? .211f : id == 1 ? .186f : .448f) * mirror,
                id == 0 ? .146f : id == 1 ? -.026f : .223f, -.02f);
            state.rightEye.transform.localPosition = new Vector3((id == 0 ? .47f : .42f) * mirror,
                id == 0 ? .18f : .003f, -.02f);
            float wave = Time.time * (id == 2 ? 5f : 2f) + state.phase;
            Vector3 accent = id == 0 ? new Vector3( .29f * mirror, .65f + .06f * Mathf.Sin(wave), -.02f) :
                             id == 1 ? new Vector3(.15f * mirror, .63f + .05f * Mathf.Sin(wave), -.02f) :
                                       new Vector3(-.54f * mirror, .41f + .10f * Mathf.Sin(wave), -.02f);
            state.accent.transform.localPosition = accent;
            state.accent.color = new Color(1f, 1f, 1f, .55f + .4f * Mathf.Sin(wave) * Mathf.Sin(wave));
        }
    }
}