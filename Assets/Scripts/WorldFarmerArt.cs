using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    public static class WorldFarmerArt
    {
        private const float PixelsPerUnit = 260f / 1.83f;
        private static readonly Sprite[,] frames = new Sprite[3, 4];
        private sealed class PoseState
        {
            public SpriteRenderer visual,eyes;
            public float motion;
            public float stride;
            public float resting;
            public int row;
            public int frame;
        }
        private static readonly Dictionary<SpriteRenderer, PoseState> actors = new Dictionary<SpriteRenderer, PoseState>();
        private static bool loaded;

        // Rows in the sheet: front, back, right. Left mirrors right.
        private static void Load()
        {
            if (loaded) return;
            loaded = true;
            Texture2D sheet = Resources.Load<Texture2D>("WorldArt/Battle/farmer");
            if (sheet == null)
            {
                Debug.LogWarning("Farmer walking sheet is missing: WorldArt/Battle/farmer.png");
                return;
            }
            sheet.filterMode = FilterMode.Point;

            // The generated grid has transparent gutters and slightly different
            // horizontal centering in each cell. Crop around each silhouette so
            // all directions retain one height and a stable foot baseline.
            int[,] centers =
            {
                { 240, 199, 160, 120 },
                { 242, 200, 161, 122 },
                { 242, 201, 163, 124 }
            };
            int[] top = { 55, 25, 0 };
            const int cropWidth = 200;
            const int cropHeight = 280;
            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    int left = Mathf.Clamp(column * 362 + centers[row, column] - cropWidth / 2, 0, sheet.width - cropWidth);
                    int bottom = sheet.height - (row * 362 + top[row] + cropHeight);
                    Rect rect = new Rect(left, bottom, cropWidth, cropHeight);
                    frames[row, column] = Sprite.Create(sheet, rect, new Vector2(.5f, .35f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }
        }

        public static void Pose(SpriteRenderer sr, Vector2 facing, bool walking)
        {
            if (sr == null) return;
            Load();
            var key = sr;
            if (!actors.TryGetValue(key, out PoseState state) || state.visual == null)
            {
                GameObject child = new GameObject("Farmer visual");
                child.transform.SetParent(sr.transform, false);
                SpriteRenderer visual = child.AddComponent<SpriteRenderer>();
                visual.sortingLayerID = sr.sortingLayerID;
                visual.sortingOrder = sr.sortingOrder;
                visual.color = sr.color;
                sr.enabled = false;
                state = new PoseState { visual = visual, row = 0, frame = 0 };
                actors[key] = state;
                var eyes=new GameObject("Closed eyes").AddComponent<SpriteRenderer>();
                eyes.transform.SetParent(visual.transform,false);
                eyes.transform.localPosition=new Vector3(.015f,.522f,0);
                eyes.sortingOrder=visual.sortingOrder+1;
                Texture2D lids=new Texture2D(16,6,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                for(int i=0;i<16;i++)for(int j=0;j<6;j++){
                    int x=i%10;
                    lids.SetPixel(i,j,x>=6 ? new Color32(0,0,0,0) : (j==2 && x>=1 && x<=4)?
                        new Color32(53,25,17,255):new Color32(255,201,165,255));
                }
                lids.Apply(false,true);
                eyes.sprite=Sprite.Create(lids,new Rect(0,0,16,6),new Vector2(.5f,.5f),40);
                state.eyes=eyes;
            }
            int row;
            if (Mathf.Abs(facing.x) > Mathf.Abs(facing.y)) row = 2;
            else row = facing.y > 0 ? 1 : 0;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            state.motion = Mathf.MoveTowards(state.motion, walking ? 1f : 0f, dt * (walking ? 9f : 7f));
            if (walking) state.resting = 0;
            else state.resting += dt;
            if (state.motion > .12f)
                state.stride = Mathf.Repeat(state.stride + dt * Mathf.Lerp(3.8f, 7.2f, state.motion) / 4f, 1f);
            else
                state.stride = Mathf.MoveTowards(state.stride, Mathf.Round(state.stride), dt * 2.6f);
            int frame = state.motion > .12f ? Mathf.FloorToInt(state.stride * 4f) % 4 : 0;
            // The visual sits on a child. Breathing changes its scale by less
            // than a pixel while the root transform and collision stay fixed.
            float breath = (1f - state.motion) * .007f * Mathf.Sin(state.resting * 2.8f);
            state.visual.transform.localScale = new Vector3(1f, 1f + breath, 1f);
            state.visual.transform.localPosition = new Vector3(0, .62f * breath, 0);
            Sprite pose = frames[row, frame];
            if (pose != null && state.visual.sprite != pose) state.visual.sprite = pose;
            state.visual.flipX = row == 2 && facing.x < 0;
            state.eyes.enabled=row==0 && !walking && Mathf.Repeat(state.resting+1.05f,3.4f)<.135f;
            state.row = row;
            state.frame = frame;
        }
    }
}