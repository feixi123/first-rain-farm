using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private sealed class AmbientMote
        {
            public Transform transform;
            public SpriteRenderer renderer;
            public Vector3 origin;
            public Color color;
            public float phase;
            public float speed;
            public float reach;
            public int kind; // 0 water, 1 leaf, 2 butterfly, 3 firefly, 4 torch, 5 crystal
        }

        private readonly List<AmbientMote> ambientMotes = new List<AmbientMote>(104);
        private GameObject ambienceRoot;
        private readonly Sprite[] nature=new Sprite[4];
        private Sprite Nature(int id)
        {
            if(nature[id]!=null)return nature[id];
            string[] rows=id==0?new[]{"....gg.","..gGGg.",".gGGg..",".Ggg...","g......"}:
                id==1?new[]{"y....y.","yyo.oyy","oyybyyo",".oybyo.",".y.b.y."}:
                id==2?new[]{".......","..y.y..","..yby..","..obo..","...b..."}:
                new[]{"...y...","..oy...","..oyo..",".oywyo.",".oyyyo.","..ooo.."};
            var t=new Texture2D(7,rows.Length,TextureFormat.RGBA32,false);
            t.filterMode=FilterMode.Point;
            for(int y=0;y<rows.Length;y++)for(int x=0;x<7;x++){
                char code=rows[y][x];
                t.SetPixel(x,rows.Length-y-1,code=='g'?new Color(.25f,.5f,.21f):
                    code=='G'?new Color(.74f,.88f,.24f):code=='b'?new Color(.28f,.16f,.17f):
                    code=='o'?new Color(1,.45f,.12f):code=='y'?new Color(1,.9f,.32f):code=='w'?Color.white:Color.clear);
            }
            t.Apply(false,true);
            return nature[id]=Sprite.Create(t,new Rect(0,0,7,rows.Length),new Vector2(.5f,.5f),16);
        }
        private Sprite ambientPixel;
        private Sprite ambientCross;

        private Sprite AmbientSprite(bool cross)
        {
            if (cross && ambientCross != null) return ambientCross;
            if (!cross && ambientPixel != null) return ambientPixel;
            int size = cross ? 5 : 2;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
                pixels[y * size + x] = !cross || x == 2 || y == 2 ?
                    new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 16f);
            if (cross) ambientCross = sprite; else ambientPixel = sprite;
            return sprite;
        }

        private void AddAmbient(int kind, float x, float y, float phase, float speed, float size, Color tint)
        {
            if (ambienceRoot == null || ambientMotes.Count >= (kind==6?104:36)) return;
            GameObject node = new GameObject("Ambience " + kind);
            node.transform.SetParent(ambienceRoot.transform, false);
            node.transform.position = new Vector3(x, y, 0);
            node.transform.localScale = Vector3.one * size;
            SpriteRenderer renderer = node.AddComponent<SpriteRenderer>();
            renderer.sprite = AmbientSprite(kind == 3 || kind == 5);
            if(kind==1 || kind==2 || kind==4){
                renderer.sprite=Nature(kind==1?0:kind==2?1:3);
                node.transform.localScale=Vector3.one*(kind==1?.58f:.84f);
                tint=Color.white;
            }
            renderer.color = tint;
            renderer.sortingOrder = kind==6?44:kind == 0 ? 1 : 18;
            ambientMotes.Add(new AmbientMote
            {
                transform = node.transform, renderer = renderer, origin = node.transform.position,
                color = tint, kind = kind, phase = phase, speed = speed, reach = size
            });
        }

        // Call after BuildMap. Replaces the entire previous-area ambience in one operation.
        void ResetAmbience()
        {
            ambientMotes.Clear();
            if (ambienceRoot != null) Destroy(ambienceRoot);
            if (State == null || mapRoot == null) return;
            ambienceRoot = new GameObject("Ambient details");
            ambienceRoot.transform.SetParent(mapRoot.transform, false);
            int area = State.area;
            int width = area == 0 ? FarmW : WildW;
            int height = area == 0 ? FarmH : WildH;
            int floor = Mathf.Clamp(State.caveFloor, 1, 3);
            if(area==1){
                for(int j=2;j<height-1;j+=2)if((j<10 || j>12) && Water(15+j%3,j))
                    AddAmbient(0,15+j%3,j,j*.7f,1.6f,1f,new Color(.67f,.98f,1,.96f));
            }
            if(area==0){
                AddAmbient(0,3,7,.1f,1.7f,.92f,new Color(.7f,.98f,1,.95f));
                AddAmbient(0,4,6,.8f,1.3f,.92f,new Color(.7f,.98f,1,.95f));
                AddAmbient(2,8,10,.4f,1.8f,1f,new Color(1,.82f,.31f));
            }
            // A fixed lattice keeps effects sparse and stable between map rebuilds.
            for (int y = 2; y < height - 2; y += 3)
            for (int x = 2; x < width - 2; x += 4)
            {
                int hash = Pattern(x + floor * 3, y + area * 7);
                if (area == 2)
                {
                    bool open = State.caveTiles[y * WildW + x] == 1;
                    int kind = State.caveTiles[y * WildW + x];
                    if (kind == 2 && hash % 3 == 0)
                        AddAmbient(5, x + .25f, y + .3f, hash * .13f, .9f, .55f,
                            floor == 3 ? new Color(.79f, .62f, 1f, .9f) : new Color(.58f, .87f, 1f, .88f));
                    else if (open && hash % 6 == 0)
                        AddAmbient(3, x + .3f, y + .3f, hash * .1f, .7f, .52f,
                            floor == 1 ? new Color(.96f, .83f, .49f, .85f) : new Color(.65f, .83f, 1f, .75f));
                }
                else if (Water(x, y))
                {
                    if (hash % 2 == 0)
                        AddAmbient(0, x + .2f, y + .25f, hash * .13f, .6f, .62f,
                            new Color(.80f, .96f, 1f, .75f));
                }
                else if (hash % 5 == 0)
                    AddAmbient(1, x + .3f, y + .4f, hash * .13f, .54f, .45f,
                        new Color(.83f, .72f, .40f, .8f));
                else if (hash % 9 == 0)
                    AddAmbient(2, x + .4f, y + .4f, hash * .16f, .8f, .55f,
                        new Color(.96f, .77f, .42f, .9f));
            }
            if (area == 2)
            {
                foreach (Vector2 point in new[] { new Vector2(3, 13), new Vector2(11, 12),
                         new Vector2(18, 12), new Vector2(24, 16) })
                    if(MineOpen((int)point.x,(int)point.y))AddAmbient(4, point.x, point.y + .31f, point.x * 1.9f, 1.8f, .55f,
                        new Color(1f, .68f, .32f, .85f));
            }
            if(area!=2 && State.weather==1)for(int n=0;n<68;n++)
                AddAmbient(6,n*11.912f,n*8.43f,n*4.7f,7+n%6,.4f,new Color(.7f,.93f,1f,.60f));
        }

        // Call from Update. Transform-only animation: no allocations or gameplay changes per frame.
        void TickAmbience()
        {
            if (PlayerTransform == null) return;
            float t = Time.time;
            Vector3 player = PlayerTransform.position;
            for (int i = 0; i < ambientMotes.Count; i++)
            {
                AmbientMote mote = ambientMotes[i];
                if (mote.transform == null || mote.renderer == null) continue;
                if(mote.kind==6){
                    var cam=worldCamera.transform.position;
                    mote.transform.position=new Vector3(cam.x+Mathf.Repeat(mote.origin.x-t*2.1f,24)-12,
                        cam.y+Mathf.Repeat(mote.origin.y-t*mote.speed,14)-7,0);
                    mote.transform.localScale=new Vector3(.26f,1.8f,1);
                    mote.transform.localRotation=Quaternion.Euler(0,0,-13f);
                    continue;
                }
                bool visible = Mathf.Abs(player.x - mote.origin.x) < 12f &&
                               Mathf.Abs(player.y - mote.origin.y) < 9f;
                if (mote.renderer.enabled != visible) mote.renderer.enabled = visible;
                if (!visible) continue;
                float wave = t * mote.speed + mote.phase;
                float x = mote.origin.x;
                float y = mote.origin.y;
                float alpha = .65f + .3f * Mathf.Sin(wave * 1.4f);
                if (mote.kind == 0) // tiny glints drift across water, then reset smoothly
                {
                    x += .28f * Mathf.Sin(wave * .6f);
                    y -= .25f * Mathf.Sin(wave);
                    mote.transform.localScale = new Vector3(1.8f+.9f*Mathf.Sin(wave*2),.43f,1);
                    alpha *= .55f + .45f * Mathf.Sin(wave * 1.8f);
                }
                else if (mote.kind == 1) // drifting leaf
                {
                    mote.transform.localRotation=Quaternion.Euler(0,0,110f*Mathf.Sin(wave*1.2f));
                    x += .98f * Mathf.Sin(wave);
                    y -= .3f * Mathf.Sin(wave * .45f);
                }
                else if (mote.kind == 2) // butterfly
                {
                    mote.renderer.sprite=Nature(Mathf.Sin(t*19+mote.phase)>0?1:2);
                    x += .74f * Mathf.Sin(wave);
                    y += .22f * Mathf.Sin(wave * 1.9f);
                }
                else if (mote.kind == 3 || mote.kind == 5) // firefly / crystal glint
                {
                    x += .12f * Mathf.Sin(wave);
                    y += .15f * Mathf.Cos(wave * .8f);
                    alpha *= .55f + .45f * Mathf.Sin(wave * 2.1f);
                }
                else // torch flame
                {
                    mote.transform.localScale=new Vector3(.65f,.73f+Mathf.Sin(wave*7)*.19f,1);
                    x += .04f * Mathf.Sin(wave * 3f);
                    y += .07f * Mathf.Cos(wave * 2.5f);
                }
                mote.transform.position = new Vector3(x, y, 0);
                Color color = mote.color;
                color.a *= Mathf.Clamp01(alpha);
                mote.renderer.color = color;
            }
        }
    }
}