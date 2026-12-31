# WorldArt: licensed pixel art selection

These images replace the temporary WorldArt sprites. The selected art uses one 16px visual system by cookomn and the Endesga 32 palette. The original artist's packs were downloaded from the author pages on itch.io. `selected_sources.json` records the source of the original selection, including small composites and recolors.

## Artist and source packs

| Pack | Author page | License file here |
|---|---|---|
| Cozy Village Tileset | https://cookomn.itch.io/cozy-village-tileset | `LICENSE-cozy-village.txt` |
| Cozy Farm Crops & Tools | https://cookomn.itch.io/cozy-farm-crops-tools | `LICENSE-cozy-farm.txt` |
| Top-Down RPG Characters | https://cookomn.itch.io/rpg-top-down-characters | `LICENSE-rpg-characters.txt` |
| Pixel Monster Bestiary | https://cookomn.itch.io/pixel-monster-bestiary | `LICENSE-monster-bestiary.txt` |
| Dungeon Crypt Tileset | https://cookomn.itch.io/dungeon-crypt-tileset | `LICENSE-dungeon-crypt.txt` |

The first four packs are marked CC0 1.0 by the author: personal/commercial use, modification and distribution permitted, credit optional. The Dungeon Crypt license allows use and modification in games, including commercial games; it prohibits reselling or redistributing the assets as an asset pack. Keep these files inside the game project and credit cookomn in the game's credits. The author requests that the packs themselves not be resold as standalone asset packs.

## Unity names

Existing resource keys are preserved: `ground_grass_0/1`, `field_tilled/wet`, `water_deep/bank`, `path_dirt`, `fence_horizontal/vertical`, `mine_floor/wall`, `ore_copper/silver/crystal`, `building_farmhouse`, `object_tree/rock`, `tool_pickaxe/hoe`, `hero_{down,up,left,right}_{0,1}`, `crop_{crisp_leaf,field_bean,morning_berry,water_sprout,rock_root,marigold,moss_melon,river_rice}_{young,mature}`, `pet_{dew,sprout,ember,turtle}`, `enemy_{dry_mote,mine_crawler}`, `boss_drought_turtle`, and `effect_{attack_warning,hit,splash}`.

Additional decoration can use the artist's names directly: `tree_apple`, `tree_pine`, `tree_dark`, `tree_stump`, `bush_berry`, `bush_flower`, `bush_plain`, `bush_small`, `barrel_water`, `barrel_wood`, `lamp_post`, `rock_pair`, `sign_arrow`, `stall_blue`, `well`, `crates_stack`, `hay_bale`, `bench`.

`building_farmhouse` is a 48×48 composite of the village roof and wall tiles. `object_tree` and `tree_apple` are 32×32, `tree_pine` is 16×32. Ground, crops, fence and most props are 16×16. Hero frames are 16×24; three small pets are 16×16, turtle and boss sprites are 32×32. Use Point texture filtering. `preview-new.png` shows a composed scene; `preview.png` is from the superseded temporary set and should not be used.

`ground_grass_0/1` are sparse grass variations. `water_bank` is a transition tile only: use grass tiles for broad land and `water_deep` for broad water. Crop imagery is adapted to the original game names; some sprites are recolored or reuse crop types until dedicated art is made.

## v0.2.0

The Mine folder uses selected Dungeon Crypt Tileset tiles and props by cookomn. The Battle folder uses Pixel Monster Bestiary animation frames and Cozy Village / Cozy Farm props by the same artist. See the license files listed above. RiverGuardian draws the original turtle in code. The three-lane board reuses the same terrain, bridge, character and dungeon artwork used in the overworld.

## v0.2.1

The original project concept art supplied by the user was used as visual reference for two new transparent character atlases made with OpenAI image generation. `Battle/creatures.png` contains the regular poses and the water phase of the guardian. `Battle/strikes.png` contains the action poses. These atlases replace the earlier creature placeholders in active gameplay and are separate from the third-party packs. Sprite rectangles and scaling are in WorldCreatures.cs. In-game animation and effects are implemented in Unity C#.

## v0.2.2

New work made with OpenAI image generation using the project concept art as reference includes Battle/landmarks.png, details.png, foliage.png, farmer.png, harvest.png, depths.png and stride.png. The player is animated from a directional walking sheet. Meadow, soil, river and path contours are drawn in WorldGrove.cs. These additions are independent of the original licensed packs.