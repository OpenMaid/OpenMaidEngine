"""Tests for tools/asset_recipe.py: the recipe's checks, which need no game and no Pillow, and the picture steps, which
need Pillow and are skipped without it."""
from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import asset_recipe as recipe  # noqa: E402


class RecipeChecks(unittest.TestCase):
    def test_a_recipe_names_its_format_and_both_games(self) -> None:
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "recipe.toml"
            path.write_text('recipe = 1\nfrom = "himegari"\ntarget = "kamidori"\n', encoding="utf-8")
            self.assertEqual("kamidori", recipe.load_recipe(path)["target"])
            path.write_text('recipe = 2\nfrom = "himegari"\ntarget = "kamidori"\n', encoding="utf-8")
            with self.assertRaisesRegex(recipe.RecipeError, "recipe = 1"):
                recipe.load_recipe(path)
            path.write_text('recipe = 1\nfrom = "himegari"\n', encoding="utf-8")
            with self.assertRaisesRegex(recipe.RecipeError, "target names a game"):
                recipe.load_recipe(path)

    def test_a_name_the_target_has_would_override_it_and_is_refused(self) -> None:
        made = {"target": "kamidori", "file": [{"name": "SYL0629.OGG"}],
                "picture": [{"name": "CS053AZA.AGF", "from": "CS005ZA.AGF"}]}
        self.assertEqual(["SYL0629.OGG", "CS053AZA.AGF"], recipe.check_names(made, {"CS012AZA.AGF"}))
        with self.assertRaisesRegex(recipe.RecipeError, "would override it"):
            recipe.check_names(made, {"CS053AZA.AGF"})

    def test_names_are_new_ascii_basenames_made_once_and_pictures_are_agf(self) -> None:
        def check(**entries):
            return recipe.check_names({"target": "kamidori", **entries}, set())
        with self.assertRaisesRegex(recipe.RecipeError, "made twice"):
            check(file=[{"name": "A.OGG"}, {"name": "B.OGG", "as": "a.ogg"}])
        with self.assertRaisesRegex(recipe.RecipeError, "ASCII basename"):
            check(file=[{"name": "$3$A.OGG"}])
        with self.assertRaisesRegex(recipe.RecipeError, "as an AGF"):
            check(picture=[{"name": "A.PNG", "from": "B.AGF"}])

    def test_an_anchor_places_on_the_canvas(self) -> None:
        self.assertEqual((0, 116), recipe.anchored((300, 460), (300, 576), "bottom"))
        self.assertEqual((32, 0), recipe.anchored((92, 54), (124, 54), "right"))
        self.assertEqual((0, 0), recipe.anchored((425, 576), (420, 576), "bottom-left"))
        self.assertEqual((-2, 1), recipe.anchored((10, 10), (6, 12), "center"))
        with self.assertRaisesRegex(recipe.RecipeError, "no middle"):
            recipe.anchored((1, 1), (2, 2), "middle")


@unittest.skipIf(recipe.Image is None, "the picture steps need Pillow")
class PictureSteps(unittest.TestCase):
    def picture(self, width: int, height: int, colour=(10, 20, 30, 255)):
        return recipe.Image.new("RGBA", (width, height), colour)

    def test_a_key_colour_becomes_transparent(self) -> None:
        image = self.picture(2, 1, (0, 255, 0, 255))
        image.putpixel((1, 0), (1, 2, 3, 255))
        keyed = recipe.apply(image, {"key": "00ff00"}, "test")
        self.assertEqual((0, 0, 0, 0), keyed.getpixel((0, 0)))
        self.assertEqual((1, 2, 3, 255), keyed.getpixel((1, 0)))

    def test_a_crop_past_the_edge_is_transparent_and_a_canvas_places_by_its_anchor(self) -> None:
        cropped = recipe.apply(self.picture(4, 4), {"crop": [-2, 0, 4, 4]}, "test")
        self.assertEqual((4, 4), cropped.size)
        self.assertEqual(0, cropped.getpixel((1, 0))[3])
        self.assertEqual(255, cropped.getpixel((2, 0))[3])
        placed = recipe.apply(self.picture(2, 2), {"canvas": [4, 6], "anchor": "bottom-right"}, "test")
        self.assertEqual(255, placed.getpixel((3, 5))[3])
        self.assertEqual(0, placed.getpixel((1, 3))[3])

    def test_scaling_keeps_the_aspect_and_cuts_clear_the_corners(self) -> None:
        self.assertEqual((150, 230), recipe.apply(self.picture(300, 460), {"height": 230}, "test").size)
        self.assertEqual((128, 64), recipe.apply(self.picture(100, 50), {"scale": 1.28}, "test").size)
        cut = recipe.apply(self.picture(20, 20), {"cut": [6, 0, 6, 0]}, "test")
        self.assertEqual(0, cut.getpixel((0, 0))[3])
        self.assertEqual(255, cut.getpixel((19, 0))[3])
        self.assertEqual(0, cut.getpixel((19, 19))[3])

    def test_a_fade_ramps_the_alpha_from_its_edge(self) -> None:
        faded = recipe.apply(self.picture(10, 1), {"fade": "left", "length": 4}, "test")
        alphas = [faded.getpixel((x, 0))[3] for x in range(6)]
        self.assertEqual(sorted(alphas), alphas)
        self.assertLess(alphas[0], 255)
        self.assertEqual(255, alphas[5])

    def test_an_unknown_step_is_refused(self) -> None:
        with self.assertRaisesRegex(recipe.RecipeError, "not blur"):
            recipe.apply(self.picture(1, 1), {"blur": 2}, "test")


if __name__ == "__main__":
    unittest.main()
