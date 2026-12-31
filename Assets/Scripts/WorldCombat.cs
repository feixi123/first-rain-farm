using System;
using System.Collections.Generic;
using UnityEngine;

namespace FirstRain
{
    /// <summary>地表与洞穴的即时战斗。敌人和宠物都是世界中的 SpriteRenderer 对象。</summary>
    public sealed partial class WorldCombat : MonoBehaviour
    {
        private sealed class Enemy
        {
            public GameObject node;
            public SpriteRenderer renderer;
            public Transform bar;
            public GameObject warning;
            public int hp;
            public int maxHp;
            public int kind; // 0 河岸干涸生物、1 洞穴爬行兽、2 旱壳龟
            public int phase = 1;
            public float cooldown;
            public float windup;
            public float slow;
            public float burn;
            public float burnTick;
            public Vector2 markedPoint;
            public float recoil,strike;
        }

        private sealed class Ally
        {
            public int id;
            public SpriteRenderer body;
            public Vector3 aim,last;
            public Vector2 velocity;
            public float gait,speed;
            public float strike;
            public GameObject node;
            public float cooldown;
        }

        private sealed class HitEffect
        {
            public GameObject node;
            public float remaining,life;
            public Vector3 start,end,scale;
            public SpriteRenderer sprite;
            public bool trail;
        }

        public static WorldCombat Instance { get; private set; }
        public int PlayerHp => world != null && world.State != null ? world.State.playerHp : 100;
        public int PlayerMaxHp => world != null && world.State != null ? world.State.playerMaxHp : 100;
        public bool BossActive => boss != null && boss.hp > 0;
        public int BossHp => BossActive ? boss.hp : 0;
        public int BossMaxHp => boss != null ? boss.maxHp : 0;
        public int BossPhase => BossActive ? boss.phase : 0;
        public int EnemiesRemaining => enemies.Count;
        public bool IsInvulnerable => hurtCooldown > 0f;

        private WorldGame world;
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Ally> allies = new List<Ally>();
        private readonly List<HitEffect> effects = new List<HitEffect>();
        private Enemy boss;
        private Sprite unitSquare;
        private Sprite warningSprite;
        private Sprite hitSprite;
        private Sprite splashSprite;
        private float attackCooldown;
        private float hurtCooldown;
        private float wetTimer;
        private int activeArea = -1;
        private int activeFloor = -1;
        private int activeDay = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            unitSquare = MakeSquareSprite();
            warningSprite = LoadWorldSprite("effect_attack_warning", new Color(0.92f, 0.42f, 0.30f));
            hitSprite = LoadWorldSprite("effect_hit", new Color(1f, 0.87f, 0.55f));
            splashSprite = LoadWorldSprite("effect_splash", new Color(0.34f, 0.72f, 0.82f));
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Init(WorldGame owner)
        {
            world = owner;
            activeArea = -1;
        }

