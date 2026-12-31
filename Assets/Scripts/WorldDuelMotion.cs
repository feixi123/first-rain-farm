using UnityEngine;

namespace FirstRain
{
    public sealed partial class WorldCombat
    {
        private struct DuelMotion
        {
            public bool playing;
            public bool enemy;
            public int action;
            public int pet;
            public int fromRow;
            public int toRow;
            public int oldEnemyHp;
            public int[] oldTeamHp;
            public float started;
            public float duration;
        }

        private DuelMotion duelMotion;

        public void PlayDuelAction(int action)
        {
            if (duel == null || chosen < 0 || chosen >= duel.team.Count) return;
            var pet = duel.team[chosen];
            duelMotion = new DuelMotion
            {
                playing = true,
                enemy = false,
                action = action,
                pet = chosen,
                fromRow = pet.row,
                toRow = lane,
                oldEnemyHp = duel.enemyHp,
                started = Time.unscaledTime,
                duration = action == 3 ? .38f : action == 2 ? .45f : .72f
            };
        }

        public void PlayDuelEnemy()
        {
            if (duel == null) return;
            var old = new int[duel.team.Count];
            for (int i = 0; i < old.Length; i++) old[i] = duel.team[i].hp;
            duelMotion = new DuelMotion
            {
                playing = true,
                enemy = true,
                action = duel.phase,
                toRow = duel.intentRow,
                oldTeamHp = old,
                started = Time.unscaledTime,
                duration = .9f
            };
        }

        private float DuelMotionProgress()
        {
            if (!duelMotion.playing) return -1f;
            float t = (Time.unscaledTime - duelMotion.started) / duelMotion.duration;
            if (t >= 1f) { duelMotion.playing = false; return -1f; }
            return Mathf.Clamp01(t);
        }

        private float PartnerXOffset(int index, float t)
        {
            if (t < 0f || duelMotion.enemy || duelMotion.pet != index) return 0f;
            if (duelMotion.action == 2) return 0f;
            if (duelMotion.action == 3) return 0f;
            return Mathf.Sin(t * Mathf.PI) * (duelMotion.action == 1 ? 64f : 52f);
        }

        private float EnemyXOffset(float t)
        {
            if (t < 0f || !duelMotion.enemy) return 0f;
            return -Mathf.Sin(t * Mathf.PI) * (duelMotion.action == 2 ? 65f : 42f);
        }

        private void DrawDuelMotion(Rect bounds, float laneHeight, float t)
        {
            if (t < 0f || duel == null) return;
            float left = bounds.x + 13f;
            float right = bounds.xMax - 13f;
            int row = Mathf.Clamp(duelMotion.toRow, 0, 2);
            float top = bounds.y + 9f + row * laneHeight;
            Color old = GUI.color;
            if (duelMotion.enemy)
            {
                float alpha = 1f - t;
                DuelFill(new Rect(left + 8, top + 6, right - left - 16, laneHeight - 20),
                    new Color(.99f, .20f, .15f, (.20f + .25f * Mathf.Sin(t * Mathf.PI * 3f)) * alpha));
                if (t > .22f)
                {
                    DuelSprite("effect_attack_warning", new Rect(right - 220 - t * 170, top + 20, 62, 62),
                        new Color(1f, .58f, .39f, alpha));
                    if (duelMotion.oldTeamHp != null)
                        for (int i = 0; i < duel.team.Count && i < duelMotion.oldTeamHp.Length; i++)
                        {
                            int damage = duelMotion.oldTeamHp[i] - duel.team[i].hp;
                            if (damage > 0 && t > .42f)
                                DrawDuelNumber(left + 100 + i * 100, top + 14 - (t - .42f) * 45f,
                                    "-" + damage, new Color(1f, .74f, .57f, 1f - t));
                        }
                }
            }
            else if (duelMotion.action == 3)
            {
                float origin = bounds.y + 9f + duelMotion.fromRow * laneHeight + 33f;
                float destination = top + 33f;
                float y = Mathf.Lerp(origin, destination, t);
                DuelFill(new Rect(left + 91, y + 45, 54, 4), new Color(.99f, .89f, .61f, (1f - t) * .7f));
            }
            else if (duelMotion.action == 2)
            {
                DuelFill(new Rect(left + 75, top + 13, 84, 83), new Color(.34f, .86f, .90f, (1f - t) * .33f));
                DuelSprite("effect_splash", new Rect(left + 102, top + 30, 38, 38),
                    new Color(.70f, 1f, 1f, 1f - t));
            }
            else
            {
                float progress=Mathf.Clamp01((t-.12f)/.56f);
                float projectileX = Mathf.Lerp(left + 178, right - 115, progress);
                float startY=bounds.y+9f+duelMotion.fromRow*laneHeight;
                float endY=bounds.y+9f+(duel.boss?1:duel.intentRow)*laneHeight;
                float flightY=Mathf.Lerp(startY,endY,progress)-Mathf.Sin(progress*Mathf.PI)*24;
                Color color = duelMotion.action == 0 ? new Color(1f, .91f, .61f) :
                    duel.team[duelMotion.pet].id == 0 || duel.team[duelMotion.pet].id == 3 ? new Color(.50f, .87f, 1f) :
                    duel.team[duelMotion.pet].id == 1 ? new Color(.69f, .95f, .48f) : new Color(1f, .57f, .28f);
                string sprite = duelMotion.action == 0 ? "effect_hit" :
                    duel.team[duelMotion.pet].id == 2 ? "Battle/campfire" : duel.team[duelMotion.pet].id==1 ? "bush_small" : "effect_splash";
                for(int q=1;q<6;q++){
                    float u=Mathf.Clamp01(progress-q*.024f);
                    float y=Mathf.Lerp(startY,endY,u)-Mathf.Sin(u*Mathf.PI)*24;
                    DuelFill(new Rect(Mathf.Lerp(left+188,right-105,u),y+50,13-2*q,13-2*q),new Color(color.r,color.g,color.b,.85f-q*.12f));
                }
                DuelSprite(sprite, new Rect(projectileX, flightY+34, 40, 40),
                    new Color(color.r, color.g, color.b, 1f - .25f * t));
                int damage = duelMotion.oldEnemyHp - duel.enemyHp;
                if (damage > 0 && t > .62f)
                    DrawDuelNumber(right - 140, endY + 6 - (t - .62f) * 70f, "-" + damage,
                        new Color(1f, .87f, .50f, Mathf.Min(1,(1f-t)*5f)));
            }
            GUI.color = old;
        }

        private void DrawDuelNumber(float x, float y, string text, Color color)
        {
            GUIStyle style = headline ?? GUI.skin.label;
            Color old = GUI.color;
            GUI.color = color;
            GUI.Label(new Rect(x, y, 105, 34), text, style);
            GUI.color = old;
        }
    }
}