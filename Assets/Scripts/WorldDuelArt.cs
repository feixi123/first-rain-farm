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

        private void DuelSprite(Sprite sprite, Rect rect, Color tint, bool flip=false)
        {
            Color before = GUI.color;
            GUI.color = tint;
            WorldCreatures.Draw(sprite,rect,flip);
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
        void DrawDuelStage(Rect bounds, CombatData duel, int selected, int lane)
        {
            if (duel == null) return;
            bool mine = world != null && world.CurrentArea == 2;
            Color old = GUI.color;
            DuelFill(bounds, new Color(.08f, .17f, .20f));
            DuelFill(new Rect(bounds.x + 4, bounds.y + 4, bounds.width - 8, bounds.height - 8),
                mine ? new Color(.16f, .22f, .28f) : new Color(.25f, .37f, .29f));
            float laneHeight = (bounds.height - 20) / 3f;
            float motionT = DuelMotionProgress();
            float left = bounds.x + 13;
            float right = bounds.xMax - 13;
            for (int row = 0; row < 3; row++)
            {
                float top = bounds.y + 9 + row * laneHeight;
                Rect strip = new Rect(left, top, right - left, laneHeight - 4);
                DuelFill(strip, mine ? new Color(.29f, .35f, .38f) : new Color(.43f, .57f, .37f));
                world.PaintLane(strip,row);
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
                float x = left + 97 + slot * 112;
                float y = top + 19;
                if (motionT >= 0f && !duelMotion.enemy && duelMotion.action == 3 && duelMotion.pet == i)
                    y = bounds.y + 9 + Mathf.Lerp(duelMotion.fromRow, duelMotion.toRow, motionT) * laneHeight + 19;
                x += PartnerXOffset(i, motionT);
                if (i == selected)
                {
                    DuelFill(new Rect(x - 7, y - 5, 81, 75), new Color(.99f, .82f, .42f, .32f));
                    DuelFill(new Rect(x - 8, y - 5, 81, 3), new Color(.99f, .85f, .47f));
                }
                DuelFill(new Rect(x + 8, y + 57, 47, 8), new Color(.06f, .17f, .16f, .45f));
                bool striking=motionT>.11f && motionT<.72f && !duelMotion.enemy && duelMotion.pet==i && duelMotion.action<2;
                Sprite partner = WorldCreatures.Pet(pet.id,striking);
                y-=Mathf.Round(Mathf.Sin(Time.time*3+i)*1.8f);
                Color partnerTint = pet.hp <= 0 ? new Color(.43f, .46f, .47f, .68f) :
                    motionT >= 0f && duelMotion.enemy && duelMotion.oldTeamHp != null &&
                    i < duelMotion.oldTeamHp.Length && duelMotion.oldTeamHp[i] > pet.hp &&
                    (int)(Time.unscaledTime * 14f) % 2 == 0 ? new Color(1f, .62f, .56f) : Color.white;
                DuelSprite(partner, new Rect(x - 8, y - 11, pet.id == 3 ? 86 : 82, pet.id == 3 ? 86 : 82), partnerTint,pet.id==3);
                DuelBar(new Rect(x, y + 66, 65, 7), pet.hp, pet.maxHp,
                    pet.hp < pet.maxHp / 3 ? new Color(.94f, .40f, .34f) : new Color(.47f, .79f, .53f));
                if (pet.acted) DuelFill(new Rect(x + 69, y + 66, 8, 7), new Color(.35f, .48f, .50f));
            }

            int enemyRow = duel.boss ? 1 : Mathf.Clamp(duel.intentRow, 0, 2);
            float enemyY = bounds.y + 9 + enemyRow * laneHeight;
            float enemyX = right - (duel.boss ? 147 : 123) + EnemyXOffset(motionT);
            DuelFill(new Rect(enemyX + 6, enemyY + 78, duel.boss ? 86 : 57, 11), new Color(.07f, .12f, .15f, .55f));
            bool lunging=motionT>.12f && motionT<.72f && duelMotion.enemy;
            Sprite foe = WorldCreatures.Foe(opponent.kind, duel.phase,lunging);
            enemyY-=Mathf.Round(Mathf.Sin(Time.time*2.6f)*2);
            Color foeTint = motionT > .61f && !duelMotion.enemy && duelMotion.oldEnemyHp > duel.enemyHp &&
                (int)(Time.unscaledTime * 14f) % 2 == 0 ? new Color(1f, .69f, .61f) : Color.white;
            DuelSprite(foe, new Rect(enemyX, enemyY + (duel.boss ? -7 : 7), duel.boss ? 120 : 92, duel.boss ? 100 : 83), foeTint,lunging && opponent.kind==4);
            DuelBar(new Rect(enemyX - 7, enemyY + 95, duel.boss ? 133 : 104, 9),
                duel.enemyHp, duel.enemyMaxHp, new Color(.87f, .43f, .34f));
            if (duel.boss && duel.phase == 2)
                DuelSprite("effect_splash", new Rect(enemyX + 108, enemyY - 1, 37, 37), Color.white);
            DrawDuelMotion(bounds, laneHeight, motionT);
            GUI.color = old;
        }
    }
}