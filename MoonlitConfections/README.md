# Moonlit Confections

A Stardew Valley mod about chocolate. A ghost notices your Sweet Gem Berries and teaches you to turn them into
chocolates, with a rhythm minigame and a few ingredients to hunt in the Mines. Inspired by the upcoming game
Haunted Chocolatier, with its own names, art, music and story.

The ghost has something unfinished, and he only tells it little by little, through his letters and a recipe book. The
story has an ending, a night at the summer festival and two achievements to collect. The details are in
[`docs/MOD_DETAILS.md`](docs/MOD_DETAILS.md), which has spoilers.

![Moonlit Confections](docs/images/banner.png)

## What you need

- Stardew Valley 1.6 on Linux.
- [SMAPI](https://smapi.io) 4.0.0 or later.

Content Patcher isn't required. Single-player only. All in-game text is in English.

## How it runs

The mod is built from source, with the .NET 6 SDK, and copied into the `Mods` folder of the game. A script does it
for you, and asks before every important step:

```sh
bash build.sh
```

[`docs/BUILD.md`](docs/BUILD.md) explains what the script does, its options and what to do if the build fails. After installing, start the
game through SMAPI as usual.

Start a new save, or use a save from a point where you haven't harvested a Sweet Gem Berry yet. Back up your saves
before installing, and remove the `MoonlitConfections` folder from `Mods` to uninstall.

## What it adds

- A **Chocolatier Table** and a **Spirit Roaster**, with twelve chocolates in four tiers.
- A **rhythm minigame** to make them.
- Three **hunt materials**, left in the Mines by gentle ghosts that never attack.
- A **Moonlit Recipe Book** that fills with the ghost's notes as you progress.
- **Gifts:** every villager has two favorite chocolates of their own, and two more are loved by everybody.
- A **festival** and a **final scene** at the beach.
- Two **achievements** in the Collections tab. One of them is a secret.

## In the game

> 📷 **Screenshot:** the Chocolatier Table menu, with the Tier I recipes and the buttons. `docs/screenshots/table-menu.png`

> 📷 **Screenshot:** the start of the rhythm minigame. `docs/screenshots/minigame-start.png`

> 📷 **Screenshot:** the rhythm minigame during a song. `docs/screenshots/minigame-playing.png`

> 📷 **Screenshot:** the Moonlit Recipe Book open on a Tier I recipe. `docs/screenshots/recipe-book.png`

> 📷 **Screenshot:** the Spirit Roaster working, next to Sweet Gem Berries or Gem Cocoa. `docs/screenshots/roaster.png`

> 📷 **Screenshot:** a gentle ghost floating in the Mines. `docs/screenshots/gentle-ghost.png`

> 📷 **Screenshot:** the chocolates in the toolbar. `docs/screenshots/chocolates.png`

## Where to read more

| File | What it is |
|---|---|
| [`docs/BUILD.md`](docs/BUILD.md) | How to build and install the mod |
| [`docs/TESTING.md`](docs/TESTING.md) | What was tested, the console commands for testing and the test steps |
| [`docs/MOD_DETAILS.md`](docs/MOD_DETAILS.md) | Every detail of the mod. **Contains spoilers** |

## Known limitations

- Harvests by Junimos don't unlock the first letter, because the mod only uses SMAPI events.
- The harvest of Sweet Gem Berries in garden pots wasn't tested in the game.
- Tested single-player only, on Linux. Multiplayer, split-screen, Windows, macOS, Steam Deck and Android are untested.
- Memory use is a goal of the project (the mod must run on a computer with 1 GB of RAM in total), but it hasn't been
  measured yet.
- The mod has no settings: it always does everything.

## Credits

- Author: br93.
- The letter stationery was drawn by a script for this mod, without game files or third-party assets.
- The songs are original: a script wrote the melodies and played them with a synthesized music box.
- Stardew Valley is by ConcernedApe. Built for SMAPI, with its build package, by Pathoschild.