        private Sprite MakeSquareSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.filterMode = FilterMode.Point;
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        private Sprite LoadWorldSprite(string name, Color fallbackColor)
        {
            string path = "WorldArt/" + name;
            Sprite loaded = Resources.Load<Sprite>(path);
            if (loaded != null)
            {
                loaded.texture.filterMode = FilterMode.Point;
                return Sprite.Create(loaded.texture, loaded.textureRect, new Vector2(0.5f, 0.5f), 16f);
            }
            Texture2D texture = Resources.Load<Texture2D>(path);
            if (texture != null)
            {
                texture.filterMode = FilterMode.Point;
                return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 16f);
            }
            Texture2D fallback = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            Color outline = new Color(0.08f, 0.16f, 0.18f);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                    fallback.SetPixel(x, y, x < 2 || x > 13 || y < 2 || y > 13 ? outline : fallbackColor);
            fallback.SetPixel(5, 9, outline);
            fallback.SetPixel(10, 9, outline);
            fallback.filterMode = FilterMode.Point;
            fallback.Apply();
            return Sprite.Create(fallback, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private void Update()
        {
            if (world == null) world = WorldGame.Instance;
            if (world == null || world.State == null || world.PlayerTransform == null) return;
            if(Tactical)
            {
                if(pendingResult!=0) { if(DuelMotionProgress()<0) EndDuel(pendingResult>0); }
                else if(Input.GetKeyDown(KeyCode.Escape)) EndDuel(false);
                return;
            }
            if (world.InputBlocked) return;
            int area = world.CurrentArea;
            int floor = world.CurrentFloor;
            int day = world.State.day;
            if (area != activeArea || floor != activeFloor || day != activeDay)
            {
                activeArea = area;
                activeFloor = floor;
                activeDay = day;
                RebuildArea();
            }
            if (area == 1 && world.CanSpawnBoss && boss == null) SpawnBoss();
            SynchronizeAllies();
            if(Input.GetKeyDown(KeyCode.T) && StartDuel()) return;
            if(Input.GetKeyDown(KeyCode.G)) TeamSkill();
            if(Input.GetKeyDown(KeyCode.R)) Valve();
            TickEffects();
            float dt = Time.deltaTime;
            attackCooldown = Mathf.Max(0f, attackCooldown - dt);
            hurtCooldown = Mathf.Max(0f, hurtCooldown - dt);
            wetTimer = Mathf.Max(0f, wetTimer - dt);
            for (int i = enemies.Count - 1; i >= 0 && i < enemies.Count; i--) UpdateEnemy(enemies[i], dt);
            for (int i = 0; i < allies.Count; i++) UpdateAlly(allies[i], i, dt);
            foreach(var enemy in enemies) AnimateFoe(enemy,dt);
            foreach(var ally in allies) AnimatePartner(ally,dt);
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                effects[i].remaining -= dt;
                TickHit(effects[i]);
                if (effects[i].remaining > 0f) continue;
                if (effects[i].node != null) Destroy(effects[i].node);
                effects.RemoveAt(i);
            }
        }

