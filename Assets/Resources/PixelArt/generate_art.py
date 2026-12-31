"""Generate original pixel sprites for First Rain. No external assets are used."""

from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).parent

C = {
    "outline": "#17333b",
    "outline2": "#31505a",
    "grass": "#6c9858",
    "grass_light": "#9fc36b",
    "grass_dark": "#4e7851",
    "soil": "#8e6042",
    "soil_dark": "#634636",
    "soil_light": "#bd8054",
    "water": "#55a9ba",
    "water_light": "#a6d9d3",
    "water_dark": "#34798b",
    "leaf": "#76a657",
    "leaf_light": "#bbd779",
    "leaf_dark": "#3d754e",
    "gold": "#e9c56a",
    "gold_light": "#f7e3a0",
    "berry": "#c75c72",
    "berry_light": "#ec8292",
    "orange": "#dc7d48",
    "orange_light": "#efa45a",
    "cream": "#f2e4b6",
    "shell": "#7e9661",
    "shell_light": "#b7c984",
    "shell_dark": "#526c57",
}


def image(size):
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def rect(d, x0, y0, x1, y1, col):
    d.rectangle((x0, y0, x1, y1), fill=C.get(col, col))


def save(name, im):
    im.save(ROOT / f"{name}.png", optimize=True)


def terrain():
    im, d = image(16)
    rect(d, 0, 0, 15, 15, "grass")
    for x, y in [(1, 2), (12, 1), (5, 6), (14, 11), (2, 13), (9, 10)]:
        rect(d, x, y, x + 1, y + 1, "grass_light")
    for x, y in [(7, 1), (3, 9), (11, 14)]:
        rect(d, x, y, x, y + 2, "grass_dark")
    save("tile_grass", im)

    im, d = image(16)
    rect(d, 0, 0, 15, 15, "grass_dark")
    rect(d, 1, 1, 14, 14, "soil_dark")
    rect(d, 2, 2, 13, 13, "soil")
    for x, y in [(3, 4), (10, 3), (5, 10), (12, 11)]:
        rect(d, x, y, x + 1, y, "soil_light")
    save("tile_soil", im)

    im, d = image(16)
    rect(d, 0, 0, 15, 15, "grass_dark")
    rect(d, 1, 1, 14, 14, "soil_dark")
    rect(d, 2, 2, 13, 13, "soil")
    rect(d, 2, 7, 12, 8, "water_dark")
    rect(d, 4, 6, 14, 6, "water")
    rect(d, 5, 5, 8, 5, "water_light")
    rect(d, 3, 11, 8, 11, "water")
    save("tile_soil_wet", im)

    im, d = image(16)
    rect(d, 0, 0, 15, 15, "water_dark")
    rect(d, 1, 1, 14, 14, "water")
    for x, y in [(2, 3), (10, 5), (5, 11)]:
        rect(d, x, y, x + 3, y, "water_light")
        rect(d, x + 1, y + 1, x + 4, y + 1, "water_dark")
    save("tile_water", im)

    im, d = image(16)
    rect(d, 0, 0, 15, 15, "soil")
    for x, y in [(1, 1), (11, 2), (4, 12)]:
        rect(d, x, y, x + 2, y + 1, "soil_light")
    for path in [[(3, 2), (4, 4), (7, 5), (7, 8)], [(12, 4), (10, 6), (10, 10), (8, 12)]]:
        d.line(path, fill=C["soil_dark"], width=1)
    save("tile_dry_crack", im)

    im, d = image(16)
    rect(d, 0, 0, 15, 15, "soil")
    rect(d, 0, 0, 5, 15, "grass_dark")
    rect(d, 0, 0, 3, 15, "grass")
    rect(d, 10, 1, 15, 14, "water_dark")
    rect(d, 11, 2, 15, 13, "water")
    rect(d, 12, 4, 14, 4, "water_light")
    save("tile_riverbank", im)


def crop_base(d):
    rect(d, 7, 8, 8, 15, "outline")
    rect(d, 8, 8, 8, 15, "leaf_dark")
    rect(d, 3, 10, 6, 11, "outline")
    rect(d, 4, 10, 6, 10, "leaf")
    rect(d, 9, 11, 12, 12, "outline")
    rect(d, 9, 11, 11, 11, "leaf")


