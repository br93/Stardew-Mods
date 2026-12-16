"""Makes assets/puzzles.json from the scan-result.json which the nonogram_scan command writes.

Usage: python3 tools/make_pool.py path/to/scan-result.json [assets/puzzles.json]

The pool has only where each sprite is (never pixels). What is left out: puzzles made from the silhouette (long solid runs, dull)
and clothes, wallpapers and floors. Thin shapes (a side shorter than 5 cells) are left out too. Each remaining puzzle gets a Level from 1 to 6, by its difficulty. Difficulty = the numbers in all the clues + the cells / 8, so it grows with
both the gaps in the lines and the size of the grid. The cuts were decided with the author of the mod.
"""
import json
import sys

# a puzzle is in level N when its difficulty is below CUTS[N-1] (and not below the cut before it); the last level has no top
CUTS = [36, 48, 60, 74, 95]
MIN_SMALL_SIDE = 5  # no thin shapes
# left out of the game: clothes, wallpapers and floors
NOT_USED = ("(S)", "(P)", "(B)", "(WP)", "(FL)")
SILHOUETTE = 0
KEEP = ["Source", "Name", "Texture", "SheetX", "SheetY", "SheetWidth", "SheetHeight", "CutX", "CutY", "Width", "Height", "FillPercent", "ClueCount", "Mode", "Threshold"]


def difficulty(entry):
    return entry["ClueCount"] + entry["Width"] * entry["Height"] / 8


def level_of(entry):
    if min(entry["Width"], entry["Height"]) < MIN_SMALL_SIDE:
        return 0
    score = difficulty(entry)
    for level, cut in enumerate(CUTS, start=1):
        if score < cut:
            return level
    return len(CUTS) + 1


def main():
    source = sys.argv[1]
    target = sys.argv[2] if len(sys.argv) > 2 else "assets/puzzles.json"
    scan = json.load(open(source))
    entries = []
    left_out = {"silhouette": 0, "clothes and floors": 0, "thin": 0}
    for e in scan["Entries"]:
        if e.get("Mode", 0) == SILHOUETTE:
            left_out["silhouette"] += 1
            continue
        if e["Source"].startswith(NOT_USED):
            left_out["clothes and floors"] += 1
            continue
        level = level_of(e)
        if level == 0:
            left_out["thin"] += 1
            continue
        item = {k: e.get(k, 0) for k in KEEP}
        item["Level"] = level
        entries.append(item)
    entries.sort(key=lambda i: (i["Level"], difficulty(i), i["Source"]))
    json.dump({"Version": 1, "GameVersion": scan.get("GameVersion", ""), "Entries": entries}, open(target, "w"), indent=0, separators=(",", ":"))
    counts = {}
    for i in entries:
        counts[i["Level"]] = counts.get(i["Level"], 0) + 1
    print("entries:", len(entries), "per level:", dict(sorted(counts.items())), "left out:", left_out)


main()
