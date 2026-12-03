"""Build a package's assets from another installed game, by a recipe.

A crossover mod (a character of one game brought into another) needs the source game's pictures and voices, which
the project never ships. A recipe says how to make them instead: which files to copy byte for byte, and which
pictures to convert, step by step, into the target game's sizes and styles. Anyone with both games installed runs
the recipe and gets the package's ``assets/``; the recipe is what is shared.

    py -3.11 -X utf8 tools/asset_recipe.py <recipe.toml> [--output DIR] [--keep-png DIR]

The output defaults to ``assets/`` beside the recipe. The recipe's format (``recipe = 1``):

    recipe = 1
    from = "himegari"          # the game the assets come from: its install and build/games/<game>/asset-index.json
    target = "kamidori"        # the game the package is for: a new name must not be one of its assets

    [[file]]                   # copied byte for byte
    name = "SYL0629.OGG"       # the source's name; ``as = "NEW.OGG"`` renames it

    [[picture]]                # decoded, converted and written as an AGF
    name = "CS053AZA.AGF"      # the package's name
    from = "CS005ZA.AGF"       # the source's picture
    steps = [ { canvas = [300, 576], anchor = "bottom" } ]

Each step is an inline table whose first key names it:

- ``key = "00ff00"``: pixels of that colour become transparent (the source's colour-keyed sprites).
- ``crop = [x, y, w, h]``: a region; what lies outside the picture is transparent.
- ``scale = F``, ``width = N``, ``height = N``, ``resize = [w, h]``: resample (Lanczos); the first three keep the aspect.
- ``canvas = [w, h]``, with ``anchor`` (``center`` by default; ``top``, ``bottom``, ``left``, ``right`` or a pair such as
  ``bottom-left``) and ``offset = [dx, dy]``: place the picture on a transparent canvas, cut to it.
- ``fade = "left"`` (or another edge), with ``length = N``: an alpha ramp from that edge.
- ``cut = [top_left, top_right, bottom_right, bottom_left]``: diagonal corner cuts of that many pixels.
- ``mirror = true``: flip left to right.
- ``plate = "TEXT"``: a name plate as Kamidori's ``CA_AA`` pictures have: a translucent banner (``banner = [x, y, w, h]``,
  ``colour = [r, g, b, a]``) under the name in white, right-aligned (``font``, a font file of the system's fonts folder,
  and ``size``).
- ``panel = [x, y, w, h]``: a framed panel as Kamidori's ``CA_AB`` pictures have; the picture shows above the panel's
  top and inside it, and nowhere else below its top.

Pictures are decoded and encoded by the engine (``Ome.Cli picture``), so the tool needs the engine built in Release;
Pillow does the steps.
"""
from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
import tempfile
import tomllib
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import paths  # noqa: E402

try:
    from PIL import Image, ImageChops, ImageDraw, ImageFont
except ImportError:  # pragma: no cover - reported when run
    Image = None

OME_CLI = ["dotnet", "run", "--project", "engine/Ome.Cli/Ome.Cli.csproj", "--no-build", "-c", "Release", "--"]
STEPS = ("key", "crop", "scale", "width", "height", "resize", "canvas", "fade", "cut", "mirror", "plate", "panel")


class RecipeError(Exception):
    pass


def asset_index(game: str) -> dict[str, dict]:
    """The game's base catalog by upper-case name: archive, offset and size of each record."""
    context = paths.ToolContext.resolve(profile_id=game)
    index_path = context.game_build / "asset-index.json"
    if not index_path.exists():
        raise RecipeError(f"no asset index for {game} at {index_path}: run tools/parse_sys4ini.py --game {game}")
    index = json.loads(index_path.read_text(encoding="utf-8"))
    return {entry["name"].upper(): entry for entry in index["files"]}


def read_asset(game: str, entry: dict) -> bytes:
    archive = paths.ToolContext.resolve(profile_id=game).game_root / entry["archive"]
    with archive.open("rb") as stream:
        stream.seek(entry["offset"])
        data = stream.read(entry["size"])
    if len(data) != entry["size"]:
        raise RecipeError(f"{entry['name']}: {archive} ends before the record does")
    return data