def crop_sprites():
    im, d = image(16)
    rect(d, 7, 10, 8, 15, "outline")
    rect(d, 8, 11, 8, 14, "leaf_dark")
    rect(d, 4, 9, 7, 11, "outline")
    rect(d, 5, 9, 7, 10, "leaf")
    rect(d, 8, 8, 11, 10, "outline")
    rect(d, 8, 9, 10, 10, "leaf_light")
    save("crop_seedling", im)

    im, d = image(16)
    crop_base(d)
    rect(d, 5, 5, 9, 9, "outline")
    rect(d, 6, 6, 8, 8, "leaf")
    rect(d, 8, 4, 11, 7, "outline")
    rect(d, 8, 5, 10, 6, "leaf_light")
    save("crop_growing", im)

    im, d = image(16)
    crop_base(d)
    for a in [(4, 4, 8, 8), (7, 3, 12, 8), (2, 7, 7, 10)]:
        rect(d, *a, "outline")
    rect(d, 5, 5, 8, 7, "leaf")
    rect(d, 8, 4, 11, 7, "leaf_light")
    rect(d, 3, 8, 6, 9, "leaf")
    save("crop_crisp_leaf", im)

    im, d = image(16)
    crop_base(d)
    rect(d, 4, 4, 6, 8, "outline")
    rect(d, 9, 3, 12, 7, "outline")
    rect(d, 4, 4, 5, 6, "leaf")
    rect(d, 10, 4, 11, 6, "leaf_light")
    for x, y in [(5, 8), (10, 8), (4, 11)]:
        rect(d, x, y, x + 1, y + 2, "gold")
        rect(d, x, y, x, y, "gold_light")
    save("crop_field_bean", im)

    im, d = image(16)
    crop_base(d)
    rect(d, 3, 4, 12, 10, "outline")
    rect(d, 4, 5, 11, 9, "leaf_dark")
    rect(d, 5, 4, 8, 7, "leaf")
    rect(d, 9, 5, 11, 7, "leaf_light")
    for x, y in [(4, 6), (10, 8), (6, 9)]:
        rect(d, x, y, x + 1, y + 1, "berry")
        rect(d, x, y, x, y, "berry_light")
    save("crop_morning_berry", im)

    im, d = image(16)
    rect(d, 2, 13, 13, 15, "water_dark")
    rect(d, 3, 14, 12, 14, "water_light")
    for x, height in [(4, 7), (7, 4), (10, 6)]:
        rect(d, x, height, x + 1, 13, "outline")
        rect(d, x + 1, height + 1, x + 1, 12, "water")
        rect(d, x - 1, height + 2, x + 2, height + 3, "leaf")
        rect(d, x + 1, height + 2, x + 2, height + 2, "water_light")
    save("crop_water_sprout", im)

    im, d = image(16)
    rect(d, 5, 6, 10, 13, "outline")
    rect(d, 6, 7, 9, 12, "orange")
    rect(d, 6, 9, 7, 11, "orange_light")
    rect(d, 7, 13, 7, 15, "outline")
    rect(d, 8, 13, 8, 14, "orange")
    rect(d, 3, 5, 7, 8, "outline")
    rect(d, 4, 5, 7, 7, "leaf")
    rect(d, 8, 4, 12, 8, "outline")
    rect(d, 8, 5, 11, 7, "leaf_light")
    save("crop_rock_root", im)

    im, d = image(16)
    crop_base(d)
    for x, y in [(7, 2), (4, 4), (10, 4), (7, 7)]:
        rect(d, x, y, x + 2, y + 2, "outline")
        rect(d, x, y, x + 1, y + 1, "gold")
    rect(d, 6, 4, 9, 7, "orange")
    rect(d, 7, 5, 8, 6, "gold_light")
    save("crop_marigold", im)

    im, d = image(16)
    crop_base(d)
    rect(d, 3, 6, 12, 13, "outline")
    rect(d, 4, 7, 11, 12, "leaf_dark")
    rect(d, 5, 7, 10, 10, "leaf")
    rect(d, 6, 8, 7, 9, "leaf_light")
    rect(d, 9, 11, 10, 11, "leaf_light")
    rect(d, 7, 5, 8, 7, "outline")
    rect(d, 8, 5, 8, 6, "leaf")
    save("crop_moss_melon", im)

    im, d = image(16)
    for x in [4, 8, 12]:
        rect(d, x, 5, x, 14, "outline")
        rect(d, x + 1, 6, x + 1, 13, "leaf_dark")
        rect(d, x - 1, 4, x + 1, 5, "gold")
        rect(d, x - 1, 7, x, 8, "gold_light")
        rect(d, x - 2, 10, x, 11, "leaf")
    save("crop_river_rice", im)


def eyes(d, x, y, spacing=5):
    rect(d, x, y, x + 1, y + 1, "outline")
    rect(d, x + spacing, y, x + spacing + 1, y + 1, "outline")
    rect(d, x, y, x, y, "cream")
    rect(d, x + spacing, y, x + spacing, y, "cream")