        private void RebuildArea()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].warning != null) Destroy(enemies[i].warning);
                if (enemies[i].node != null) Destroy(enemies[i].node);
            }
            foreach(var fx in effects) if(fx.node!=null)Destroy(fx.node);
            effects.Clear();
            enemies.Clear();
            boss = null;
            wetTimer = shieldTime = skillTime = 0f;
            if (world.CurrentArea == 1)
            {
                SpawnEnemy(0, new Vector2(13, 10));
                SpawnEnemy(0, new Vector2(20, 15));
                if (world.CanSpawnBoss) SpawnBoss();
            }
            else if (world.CurrentArea == 2)
            {
                int floor = Mathf.Max(1, world.CurrentFloor);
                SpawnEnemy(1, new Vector2(10, 10));
                SpawnEnemy(1, new Vector2(18, 8 + floor % 3));
                SpawnEnemy(floor>1?3:1, new Vector2(15, 12));
                if(floor==3 && !world.State.dragonDefeated) SpawnEnemy(4,new Vector2(25,15));
            }
        }

        private void SpawnBoss()
        {
            if (boss != null || world == null || world.State.bossPacified) return;
            boss = SpawnEnemy(2, new Vector2(27, 11));
            world.Say("河岸深处传来低沉的水声。旱壳龟正在守护旧巢。");
        }

        private Enemy SpawnEnemy(int kind, Vector2 position)
        {
            if (!world.IsWalkable(position))
            {
                for (int radius = 1; radius <= 3 && !world.IsWalkable(position); radius++)
                    for (int dx = -radius; dx <= radius; dx++)
                        for (int dy = -radius; dy <= radius; dy++)
                        {
                            Vector2 candidate = position + new Vector2(dx, dy);
                            if (world.IsWalkable(candidate)) { position = candidate; break; }
                        }
            }
            GameObject node = new GameObject(monsterNames[kind]);
            node.transform.position = new Vector3(position.x, position.y, 0);
            SpriteRenderer renderer=CreatureBody(node,WorldCreatures.Foe(kind,1),30);
            Enemy enemy = new Enemy { node = node, renderer = renderer, kind = kind, maxHp = kind==4 ? 180 : kind==3 ? 68 : kind == 2 ? 240 : kind == 1 ? 54 : 42, cooldown = 1.1f };
            enemy.hp = enemy.maxHp;
            CreateHealthBar(enemy);
            enemies.Add(enemy);
            return enemy;
        }

        private void CreateHealthBar(Enemy enemy)
        {
            float width = enemy.kind == 2 ? 2.5f : 1.05f;
            float height = 0.15f;
            float y = enemy.kind == 2 ? 1.74f : enemy.kind==4 ? 1.38f : 0.94f;
            GameObject back = new GameObject("生命条底色");
            back.transform.SetParent(enemy.node.transform, false);
            back.transform.localPosition = new Vector3(0, y, 0);
            back.transform.localScale = new Vector3(width, height, 1);
            SpriteRenderer backRenderer = back.AddComponent<SpriteRenderer>();
            backRenderer.sprite = unitSquare;
            backRenderer.color = new Color(0.10f, 0.17f, 0.19f);
            backRenderer.sortingOrder = 50;
            GameObject front = new GameObject("生命条");
            front.transform.SetParent(enemy.node.transform, false);
            front.transform.localPosition = new Vector3(0, y, 0);
            front.transform.localScale = new Vector3(width, height * 0.65f, 1);
            SpriteRenderer frontRenderer = front.AddComponent<SpriteRenderer>();
            frontRenderer.sprite = unitSquare;
            frontRenderer.color = enemy.kind == 2 ? new Color(0.93f, 0.60f, 0.33f) : new Color(0.68f, 0.85f, 0.47f);
            frontRenderer.sortingOrder = 51;
            enemy.bar = front.transform;
        }

        private void UpdateHealthBar(Enemy enemy)
        {
            if (enemy.bar == null) return;
            float width = (enemy.kind == 2 ? 2.5f : 1.05f) * Mathf.Clamp01((float)enemy.hp / enemy.maxHp);
            enemy.bar.localScale = new Vector3(width, enemy.bar.localScale.y, 1);
            enemy.bar.localPosition = new Vector3(-((enemy.kind == 2 ? 2.5f : 1.05f) - width) * 0.5f, enemy.bar.localPosition.y, 0);
        }

        private void UpdateEnemy(Enemy enemy, float dt)
        {
            if (enemy == null || enemy.node == null || enemy.hp <= 0) return;
            Vector2 player = world.PlayerTransform.position;
            Vector2 position = enemy.node.transform.position;
            float distance = Vector2.Distance(player, position);
            enemy.cooldown -= dt;
            enemy.slow = Mathf.Max(0f, enemy.slow - dt);
            if (enemy.burn > 0f)
            {
                enemy.burn -= dt;
                enemy.burnTick -= dt;
                if (enemy.burnTick <= 0f)
                {
                    enemy.burnTick = 0.7f;
                    DamageEnemy(enemy, 3, false);
                    if (enemy.hp <= 0) return;
                }
            }
            if (enemy.windup > 0f)
            {
                enemy.windup -= dt;
                enemy.renderer.color = enemy.windup < 0.28f ? new Color(1f, 0.69f, 0.56f) : Color.white;
                if (enemy.windup <= 0f) ResolveEnemyAttack(enemy);
                return;
            }
            enemy.renderer.color = Color.white;
            float detect = enemy.kind == 2 ? 10f : 7f;
            float reach = enemy.kind == 2 ? 2.3f : 1.25f;
            if (distance > detect) return;
            if (enemy.cooldown <= 0f && distance <= reach)
            {
                BeginEnemyAttack(enemy, player);
                return;
            }
            if (distance > reach * 0.75f && enemy.slow <= 0f)
            {
                Vector2 direction = (player - position).normalized;
                float speed = enemy.kind == 2 ? (enemy.phase == 2 ? 1.65f : 1.15f) : enemy.kind == 1 ? 1.7f : 1.5f;
                Vector2 step = direction * (speed * dt);
                Vector2 next = position + step;
                if (!world.IsWalkable(next))
                {
                    Vector2 sideways = new Vector2(-direction.y, direction.x) * speed * dt;
                    if (world.IsWalkable(position + sideways)) next = position + sideways;
                    else if (world.IsWalkable(position - sideways)) next = position - sideways;
                    else next = position;
                }
                enemy.node.transform.position = new Vector3(next.x, next.y, 0);
            }
        }

        private void BeginEnemyAttack(Enemy enemy, Vector2 player)
        {
            enemy.markedPoint = player;
            enemy.windup = enemy.kind == 2 ? (enemy.phase == 2 ? 0.70f : 0.95f) : 0.65f;
            enemy.cooldown = enemy.kind == 2 ? (enemy.phase == 2 ? 1.75f : 2.3f) : 1.6f;
            if (enemy.warning != null) Destroy(enemy.warning);
            enemy.warning = new GameObject("攻击预告");
            enemy.warning.transform.position = new Vector3(player.x, player.y, 0);
            bool wave = enemy.kind == 2 && enemy.phase == 2;
            enemy.warning.transform.localScale = wave ? new Vector3(6f, 1.6f, 1) : Vector3.one * (enemy.kind == 2 ? 2.7f : 1.5f);
            SpriteRenderer marker = enemy.warning.AddComponent<SpriteRenderer>();
            marker.sprite = warningSprite;
            marker.color = wave ? new Color(0.34f, 0.74f, 0.84f, 0.72f) : new Color(1f, 0.45f, 0.28f, 0.75f);
            marker.sortingOrder = 26;
            if (enemy.kind == 2) world.Say(wave ? "旱壳龟蓄起横向急流，快离开蓝色预告区域！" : "旱壳龟震动地面，快离开红色预告区域！");
        }

        private void ResolveEnemyAttack(Enemy enemy)
        {
            if (enemy.warning != null) { Destroy(enemy.warning); enemy.warning = null; }
            enemy.strike=.31f;
            bool wave = enemy.kind == 2 && enemy.phase == 2;
            Vector2 player = world.PlayerTransform.position;
            bool hit = wave
                ? Mathf.Abs(player.x - enemy.markedPoint.x) < 3f && Mathf.Abs(player.y - enemy.markedPoint.y) < 0.8f
                : Vector2.Distance(player, enemy.markedPoint) < (enemy.kind == 2 ? 1.35f : 0.76f);
            SpawnEffect(enemy.markedPoint, wave ? splashSprite : hitSprite, wave ? new Vector2(4.5f, 1.1f) : Vector2.one * 1.25f, 0.23f);
            if(hit && wave) { Vector2 push=player+Vector2.down; if(world.IsWalkable(push)) world.PlayerTransform.position=push; }
            if (hit) DamagePlayer(enemy.kind == 2 ? (enemy.phase == 2 ? 23 : 19) : 10);
            if (enemy.kind == 2 && enemy.phase == 2 && enemies.Count < 4 && enemies.Contains(enemy))
                SpawnEnemy(0, (Vector2)enemy.node.transform.position + new Vector2(-2f, UnityEngine.Random.Range(-2f, 2f)));
        }

        private void DamagePlayer(int amount)
        {
            if (hurtCooldown > 0f) return;
            hurtCooldown = 0.65f;
            int resistance = 0;
            foreach (Ally ally in allies) if (ally.id == 3) resistance = 3;
            foreach(Ally ally in allies) if(world.State.pets[ally.id].personality==3) resistance++;
            int actual = Mathf.Max(1, (shieldTime>0 ? amount/3 : amount) - resistance);
            world.State.playerHp = Mathf.Max(0, world.State.playerHp - actual);
            SpawnEffect(world.PlayerTransform.position, hitSprite, Vector2.one * 1.1f, 0.25f);
            if (world.State.playerHp <= 0)
            {
                world.State.playerHp = world.State.playerMaxHp;
                world.PlayerTransform.position = world.CurrentArea == 2 ? new Vector3(2, 11, 0) : new Vector3(3, 11, 0);
                RebuildArea();
                world.Say("宠物带你撤到了安全处。体力恢复，可以重新挑战。");
            }
            else world.Say("受到了 " + actual + " 点伤害，留意敌人的地面预告。");
        }

        private void DamageEnemy(Enemy enemy, int damage, bool fromPlayer)
        {
            if (enemy == null || enemy.hp <= 0) return;
            if (!Tactical && enemy.kind == 2 && enemy.phase == 1) damage = wetTimer > 0f ? damage + 6 : Mathf.Max(1, damage - 4);
            enemy.recoil=.22f;
            enemy.hp = Mathf.Max(0, enemy.hp - damage);
            enemy.renderer.color = new Color(1f, 0.71f, 0.67f);
            UpdateHealthBar(enemy);
            if(!Tactical) SpawnEffect(enemy.node.transform.position + Vector3.up * 0.35f, hitSprite, Vector2.one * 0.8f, 0.18f);
            if (enemy.kind == 2 && enemy.phase == 1 && enemy.hp <= enemy.maxHp / 2 && enemy.hp > 0)
            {
                enemy.phase = 2;
                enemy.cooldown = 0.35f;
                wetTimer = 5f;
                world.Say("旱壳龟的背壳涌出急流！第二阶段开始，注意横向水浪。");
            }
            if (enemy.hp > 0) return;
            if (enemy.warning != null) Destroy(enemy.warning);
            enemies.Remove(enemy);
            if (enemy == boss)
            {
                boss = null;
                RewardTeam(3);
                world.OnBossPacified();
                world.Say("旱壳龟平静下来。修复水路后，可以邀请它入住。" );
            }
            else
            {
                if(enemy.kind==4) world.State.dragonDefeated=true;
                RewardTeam(enemy.kind==4?3:1);
                world.State.wood++;
                world.State.stone++;
                if(UnityEngine.Random.Range(0,3)==0) world.State.seeds[UnityEngine.Random.Range(0,3)]++;
                world.Say(fromPlayer ? "你击退敌人，获得了材料；宠物也成长了。" : "宠物击退敌人，获得了材料并增加亲密度。");
            }
            if(enemy.kind==4) world.Say("晶翼龙已退让！靠近祭坛按 E 领取晶种。");
            world.Save();
            Destroy(enemy.node);
        }

        private void RewardTeam(int bond)
        {
            if (world.State.pets == null) return;
            foreach (WorldPet pet in world.State.pets)
            {
                if (!pet.owned || !pet.inTeam) continue;
                pet.bond+=bond;
                pet.xp+=bond;
                while(pet.level<8 && pet.xp>=2*pet.level) {pet.xp-=2*pet.level; pet.level++;}
            }
            world.Save();
        }

        public void Attack()
        {
            if (world == null || world.CurrentArea == 0 || attackCooldown > 0f) return;
            attackCooldown = 0.43f;
            world.PlayTool(6);
            Vector2 player = world.PlayerTransform.position;
            Vector2 facing = world.Facing.sqrMagnitude > 0.01f ? world.Facing.normalized : Vector2.down;
            Enemy target = null;
            float closest = 2.4f;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.hp <= 0) continue;
                Vector2 delta = (Vector2)enemy.node.transform.position - player;
                float distance = delta.magnitude;
                if (distance >= closest) continue;
                if (distance > 0.8f && Vector2.Dot(delta.normalized, facing) < 0.05f) continue;
                target = enemy;
                closest = distance;
            }
            SpawnEffect(player + facing * 0.8f, hitSprite, Vector2.one * 0.9f, 0.15f);
            if (target == null) return;
            int damage = 18;
            if (world.SelectedTool == 5) damage += 3;
            DamageEnemy(target, damage, true);
        }

        public void PlayerAttack() { Attack(); }

        public void UseWaterBottle()
        {
            if (world == null || world.CurrentArea == 0) return;
            if (enemies.Count == 0) { world.Say("附近没有需要对付的敌人。"); return; }
            if (world.State.produce == null || world.State.produce.Length <= 3 || world.State.produce[3] < 2)
            {
                world.Say("蓄水瓶需要 2 个水芽菜。");
                return;
            }
            world.State.Consume(3,2);
            world.Save();
            wetTimer = 7f;
            Vector2 point = world.PlayerTransform.position + (Vector3)(world.Facing * 1.5f);
            SpawnEffect(point, splashSprite, Vector2.one * 2.3f, 0.75f);
            foreach (Enemy enemy in enemies)
                if (Vector2.Distance(enemy.node.transform.position, point) < 3f) enemy.slow = Mathf.Max(enemy.slow, 2f);
            world.Say("使用蓄水瓶，湿地削弱了旱壳龟的干裂防护。");
        }

        private void SynchronizeAllies()
        {
            if (world.State.pets == null) return;
            for (int i = allies.Count - 1; i >= 0; i--)
            {
                Ally ally = allies[i];
                if (ally.id < world.State.pets.Length && world.State.pets[ally.id].owned && world.State.pets[ally.id].inTeam) continue;
                if (ally.node != null) Destroy(ally.node);
                allies.RemoveAt(i);
            }
            for (int id = 0; id < world.State.pets.Length; id++)
            {
                WorldPet pet = world.State.pets[id];
                if (!pet.owned || !pet.inTeam) continue;
                bool exists = false;
                foreach (Ally ally in allies) if (ally.id == id) exists = true;
                if (exists) continue;
                GameObject node = new GameObject(WorldCatalog.PetNames[id] + " 协战");
                node.transform.position = world.PlayerTransform.position + new Vector3(-1f + (id % 3), -1f, 0);
                var renderer=CreatureBody(node,WorldCreatures.Pet(id),31);
                renderer.flipX=id==3;
                if(id==3)node.transform.localScale=Vector3.one*.52f;
                allies.Add(new Ally { body=renderer,last=node.transform.position,id = id, node = node, cooldown = 0.6f + id * 0.15f });
            }
        }

        private void UpdateAlly(Ally ally, int index, float dt)
        {
            if (ally.node == null || world.PlayerTransform == null) return;
            Vector2 player = world.PlayerTransform.position;
            Vector2 desired = player + new Vector2((index % 3 - 1) * 1.48f, index==1?-1.56f:-1.08f);
            Vector2 position = ally.node.transform.position;
            float distance = Vector2.Distance(position, desired);
            if (distance > 5f) ally.node.transform.position = world.IsWalkable(desired)?desired:player;
            else if (distance > 0.045f)
            {
                Vector2 next = Vector2.SmoothDamp(position,desired,ref ally.velocity,.18f+index*.042f,5.55f,dt);
                if (world.IsWalkable(next)) ally.node.transform.position = new Vector3(next.x, next.y, 0);
                else if(Vector2.Distance(position,player)>2.6f) ally.node.transform.position=player;
            }
            else ally.velocity=Vector2.zero;
            ally.cooldown -= dt;
            if (ally.cooldown > 0f || world.CurrentArea == 0) return;
            Enemy target = null;
            float nearest = 3.8f;
            foreach (Enemy enemy in enemies)
            {
                float d = Vector2.Distance(ally.node.transform.position, enemy.node.transform.position);
                if (enemy.hp > 0 && d < nearest) { nearest = d; target = enemy; }
            }
            if (target == null) return;
            int level = Mathf.Max(1, world.State.pets[ally.id].level);
            WorldPet companion = world.State.pets[ally.id];
            int damage = 6 + level * 2 + (ally.id == 2 ? 3 : 0);
            if (companion.personality == 2 && world.State.playerHp < world.State.playerMaxHp / 2) damage += 3;
            if (ally.id == 0)
            {
                target.slow = Mathf.Max(target.slow, companion.form == 2 ? 1.1f : 0.7f);
                wetTimer = Mathf.Max(wetTimer, companion.form == 1 ? 3.5f : 2.2f);
                if (companion.form == 1) damage += 3;
            }
            if (ally.id == 1)
            {
                target.slow = Mathf.Max(target.slow, companion.form == 1 ? 1.7f : 1.1f);
                if (companion.form == 2) damage += 4;
            }
            if (ally.id == 2)
            {
                target.burn = companion.form == 1 ? 3.2f : 2.1f;
                target.burnTick = 0.7f;
                if (companion.form == 2) damage += 5;
            }
            if (ally.id == 3) damage += 4;
            StartStrike(ally,target);
            DamageEnemy(target, damage, false);
            ally.cooldown = ally.id == 3 ? 1.8f : 1.35f;
        }

        private void SpawnEffect(Vector2 position, Sprite sprite, Vector2 scale, float duration)
        {
            GameObject node = new GameObject("战斗效果");
            node.transform.position = position;
            node.transform.localScale = new Vector3(scale.x, scale.y, 1);
            SpriteRenderer renderer = node.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 53;
            effects.Add(new HitEffect { node = node, remaining = duration,life=duration,scale=node.transform.localScale,sprite=renderer });
        }
    }
}