def run_cli(arguments: list[str]) -> None:
    result = subprocess.run(OME_CLI + arguments, cwd=paths.REPO, capture_output=True, text=True, encoding="utf-8")
    if result.returncode != 0:
        raise RecipeError(f"Ome.Cli {arguments[0]} failed:\n{result.stdout}{result.stderr}")


# ---------------------------------------------------------------------------------------------------------- steps

def anchored(size: tuple[int, int], canvas: tuple[int, int], anchor: str) -> tuple[int, int]:
    parts = set(anchor.split("-"))
    unknown = parts - {"center", "top", "bottom", "left", "right"}
    if unknown:
        raise RecipeError(f"anchor {anchor}: no {', '.join(sorted(unknown))}")
    x = 0 if "left" in parts else canvas[0] - size[0] if "right" in parts else (canvas[0] - size[0]) // 2
    y = 0 if "top" in parts else canvas[1] - size[1] if "bottom" in parts else (canvas[1] - size[1]) // 2
    return x, y


def on_canvas(image, width: int, height: int, x: int, y: int):
    """The picture placed with its top-left corner at (x, y) on a transparent canvas, cut to the canvas."""
    canvas = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    left, top = max(0, -x), max(0, -y)
    if left < image.width and top < image.height:
        canvas.paste(image.crop((left, top, image.width, image.height)), (max(0, x), max(0, y)))
    return canvas


def resample(image, width: int, height: int):
    # Premultiply so the transparent pixels' colours do not bleed into the edges.
    premultiplied = image.convert("RGBa").resize((max(1, width), max(1, height)), Image.LANCZOS)
    return premultiplied.convert("RGBA")


def font_file(name: str) -> str:
    folder = Path(os.environ.get("WINDIR", "C:/Windows")) / "Fonts"
    candidate = Path(name) if Path(name).is_absolute() else folder / name
    if not candidate.exists():
        raise RecipeError(f"no font {candidate}")
    return str(candidate)


