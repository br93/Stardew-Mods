# Strings of the Valley

A Stardew Valley mod: repair your harp with a new special power, play three original songs, and unlock
Abigail's duet.

## Features (intended)

- A Broken Harp is added to your inventory, once, and a letter from Joja arrives in your mailbox. This also
  works with existing saves. If your inventory is full, free a slot (the notice is only in the SMAPI console).
- The Bookseller sells *The Art of Harp Mending* for 5,000g until you read it. Reading it gives the
  **Harp Mender** power, shown in the Powers tab. The mod relies on the game's own book reading for this.
- Hold the harp and press the **use tool** button (left-click on PC). With the power, the first use repairs
  the harp and starts a song. Use it again to stop. The song also stops when it ends, or if you change items,
  open a menu, take damage or leave the area.
- Three original songs, picked at random without repeating the previous one.
- Abigail's 4-heart mountain event also needs the Repaired Harp in your inventory. Saves which already saw it
  aren't changed.
- Once you have the power, an extra copy of the book can't be read: while you hold it, the action button is
  blocked, including for chests, doors and villagers. Select another item to interact.

## Requirements

To play:

- Stardew Valley 1.6 on Linux.
- [SMAPI](https://smapi.io) 4.0.0 or later, as set in `manifest.json` (NOT VERIFIED as the real minimum).

To build:

- The game and SMAPI installed.
- The **.NET SDK 6 or later** (the SDK, not only the runtime). The project targets .NET 6.
- Internet access for the first build, to download the
  [build package](https://smapi.io/package) (`Pathoschild.Stardew.ModBuildConfig` 4.4.0) from NuGet.

Content Patcher isn't required.

## Build and install

In this folder:

```sh
./build.sh
```

**This builds the mod and copies it into the game's `Mods` folder.** It overwrites this mod's files there.
The script doesn't install software, use `sudo`, or delete other mods or saves.

| Command | What it does |
|---|---|
| `./build.sh --check` | Only builds. Nothing is copied to `Mods`. |
| `./build.sh --game-path "/path/to/Stardew Valley"` | Uses this game folder, and checks the installed files after the build. |
| `GAME_PATH="/path/to/Stardew Valley" ./build.sh` | The same, with an environment variable. |
| `./build.sh --help` | Shows the options. |

Without a game path, the build package detects the game folder, and the script doesn't check the installed
files. To check them, give the path. If you get "permission denied", run `bash build.sh`.

If the build fails, the full output is in `build.log`. It may contain paths with your user name, so review it
before sharing it.

After installing, start the game through SMAPI, check the SMAPI log for errors, and follow `TESTING.md`.

## Configuration

There are no settings.

## Uninstall

Remove the `StringsOfTheValley` folder from `Mods`. NOT VERIFIED: what happens to the mod's items in a save
after removing it (they'll probably become "Error Item"), or to the letter, power and event requirement.
Keep a backup of the save from before you installed the mod.

## Known limitations and risks

- Nothing has been tested in game. In particular: whether the game reads the new book like a vanilla one
  (it could use up the book without giving the power), whether reading it gives XP or shows another message,
  and whether movement, animation and music are restored after playing. If your character stays stuck, close
  the game without saving.
- The farmer animation uses the game's own frames from Abigail's event. NOT VERIFIED: whether a harp is
  visible in them.
- The harps are set so they can't be trashed, shipped or gifted. This doesn't block selling them to a shop,
  and dropping them hasn't been checked. A lost harp isn't replaced.
- The songs were made as loops but play once, so you may hear leftovers at the start or a sudden ending.
- Single-player only was considered. Multiplayer and split-screen are untested.
- Windows, macOS, Steam Deck and Android are untested. `build.sh` is meant for Linux, and doesn't search for
  Flatpak installations (pass the game path if needed).
- Compatibility with other mods is untested, especially mods which change the Bookseller, music, books or
  Abigail's events.
- All in-game text is in English.

## Credits

- Author: br93.
- The item, book and power art and the three songs were made for this mod: the art is drawn and the audio is
  synthesized by scripts, without game files or third-party assets.
- The harp-playing animation uses frames and the "dwop" sound from the installed game at runtime; no game
  files are included. Stardew Valley is by ConcernedApe.
- Built for SMAPI, with its build package, by Pathoschild.
