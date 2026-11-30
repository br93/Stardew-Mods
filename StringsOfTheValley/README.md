# Strings of the Valley

A Stardew Valley mod: repair your harp with a new special power, play three original songs, and unlock
Abigail's duet.

## Status

Version 0.1.0 was built with the .NET 6 SDK and tested in game on Linux by the author (Stardew Valley 1.6.15,
SMAPI 4.5.2). The tests reported passed; see `TESTING.md` for what was covered. This doesn't cover other
systems or every setup.

Back up your saves before installing.

## Features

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
- The **.NET 6 SDK**. If `build.sh` doesn't find it, it asks before downloading and installing it (see below). That
  needs `curl` or `wget`. Microsoft no longer supports .NET 6; it's used because the project targets it.
- Internet access for the first build (and to install .NET, if needed), to download the
  [build package](https://smapi.io/package) (`Pathoschild.Stardew.ModBuildConfig` 4.4.0) from NuGet.

Content Patcher isn't required.

## Build and install

In this folder, in a terminal:

```sh
bash build.sh
```

The script asks before each important action. Answer `y` or `n`; pressing Enter repeats the question. There's no
option to answer yes automatically, and it doesn't run without a terminal. Ctrl+C or Ctrl+D stops it.

1. **Game folder.** It looks for the game by itself (usual Steam and GOG folders and extra Steam libraries; if it
   isn't there, it searches your home folder, `/mnt`, `/media` and `/run/media`). It doesn't ask before searching,
   but says what it's doing. It asks you to confirm the folder it found. If you say no, or nothing is found, it
   asks which folder to use: choose a listed one, type a path, or `q` to cancel.
2. **.NET.** If there's no .NET 6 SDK, one question covers downloading and installing it. It uses Microsoft's
   [dotnet-install script](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script) over HTTPS
   (its signature isn't checked), installs into `~/.dotnet` for your user only, and doesn't use `sudo` or edit
   your shell profile. It doesn't install system libraries which .NET may need. If you have a newer SDK, you
   choose: install 6, try the newer one (untested), or cancel. If .NET 6 is already in `~/.dotnet`, it's used.
3. **Compile.** One question covers compiling and writing `build.log` (replacing the old one). Compiling
   downloads missing NuGet packages and creates `bin` and `obj`. Nothing goes into `Mods` yet.
4. **Install.** It asks before building again and copying the mod into `Mods`.
5. **Existing mod.** If `Mods/StringsOfTheValley` already exists, it asks once more before overwriting. No backup
   is made.

The script also turns off .NET usage data (`DOTNET_CLI_TELEMETRY_OPTOUT=1`) for the commands it runs.

| Command | What it does |
|---|---|
| `bash build.sh --check` | Only builds. Nothing is copied to `Mods`. |
| `bash build.sh --game-path "/path/to/game"` | Optional: suggests this folder (still asks to confirm it). |
| `bash build.sh --no-dotnet-install` | Never offers to download or install .NET. |
| `bash build.sh --help` | Shows the options. |

Detection through extra Steam libraries is untested. To remove an SDK installed by the script, delete
the files it added in `~/.dotnet` (delete the whole folder only if you don't use it for anything else).

With the .NET 6 SDK, the build shows warning `CS9057`: the analyzer in the build package needs a newer compiler,
so its extra code checks aren't expected to run. The mod built and loaded with this warning.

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

- A lost harp isn't replaced. Losing it wasn't possible in the ways tested (see `TESTING.md`), which may not
  cover every shop or action.
- While you hold an extra copy of the book, the action button is blocked.
- Tested single-player only. Multiplayer and split-screen are untested.
- Windows, macOS, Steam Deck and Android are untested. `build.sh` is meant for Linux.
- Compatibility was only checked with the mods the author tried for Abigail's event. Other mods, especially ones
  which change the Bookseller, music or books, may conflict.
- All in-game text is in English.

## Credits

- Author: br93.
- The item, book and power art and the three songs were made for this mod: the art is drawn and the audio is
  synthesized by scripts, without game files or third-party assets.
- The harp-playing animation uses frames and the "dwop" sound from the installed game at runtime; no game
  files are included. Stardew Valley is by ConcernedApe.
- Built for SMAPI, with its build package, by Pathoschild.
