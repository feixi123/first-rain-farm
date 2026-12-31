using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    // Purely visual three-lane duel stage. The outer combat UI owns all controls.
    public sealed partial class WorldCombat
    {
        private readonly Dictionary<string, Texture2D> duelTextures = new Dictionary<string, Texture2D>();
        private Texture2D duelWhite;

        private Texture2D DuelTexture(string name)
        {
            if (duelTextures.TryGetValue(name, out Texture2D cached)) return cached;
            Texture2D result = Resources.Load<Texture2D>("WorldArt/" + name);
            if (result != null) result.filterMode = FilterMode.Point;
            duelTextures[name] = result;
            return result;
        }

        private void DuelFill(Rect rect, Color color)
        {
            if (duelWhite == null)
            {
                duelWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                duelWhite.SetPixel(0, 0, Color.white);
                duelWhite.filterMode = FilterMode.Point;
                duelWhite.Apply();
            }
            Color before = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, duelWhite);
            GUI.color = before;
        }

        private void DuelSprite(string name, Rect rect, Color tint)
        {
            Texture2D texture = DuelTexture(name);
            if (texture == null) return;
            Color before = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill, true);
            GUI.color = before;
        }

        private void DuelSprite(Sprite sprite, Rect rect)
        {
            if (sprite == null || sprite.texture == null) return;
            Color before = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTextureWithTexCoords(rect, sprite.texture,
                new Rect(sprite.textureRect.x / sprite.texture.width,
                    sprite.textureRect.y / sprite.texture.height,
                    sprite.textureRect.width / sprite.texture.width,
                    sprite.textureRect.height / sprite.texture.height), true);
            GUI.color = before;
        }

        private void DuelBar(Rect rect, int hp, int maxHp, Color fill)
        {
            DuelFill(new Rect(rect.x - 2, rect.y - 2, rect.width + 4, rect.height + 4), new Color(.07f, .16f, .18f));
            DuelFill(rect, new Color(.20f, .28f, .29f));
            float pct = Mathf.Clamp01(maxHp > 0 ? hp / (float)maxHp : 0);
            DuelFill(new Rect(rect.x, rect.y, rect.width * pct, rect.height), fill);
            DuelFill(new Rect(rect.x, rect.y, rect.width * pct, 2), new Color(1, 1, 1, .24f));
        }

        // bounds is normally (140,115,1000,350) under a caller-owned 1280x720 GUI.matrix.
        void DrawDuelStage(Rect bounds, CombatData duel, Sprite enemySprite, int selected, int lane)
        {
            if (duel == null) return;
            bool mine = world != null && world.CurrentArea == 2;
            Color old = GUI.color;
            DuelFill(bounds, new Color(.08f, .17f, .20f));
            DuelFill(new Rect(bounds.x + 4, bounds.y + 4, bounds.width - 8, bounds.height - 8),
                mine ? new Color(.16f, .22f, .28f) : new Color(.25f, .37f, .29f));
            float laneHeight = (bounds.height - 20) / 3f;
            float left = bounds.x + 13;
            float right = bounds.xMax - 13;
            for (int row = 0; row < 3; row++)
            {
                float top = bounds.y + 9 + row * laneHeight;
                Rect strip = new Rect(left, top, right - left, laneHeight - 4);
                DuelFill(strip, mine ? new Color(.29f, .35f, .38f) : new Color(.43f, .57f, .37f));
                // An alternating mix of actual terrain art keeps the three lanes linked to the world.
                Color stone = world.State.caveFloor==3 ? new Color(.88f,.73f,1f) :
                    world.State.caveFloor==2 ? new Color(.72f,.81f,1f) : new Color(.89f,.96f,.95f);
                const int cell=35;
                for(int j=0;j<3;j++)for(int col=0;col<28;col++)
                {
                    int hash=(col*53+row*97+j*13+col*j*7)%67;
                    Rect square=new Rect(left+col*cell,top+j*cell,Mathf.Min(cell,right-left-col*cell),cell);
                    string tile;
                    if(mine){
                        tile=hash%9==0?"floor_cracked":hash%5==1?"floor_gravel":"floor_stone_a";
                        if(col==10 || col==14)tile="floor_rune";
                        if(col>=11&&col<=13)tile=j==1?"floor_grate":"floor_stone_dark";
                        DuelSprite("Mine/"+tile,square,stone);
                    }else{
                        tile=hash%5==0?"Terrain/grass_3":hash%3==0?"ground_grass_1":"ground_grass_0";
                        if(col>=11 && col<=13)
                            tile="Terrain/water_blob_"+(col==11?"031":col==12?"255":"241");
                        DuelSprite(tile,square,new Color(.89f,.96f,.89f));
                        if(j==1 && col>=11 && col<=13)
                            DuelSprite("Terrain/bridge_h_"+(col==11?"l":col==12?"m":"r"),square,Color.white);
                        if(hash%9==0 && (col<9 || col>15))
                            DuelSprite(hash%2==0?"Terrain/flower_white":"Terrain/plant_tuft",square,Color.white);
                    }
                }
                void Prop(string key, int x,int y,int size) =>
                    DuelSprite(key,new Rect(left+x,top+y,size,size),Color.white);
                if(mine){
                    Prop(row==1?"Mine/pillar":"Mine/torch_stand",321,2,46);
                    Prop(row==0?"Mine/crystal":"Mine/mushroom",484,60,42);
                    Prop(row==1?"Mine/crate":"Mine/rubble",730,2,38);
                    Prop(row==1?"Mine/torch_stand":"Mine/crystal_gold",917,42,50);
                    Prop("Mine/bones",28,66,34);
                }else{
                    Prop(row==1?"tree_stump":"bush_berry",314,0,54);
                    Prop("Terrain/flower_yellow",350,17,30);
                    Prop(row==2?"rock_pair":"bush_flower",478,60,45);
                    Prop(row==1?"object_rock":"bush_plain",735,1,39);
                    Prop(row==0?"tree_apple":"tree_dark",900,1,74);
                    Prop("bush_small",927,63,40);
                    Prop("Terrain/flower_mix",10,63,40);
                }
                DuelFill(new Rect(left, top + laneHeight - 11, strip.width, 4),
                    mine ? new Color(.07f, .13f, .18f, .55f) : new Color(.13f, .27f, .22f, .4f));
                if (row == lane)
                {
                    DuelFill(new Rect(left + 3, top + 2, strip.width - 6, 3), new Color(.98f, .82f, .45f));
                    DuelFill(new Rect(left + 3, top + laneHeight - 14, strip.width - 6, 3), new Color(.98f, .82f, .45f));
                }
                if (row == duel.intentRow)
                {
                    DuelFill(new Rect(right - 252, top + 4, 242, laneHeight - 13), new Color(.93f, .31f, .23f, .25f));
                    for (int q = 0; q < 5; q++)
                        DuelSprite("effect_attack_warning", new Rect(right - 247 + q * 47, top + 23, 27, 27), Color.white);
                }
                if (duel.terrain != null && row < duel.terrain.Length && duel.terrain[row] != 0)
                {
                    string effect = duel.terrain[row] == 1 ? "effect_splash" :
                        duel.terrain[row] == 2 ? "bush_small" : "Battle/campfire";
                    Color tint = duel.terrain[row] == 1 ? new Color(.62f, .91f, 1f) : Color.white;
                    for (int q = 0; q < 3; q++) DuelSprite(effect,
                        new Rect(left + 370 + q * 52, top + 42, 39, 39), tint);
                }
            }

            // Companions are anchored to their assigned lanes. The selected one receives a bright ring.
            int[] atLane = new int[3];
            for (int i = 0; i < duel.team.Count; i++)
            {
                CombatPet pet = duel.team[i];
                int row = Mathf.Clamp(pet.row, 0, 2);
                int slot = atLane[row]++;
                float top = bounds.y + 9 + row * laneHeight;
                float x = left + 82 + slot * 112;
                float y = top + 19;
                if (i == selected)
                {
                    DuelFill(new Rect(x - 7, y - 5, 81, 75), new Color(.99f, .82f, .42f, .32f));
                    DuelFill(new Rect(x - 8, y - 5, 81, 3), new Color(.99f, .85f, .47f));
                }
                DuelFill(new Rect(x + 8, y + 57, 47, 8), new Color(.06f, .17f, .16f, .45f));
                if(pet.id==3)DuelSprite(RiverGuardian.SpriteFor(false),new Rect(x,y,66,59));
                else DuelSprite("Battle/"+partnerKeys[pet.id]+"_idle"+(1+(int)(Time.time*4+pet.id)%3), new Rect(x, y, 64, 64),
                    pet.hp <= 0 ? new Color(.43f, .46f, .47f, .68f) : Color.white);
                DuelBar(new Rect(x, y + 66, 65, 7), pet.hp, pet.maxHp,
                    pet.hp < pet.maxHp / 3 ? new Color(.94f, .40f, .34f) : new Color(.47f, .79f, .53f));
                if (pet.acted) DuelFill(new Rect(x + 49, y + 1, 12, 12), new Color(.35f, .48f, .50f));
            }

            int enemyRow = duel.boss ? 1 : Mathf.Clamp(duel.intentRow, 0, 2);
            float enemyY = bounds.y + 9 + enemyRow * laneHeight;
            float enemyX = right - (duel.boss ? 134 : 117);
            DuelFill(new Rect(enemyX + 6, enemyY + 78, duel.boss ? 86 : 57, 11), new Color(.07f, .12f, .15f, .55f));
            if (enemySprite != null) DuelSprite(enemySprite,
                new Rect(enemyX, enemyY + (duel.boss ? 3 : 18), duel.boss ? 96 : 68, duel.boss ? 85 : 68));
            else DuelSprite(duel.boss ? "boss_drought_turtle" :
                mine ? "enemy_mine_crawler" : "enemy_dry_mote",
                new Rect(enemyX, enemyY + (duel.boss ? 3 : 18), duel.boss ? 142 : 103, duel.boss ? 84 : 67), Color.white);
            DuelBar(new Rect(enemyX - 8, enemyY + 91, duel.boss ? 112 : 84, 9),
                duel.enemyHp, duel.enemyMaxHp, new Color(.87f, .43f, .34f));
            if (duel.boss && duel.phase == 2)
                DuelSprite("effect_splash", new Rect(enemyX + 108, enemyY - 1, 37, 37), Color.white);
            GUI.color = old;
        }
    }
}