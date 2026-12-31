using UnityEngine;

namespace FirstRain
{
    public partial class WorldGame
    {
        private const string MineArt = "Mine/";

        private bool MineOpen(int x, int y)
        {
            return x >= 0 && x < WildW && y >= 0 && y < WildH &&
                   State.caveTiles[y * WildW + x] == 1;
        }

        // Called once per cave cell from BuildMap. One floor layer, then wall / ore / detail.
        void DrawMineTile(int x, int y, int kind)
        {
            int pattern = Pattern(x, y) + State.caveFloor * 37;
            bool open = kind == 1;
            string floor;
            if (State.caveFloor == 1)
                floor = pattern % 17 == 0 ? "floor_moss" : pattern % 7 == 0 ? "floor_cracked" :
                        pattern % 3 == 0 ? "floor_stone_b" : "floor_stone_a";
            else if (State.caveFloor == 2)
                floor = pattern % 11 == 0 ? "floor_gravel" : pattern % 6 == 0 ? "floor_cracked" :
                        pattern % 3 == 0 ? "floor_stone_a" : "floor_stone_dark";
            else
                floor = pattern % 13 == 0 ? "floor_rune" : pattern % 5 == 0 ? "floor_cracked" :
                        pattern % 4 == 0 ? "floor_grate" : "floor_stone_dark";
            var ground = Place(MineArt + floor, x, y, 0);
            if (State.caveFloor == 1) ground.color = new Color(.95f, 1f, .88f);
            else if (State.caveFloor == 2) ground.color = new Color(.84f, .89f, 1f);
            else ground.color = new Color(.85f, .76f, .9f);

            if (!open)
            {
                bool edge = MineOpen(x, y - 1) || MineOpen(x - 1, y) || MineOpen(x + 1, y);
                var wall = Place(MineArt + (edge ? "wall_edge" : "wall_solid"), x, y, 2);
                wall.color = State.caveFloor == 1 ? new Color(.89f, .96f, .82f) :
                             State.caveFloor == 2 ? new Color(.73f, .82f, .96f) :
                             new Color(.77f, .7f, .84f);
                if (kind == 2)
                {
                    string ore = State.caveFloor == 1 ? (pattern % 3 == 0 ? "ore_copper" : "ore_silver") :
                                 State.caveFloor == 2 ? (pattern % 4 == 0 ? "ore_copper" : "ore_crystal") :
                                 (pattern % 5 == 0 ? "ore_silver" : "ore_crystal");
                    Place(ore, x, y + .04f, 5);
                }
                else if (edge && pattern % 23 == 0)
                    Place(MineArt + "cobweb_ne", x, y + .02f, 5);
                return;
            }

            // Sparse floor detail makes the route readable instead of covering every tile.
            if (x > 3 && x < WildW - 2 && y > 2 && y < WildH - 2)
            {
                if (pattern % 47 == 0) Place(MineArt + "rubble", x, y, 3);
                else if (State.caveFloor == 1 && pattern % 59 == 0) Place(MineArt + "mushroom", x, y, 3);
                else if (State.caveFloor == 2 && pattern % 73 == 0) Place(MineArt + "bones", x, y, 3);
                else if (State.caveFloor == 3 && pattern % 61 == 0) Place(MineArt + "skull_pile", x, y, 3);
            }
        }

        // The same entrance and exit coordinates are used on every mine floor.
        void DrawMineScenery()
        {
            Place(MineArt + "stairs_up", 2, 11, 8);
            if (State.caveFloor < 3) Place(MineArt + "stairs_down", 25, 15, 8);
            else Place(MineArt + "altar", 25, 15, 8);

            // Warm lamps at decision points; outer reaches keep the cavern mood.
            foreach (Vector2 p in new[] { new Vector2(3, 13), new Vector2(11, 12),
                     new Vector2(18, 12), new Vector2(24, 16) })
            {
                if (MineOpen((int)p.x, (int)p.y))
                {
                    Place(MineArt + "torch_stand", p.x, p.y, 9);
                    var glow = Place(MineArt + "torch_stand", p.x, p.y, 1, 1.45f);
                    glow.color = new Color(1f, .66f, .32f, .13f);
                }
            }
            if (MineOpen(4, 13)) Place(MineArt + "crate", 4, 13, 5);
            if (MineOpen(5, 9)) Place(MineArt + "barrel", 5, 9, 5);
            if (MineOpen(14, 10)) Place(MineArt + "pillar", 14, 10, 5);
            if (State.caveFloor > 1 && MineOpen(16, 9)) Place(MineArt + "crystal", 16, 9, 6);
            if (State.caveFloor == 3 && MineOpen(22, 14)) Place(MineArt + "statue", 22, 14, 5);
        }
    }
}
