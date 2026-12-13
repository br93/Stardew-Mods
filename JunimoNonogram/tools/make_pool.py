#!/usr/bin/env python3
"""Makes assets/puzzles.json from the scan-result.json which the nonogram_scan command writes.

Usage: python3 tools/make_pool.py path/to/scan-result.json [assets/puzzles.json]

The pool has only where each sprite is (never pixels). Each entry gets a Level from 1 to 6 for the Progress Mode, or 0 when
it is only for Free Play. The bands and the exclusions are the ones decided with the author of the mod.
"""
import json
import sys

# the biggest side of the picture, per level
BANDS = [(1, 6, 8), (2, 9, 11), (3, 12, 13), (4, 14, 15), (5, 16, 20), (6, 21, 25)]
MIN_SMALL_SIDE = 5  # for the Progress Mode: no thin shapes like 7 x 1
# item types left out of the Progress Mode (they stay in Free Play): shirts, pants, boots, wallpapers, floors
NOT_FOR_PROGRESS = ("(S)", "(P)", "(B)", "(WP)", "(FL)")
KEEP = ["Source", "Name", "Texture", "SheetX", "SheetY", "SheetWidth", "SheetHeight", "CutX", "CutY", "Width", "Height", "FillPercent", "ClueCount"]


def level_of(entry):
    if entry["Source"].startswith(NOT_FOR_PROGRESS):
        return 0
    if min(entry["Width"], entry["Height"]) < MIN_SMALL_SIDE:
        return 0
    side = max(entry["Width"], entry["Height"])
    for level, low, high in BANDS:
        if low <= side <= high:
            return level
    return 0


def main():
    source = sys.argv[1]
    target = sys.argv[2] if len(sys.argv) > 2 else "assets/puzzles.json"
    scan = json.load(open(source))
    entries = []
    for e in scan["Entries"]:
        item = {k: e[k] for k in KEEP}
        item["Level"] = level_of(e)
        entries.append(item)
    entries.sort(key=lambda i: (i["Level"], i["ClueCount"], i["Source"]))
    json.dump({"Version": 1, "GameVersion": scan.get("GameVersion", ""), "Entries": entries}, open(target, "w"), indent=0, separators=(",", ":"))
    counts = {}
    for i in entries:
        counts[i["Level"]] = counts.get(i["Level"], 0) + 1
    print("entries:", len(entries), "per level (0 = Free Play only):", dict(sorted(counts.items())))


main()
