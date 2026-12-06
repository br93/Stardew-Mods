# Moonlit Confections

A Stardew Valley mod about chocolate: a mysterious ghost notices your Sweet Gem Berries and invites you to turn
them into extraordinary chocolates. Inspired by the upcoming game Haunted Chocolatier, with its own names, art
and story.

This is an early version. Only the first step exists so far; the design of the full mod is planned feature by
feature.

## Status

Version 0.1.0 was built with the .NET 6 SDK and tested in game on Linux by the author (Stardew Valley 1.6.15,
SMAPI 4.5.2). See `TESTING.md` for what was covered. This doesn't cover other systems or every setup.

Back up your saves before installing.

## Features

- **The ghost's invitation.** The first time you harvest a Sweet Gem Berry after installing the mod, a letter
  from an unknown ghost, *A Sweet Invitation*, arrives in your mailbox the next morning. It comes once, on its
  own night-toned stationery.
  - Only your own harvests count, on the farm or in other places where you can plant. Garden pots are meant to work
    too, but weren't tested. Buying or receiving a berry doesn't, nor does a harvest by Junimos or a berry you already had.
  - The letter is only an invitation for now.
- **Gem Cocoa.** The base ingredient of the chocolates: an orange cocoa pod with a violet stripe, worth 500g and
  not edible. There's no way to make it yet, so it can only be added with a console command (see `TESTING.md`).
- **Tier I chocolates.** Four chocolates, for now only obtainable with console commands (see `TESTING.md`). They
  are Artisan Goods, so the Artisan profession raises their price:
  - **Moonlit Bar:** restores 120 energy and 54 health. Sells for 780g.
  - **Phantom Truffle:** +1 speed for 5 minutes and 30 energy. Sells for 813g.
  - **Honey Wisp:** +2 luck for 6 minutes and 30 energy. Sells for 780g.
  - **Midnight Heart:** can't be eaten, it's meant as a gift. Sells for 780g.
- **Third letter, "A Proper Workshop".** The morning after the first Gem Cocoa reaches your backpack (once you
  have read the second letter), the ghost writes again, on the same paper. The letter is short and mysterious: it
  only hints at what comes next and tells you to seek the pig in the fez and spectacles. It doesn't give anything yet.
- **Traveling Cart.** After you have read the third letter, the cart sells two things, at the top of its list: the
  Chocolatier Table recipe for 2,000g and the ready table for 6,000g. Each is a separate offer, sold once: the recipe
  stops showing when you know it, and the table when you buy it. They show on every visit until then.
- **Spirit Roaster.** An iron cauldron with a violet flame. Put in 1 Sweet Gem Berry and it makes 5 Gem Cocoa in
  two days. It works indoors and outdoors, takes one berry at a time and ignores anything else. The berry's
  quality doesn't matter.
  - It's crafted from 10 Hardwood, 5 Iron Bar, 5 Coal and 1 Refined Quartz.
- **Chocolatier Table.** A lilac stone pedestal with a chocolate bar carved on its front, where the chocolates will be
  made. It can be placed indoors and outdoors. For now it can be crafted, placed and used for Quick Craft (the shop and the minigame come later), and its
  second sprite, with a floating chocolate truffle, is prepared for when a chocolate is ready.
  - Using it opens the chocolate menu: a grid of icons and, for the selected chocolate, its description,
    ingredients (what you carry in your backpack, in red when missing) and effect. The four Tier I chocolates are
    listed under "Tier I", followed by the "?" slots of the recipes not discovered yet, in rows for Tier II, Tier III
    and Tier IV. It works with mouse, keyboard and gamepad.
    **Quick Craft** makes one chocolate at a time: it takes the ingredients from your backpack and 20 in-game minutes,
    plays a reward sound; the game shows its usual "+1" item message when the chocolate arrives. Tier I chocolates always come out with normal
    quality. From Tier II on, the quality is random (proposed chances: 85% normal, 12% silver, 3% gold) and a lucky
    day improves them a little. If your backpack is full, the chocolate drops at your feet. The table refuses
    when the 20 minutes would reach 2 a.m. and when something is missing, and it spends nothing in both cases. A
    floating chocolate truffle shows over the table for 8 seconds when it's done.
    The table counts how many times each recipe was made ("Made: N" in the panel). The count is kept in your save,
    starts at zero and only counts chocolates made at the table.
  - It's crafted from 5 Hardwood, 3 Gold Bar and 3 Gem Cocoa. The recipe isn't taught yet (the Traveling Cart will
    sell it in a later version).
  - The recipe comes in a second letter from the ghost, *A Question of Warmth*, which arrives the morning after
    you read the invitation. If you had already read the invitation before updating the mod, it arrives the
    next morning.
  - Nothing else in the mod is available yet.

## Requirements

To play:

- Stardew Valley 1.6 on Linux.
- [SMAPI](https://smapi.io) 4.0.0 or later, as set in `manifest.json`.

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
5. **Existing mod.** If `Mods/MoonlitConfections` already exists, it asks once more before overwriting. No backup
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

There are no settings yet.

## Uninstall

Remove the `MoonlitConfections` folder from `Mods`. Keep a backup of the save from before you installed the mod.

## Known limitations

- Harvests by Junimos don't unlock the letter, because the mod only uses SMAPI events.
- Tested single-player only. Multiplayer and split-screen are untested.
- Windows, macOS, Steam Deck and Android are untested. `build.sh` is meant for Linux.
- All in-game text is in English.
- Memory use is a goal of the project (the mod must run on a computer with 1 GB of RAM in total), but it hasn't
  been measured yet.

## Credits

- Author: br93.
- The letter stationery was drawn by a script for this mod, without game files or third-party assets.
- Stardew Valley is by ConcernedApe. Built for SMAPI, with its build package, by Pathoschild.