def pet_sprites():
    im, d = image(24)
    rect(d, 8, 1, 14, 7, "outline")
    rect(d, 9, 2, 13, 7, "water")
    rect(d, 10, 2, 11, 3, "water_light")
    rect(d, 5, 7, 18, 19, "outline")
    rect(d, 6, 7, 17, 18, "water_dark")
    rect(d, 7, 8, 16, 17, "water")
    rect(d, 8, 9, 11, 11, "water_light")
    rect(d, 7, 19, 10, 21, "outline")
    rect(d, 14, 19, 17, 21, "outline")
    eyes(d, 8, 12, 6)
    rect(d, 11, 16, 12, 16, "berry")
    save("pet_dew", im)

    im, d = image(24)
    rect(d, 2, 4, 9, 11, "outline")
    rect(d, 3, 5, 8, 10, "leaf")
    rect(d, 5, 6, 7, 8, "leaf_light")
    rect(d, 15, 3, 21, 11, "outline")
    rect(d, 16, 4, 20, 10, "leaf_dark")
    rect(d, 5, 9, 19, 20, "outline")
    rect(d, 6, 10, 18, 19, "cream")
    rect(d, 7, 11, 17, 14, "leaf_light")
    rect(d, 7, 20, 10, 22, "outline")
    rect(d, 15, 20, 18, 22, "outline")
    eyes(d, 8, 14, 7)
    rect(d, 11, 18, 12, 18, "berry")
    save("pet_sprout", im)

    im, d = image(24)
    rect(d, 3, 2, 8, 12, "outline")
    rect(d, 4, 3, 7, 11, "orange")
    rect(d, 15, 2, 20, 11, "outline")
    rect(d, 16, 3, 19, 10, "orange_light")
    rect(d, 4, 9, 19, 20, "outline")
    rect(d, 5, 10, 18, 19, "orange")
    rect(d, 7, 16, 17, 19, "cream")
    rect(d, 3, 17, 5, 22, "outline")
    rect(d, 4, 18, 5, 21, "orange_light")
    rect(d, 18, 17, 21, 21, "outline")
    rect(d, 19, 18, 20, 20, "gold")
    eyes(d, 8, 12, 7)
    rect(d, 11, 17, 12, 17, "outline")
    save("pet_ember", im)

    im, d = image(24)
    rect(d, 2, 9, 21, 19, "outline")
    rect(d, 3, 10, 20, 18, "shell_dark")
    rect(d, 5, 7, 17, 17, "outline")
    rect(d, 6, 8, 16, 16, "shell")
    rect(d, 8, 8, 13, 10, "shell_light")
    rect(d, 9, 12, 11, 15, "shell_light")
    rect(d, 18, 12, 22, 17, "outline")
    rect(d, 19, 13, 21, 16, "cream")
    rect(d, 20, 14, 20, 14, "outline")
    rect(d, 4, 19, 7, 22, "outline")
    rect(d, 16, 19, 19, 22, "outline")
    save("pet_turtle", im)

    im, d = image(48)
    rect(d, 2, 29, 45, 39, "outline")
    rect(d, 4, 30, 43, 37, "shell_dark")
    rect(d, 8, 17, 37, 36, "outline")
    rect(d, 10, 18, 35, 34, "shell_dark")
    rect(d, 12, 19, 33, 32, "shell")
    for x, y in [(13, 21), (22, 19), (29, 23), (18, 27), (27, 29)]:
        rect(d, x, y, x + 5, y + 4, "outline2")
        rect(d, x + 1, y + 1, x + 4, y + 3, "shell_light")
    rect(d, 36, 26, 46, 35, "outline")
    rect(d, 37, 27, 44, 33, "cream")
    rect(d, 41, 29, 42, 30, "outline")
    rect(d, 9, 38, 16, 44, "outline")
    rect(d, 31, 38, 39, 44, "outline")
    rect(d, 11, 39, 14, 42, "soil")
    rect(d, 33, 39, 37, 42, "soil")
    rect(d, 4, 33, 9, 36, "water_dark")
    rect(d, 2, 34, 7, 35, "water")
    rect(d, 16, 16, 19, 19, "soil_light")
    rect(d, 27, 14, 30, 18, "soil_light")
    save("boss_drought_turtle", im)

    im, d = image(24)
    rect(d, 5, 8, 18, 19, "outline")
    rect(d, 6, 9, 17, 18, "soil")
    rect(d, 7, 10, 15, 12, "soil_light")
    rect(d, 8, 14, 9, 15, "outline")
    rect(d, 14, 14, 15, 15, "outline")
    rect(d, 7, 19, 10, 21, "outline")
    rect(d, 15, 19, 18, 21, "outline")
    rect(d, 11, 5, 12, 9, "soil_dark")
    rect(d, 4, 4, 6, 6, "soil_light")
    rect(d, 17, 4, 19, 6, "soil_light")
    save("enemy_dry_mote", im)