def plate(image, step: dict):
    """Kamidori's name plate (CA_AA): a translucent dark-brown banner with rounded ends under a name in white,
    right-aligned, with a dark edge so it reads over the face."""
    x, y, w, h = step.get("banner", [1, 36, image.width - 1, 14])
    colour = tuple(step.get("colour", [74, 31, 1, 128]))
    banner = Image.new("RGBA", image.size, (0, 0, 0, 0))
    ImageDraw.Draw(banner).rounded_rectangle((x, y, x + w - 1, y + h - 1), radius=h // 2, fill=colour)
    out = Image.alpha_composite(image, banner)
    font = ImageFont.truetype(font_file(step.get("font", "meiryob.ttc")), step.get("size", 13))
    text = step["plate"]
    draw = ImageDraw.Draw(out)
    left, top, right, bottom = draw.textbbox((0, 0), text, font=font)
    tx = x + w - step.get("margin", 4) - right
    ty = y + (h - (bottom - top)) // 2 - top + step.get("raise", 0)
    draw.text((tx, ty), text, font=font, fill=(255, 255, 255, 255), stroke_width=1, stroke_fill=(40, 20, 5, 255))
    return out


def panel(image, step: dict):
    """Kamidori's framed bust (CA_AB): a gold-brown panel with a dark and light border and cut corners; the picture
    shows above the panel's top and inside the panel, and nowhere else."""
    x, y, w, h = step["panel"]
    cut = step.get("corner", 6)
    outline = [(x + cut, y), (x + w - 1 - cut, y), (x + w - 1, y + cut), (x + w - 1, y + h - 1 - cut),
               (x + w - 1 - cut, y + h - 1), (x + cut, y + h - 1), (x, y + h - 1 - cut), (x, y + cut)]

    def inset(points, d):
        cx, cy = x + w / 2, y + h / 2
        return [(px + (d if px < cx else -d), py + (d if py < cy else -d)) for px, py in points]

    out = Image.new("RGBA", image.size, (0, 0, 0, 0))
    fill = Image.new("RGBA", image.size, (0, 0, 0, 0))
    top_colour, bottom_colour = step.get("top_colour", [176, 132, 60]), step.get("bottom_colour", [104, 70, 26])
    fill_draw = ImageDraw.Draw(fill)
    for row in range(h):
        t = row / max(1, h - 1)
        colour = tuple(round(a + (b - a) * t) for a, b in zip(top_colour, bottom_colour))
        fill_draw.line((x, y + row, x + w - 1, y + row), fill=(*colour, 255))
    bands = Image.new("RGBA", image.size, (0, 0, 0, 0))
    for k in range(-h, w, 24):   # faint diagonal bands, the panel's texture
        ImageDraw.Draw(bands).line((x + k, y + h, x + k + h, y), fill=(255, 236, 180, 18), width=8)
    fill.alpha_composite(bands)
    mask = Image.new("L", image.size, 0)
    ImageDraw.Draw(mask).polygon(outline, fill=255)
    out.paste(fill, (0, 0), mask)

    shown = Image.new("L", image.size, 0)
    shown_draw = ImageDraw.Draw(shown)
    shown_draw.rectangle((0, 0, image.width, y + cut), fill=255)
    shown_draw.polygon(inset(outline, 3), fill=255)
    picture = image.copy()
    picture.putalpha(Image.composite(image.getchannel("A"), Image.new("L", image.size, 0), shown))
    out.alpha_composite(picture)

    border = ImageDraw.Draw(out)
    border.polygon(outline, outline=(20, 14, 10, 255))
    border.polygon(inset(outline, 1), outline=(232, 224, 200, 255))
    border.polygon(inset(outline, 2), outline=(20, 14, 10, 255))
    return out


def apply(image, step: dict, where: str):
    kind = next(iter(step), None)
    if kind not in STEPS:
        raise RecipeError(f"{where}: a step starts with one of {', '.join(STEPS)}, not {kind}")
    if kind == "key":
        rgb = tuple(int(step["key"][i:i + 2], 16) for i in (0, 2, 4))
        pixels = image.load()
        for py in range(image.height):
            for px in range(image.width):
                if pixels[px, py][:3] == rgb:
                    pixels[px, py] = (0, 0, 0, 0)
        return image
    if kind == "crop":
        x, y, w, h = step["crop"]
        return on_canvas(image, w, h, -x, -y)
    if kind == "scale":
        return resample(image, round(image.width * step["scale"]), round(image.height * step["scale"]))
    if kind == "width":
        return resample(image, step["width"], round(image.height * step["width"] / image.width))
    if kind == "height":
        return resample(image, round(image.width * step["height"] / image.height), step["height"])
    if kind == "resize":
        return resample(image, *step["resize"])
    if kind == "canvas":
        width, height = step["canvas"]
        x, y = anchored(image.size, (width, height), step.get("anchor", "center"))
        dx, dy = step.get("offset", [0, 0])
        return on_canvas(image, width, height, x + dx, y + dy)
    if kind == "fade":
        length, edge = step.get("length", 12), step["fade"]
        alpha = image.getchannel("A")
        ramp = Image.new("L", image.size, 255)
        ramp_draw = ImageDraw.Draw(ramp)
        for k in range(length):
            value = round(255 * (k + 1) / (length + 1))
            if edge == "left":
                ramp_draw.line((k, 0, k, image.height), fill=value)
            elif edge == "right":
                ramp_draw.line((image.width - 1 - k, 0, image.width - 1 - k, image.height), fill=value)
            elif edge == "top":
                ramp_draw.line((0, k, image.width, k), fill=value)
            elif edge == "bottom":
                ramp_draw.line((0, image.height - 1 - k, image.width, image.height - 1 - k), fill=value)
            else:
                raise RecipeError(f"{where}: fade from left, right, top or bottom, not {edge}")
        image.putalpha(ImageChops.multiply(alpha, ramp))
        return image
    if kind == "cut":
        tl, tr, br, bl = step["cut"]
        w, h = image.size
        mask = ImageDraw.Draw(image)
        for corner in ([(0, 0), (tl, 0), (0, tl)] if tl else None,
                       [(w, 0), (w - tr, 0), (w, tr)] if tr else None,
                       [(w, h), (w - br, h), (w, h - br)] if br else None,
                       [(0, h), (bl, h), (0, h - bl)] if bl else None):
            if corner:
                mask.polygon(corner, fill=(0, 0, 0, 0))
        return image
    if kind == "mirror":
        return image.transpose(Image.FLIP_LEFT_RIGHT) if step["mirror"] else image
    if kind == "plate":
        return plate(image, step)
    return panel(image, step)


# ---------------------------------------------------------------------------------------------------------- recipe

def load_recipe(path: Path) -> dict:
    recipe = tomllib.loads(path.read_text(encoding="utf-8"))
    if recipe.get("recipe") != 1:
        raise RecipeError(f"{path}: a recipe starts with recipe = 1")
    for key in ("from", "target"):
        if not isinstance(recipe.get(key), str):
            raise RecipeError(f"{path}: {key} names a game")
    return recipe


def check_names(recipe: dict, target_names: set[str]) -> list[str]:
    names = []
    for entry in recipe.get("file", []):
        names.append(entry.get("as", entry["name"]))
    for entry in recipe.get("picture", []):
        if not entry["name"].upper().endswith(".AGF"):
            raise RecipeError(f"{entry['name']}: a picture is written as an AGF")
        names.append(entry["name"])
    seen = set()
    for name in names:
        upper = name.upper()
        if upper in seen:
            raise RecipeError(f"{name} is made twice")
        seen.add(upper)
        if upper in target_names:
            raise RecipeError(f"{name} is one of {recipe['target']}'s assets: the package would override it")
        if name.startswith("$") or not name.isascii() or "/" in name or "\\" in name:
            raise RecipeError(f"{name}: an asset name is an ASCII basename")
    return names


def check_manifest(recipe_path: Path, names: list[str]) -> None:
    manifest = recipe_path.parent / "manifest.toml"
    if not manifest.exists():
        return
    listed = {name.upper() for name in tomllib.loads(manifest.read_text(encoding="utf-8")).get("assets", {}).get("names", [])}
    missing = [name for name in names if name.upper() not in listed]
    if missing:
        print(f"asset_recipe: warning: manifest.toml's [assets].names lacks {', '.join(missing)}", file=sys.stderr)


def build(recipe_path: Path, output: Path, keep_png: Path | None) -> int:
    if Image is None:
        raise RecipeError("the steps need Pillow: py -3.11 -m pip install pillow")
    recipe = load_recipe(recipe_path)
    source, target = recipe["from"], recipe["target"]
    source_index = asset_index(source)
    names = check_names(recipe, set(asset_index(target)))
    output.mkdir(parents=True, exist_ok=True)

    for entry in recipe.get("file", []):
        record = source_index.get(entry["name"].upper())
        if record is None:
            raise RecipeError(f"{source} has no {entry['name']}")
        (output / entry.get("as", entry["name"])).write_bytes(read_asset(source, record))
    copied = len(recipe.get("file", []))

    pictures = recipe.get("picture", [])
    if pictures:
        for entry in pictures:
            if entry["from"].upper() not in source_index:
                raise RecipeError(f"{source} has no {entry['from']}")
        with tempfile.TemporaryDirectory(prefix="asset-recipe-") as scratch:
            decoded, converted = Path(scratch) / "decoded", Path(keep_png) if keep_png else Path(scratch) / "converted"
            converted.mkdir(parents=True, exist_ok=True)
            sources = sorted({entry["from"] for entry in pictures})
            run_cli(["picture", "--game", source, *sources, "--output-dir", str(decoded)])
            written = []
            for entry in pictures:
                image = Image.open(decoded / (Path(entry["from"]).stem + ".png")).convert("RGBA")
                for number, step in enumerate(entry.get("steps", []), 1):
                    image = apply(image, step, f"{entry['name']} step {number}")
                png = converted / (Path(entry["name"]).stem + ".png")
                image.save(png)
                written.append(str(png))
            run_cli(["picture", "--encode", *written, "--output-dir", str(output)])

    check_manifest(recipe_path, names)
    print(f"asset_recipe: {copied} copied and {len(pictures)} pictures converted from {source} into {output}")
    return 0


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("recipe", type=Path)
    parser.add_argument("--output", type=Path, help="where the assets go (default: assets/ beside the recipe)")
    parser.add_argument("--keep-png", type=Path, help="also keep each converted picture as a PNG in this folder")
    args = parser.parse_args(argv)
    try:
        return build(args.recipe, args.output or args.recipe.parent / "assets", args.keep_png)
    except (RecipeError, KeyError, ValueError, OSError) as error:
        print(f"asset_recipe: error: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