def icons():
    im, d = image(16)
    rect(d, 4, 1, 11, 4, "outline")
    rect(d, 5, 2, 10, 3, "gold")
    rect(d, 3, 4, 12, 14, "outline")
    rect(d, 4, 5, 11, 13, "soil_light")
    rect(d, 5, 6, 10, 12, "gold")
    rect(d, 7, 7, 8, 9, "leaf_dark")
    save("icon_seed_bag", im)

    im, d = image(16)
    rect(d, 4, 4, 8, 13, "outline")
    rect(d, 5, 5, 7, 12, "water")
    rect(d, 7, 3, 13, 5, "outline")
    rect(d, 8, 4, 12, 4, "water_dark")
    rect(d, 12, 5, 14, 6, "water_light")
    save("icon_watering_can", im)

    im, d = image(16)
    rect(d, 5, 1, 10, 4, "outline")
    rect(d, 6, 2, 9, 3, "water_light")
    rect(d, 4, 4, 11, 14, "outline")
    rect(d, 5, 5, 10, 13, "water")
    rect(d, 6, 6, 7, 8, "water_light")
    save("icon_water_bottle", im)

    im, d = image(16)
    rect(d, 6, 4, 9, 11, "gold")
    rect(d, 4, 6, 11, 9, "gold")
    rect(d, 6, 0, 9, 2, "gold_light")
    rect(d, 6, 13, 9, 15, "gold_light")
    rect(d, 0, 6, 2, 9, "gold_light")
    rect(d, 13, 6, 15, 9, "gold_light")
    save("icon_sun", im)

    im, d = image(16)
    rect(d, 2, 3, 12, 7, "outline2")
    rect(d, 3, 2, 11, 6, "cream")
    rect(d, 4, 9, 5, 12, "water")
    rect(d, 8, 10, 9, 13, "water")
    rect(d, 12, 8, 13, 11, "water")
    save("icon_rain", im)

    im, d = image(16)
    rect(d, 2, 6, 13, 11, "outline")
    rect(d, 3, 7, 12, 10, "soil")
    rect(d, 5, 7, 5, 10, "soil_light")
    rect(d, 10, 7, 10, 10, "soil_dark")
    save("icon_wood", im)

    im, d = image(16)
    rect(d, 2, 7, 12, 13, "outline")
    rect(d, 3, 6, 10, 12, "outline2")
    rect(d, 4, 7, 9, 11, "cream")
    rect(d, 5, 7, 6, 8, "water_light")
    save("icon_stone", im)

    im, d = image(16)
    rect(d, 2, 5, 13, 13, "outline")
    rect(d, 3, 6, 12, 12, "soil_dark")
    rect(d, 5, 4, 8, 8, "leaf")
    rect(d, 8, 6, 11, 9, "leaf_light")
    save("icon_compost", im)


def preview():
    names = [
        "tile_grass", "tile_soil", "tile_soil_wet", "tile_water", "tile_dry_crack", "tile_riverbank",
        "crop_seedling", "crop_growing", "crop_crisp_leaf", "crop_field_bean", "crop_morning_berry", "crop_water_sprout",
        "crop_rock_root", "crop_marigold", "crop_moss_melon", "crop_river_rice",
        "pet_dew", "pet_sprout", "pet_ember", "pet_turtle", "enemy_dry_mote", "boss_drought_turtle",
        "icon_seed_bag", "icon_watering_can", "icon_water_bottle", "icon_sun", "icon_rain", "icon_wood", "icon_stone", "icon_compost",
    ]
    cols = 6
    slot = 96
    rows = (len(names) + cols - 1) // cols
    out = Image.new("RGB", (cols * slot, rows * slot), "#172d37")
    draw = ImageDraw.Draw(out)
    for i, name in enumerate(names):
        im = Image.open(ROOT / f"{name}.png").convert("RGBA")
        large = im.resize((64, 64), Image.Resampling.NEAREST)
        x = (i % cols) * slot + 16
        y = (i // cols) * slot + 4
        out.paste(large, (x, y), large)
        draw.text((x - 10, y + 67), name.replace("crop_", "").replace("tile_", ""), fill="#eee7c8")
    out.save(ROOT / "preview.png", optimize=True)


if __name__ == "__main__":
    terrain()
    crop_sprites()
    pet_sprites()
    icons()
    preview()
    print("Generated", len(list(ROOT.glob("*.png"))), "original PNG assets in", ROOT)
