# Junimo Nonogram

A Stardew Valley mod that replaces the Junimo Kart game in the Stardrop Saloon with a nonogram puzzle game. Playing
the nonogram gives the same rewards and marks as playing Junimo Kart. Journey of the Prairie King isn't touched.

The mod is still being built. Playing Progress Mode (30 puzzles in 6 levels, saved as you go) and Endless Mode (random puzzles, with a
score and a best score) already works. Free Mode (a list of all the 832 puzzles, with a Stardrop for each mode where you solved it, and a
tab with only the puzzles still to do) is the third option of the machine, and there is an achievement for solving every puzzle. A
"Change keys" screen lets you choose the keys and gamepad buttons of the four actions.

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

[`docs/BUILD.md`](docs/BUILD.md) explains what the script does, its options and what to do if the build fails. After
installing, start the game through SMAPI as usual. Back up your saves before installing, and remove the
`JunimoNonogram` folder from `Mods` to uninstall.

## Where to read more

| File | What it is |
|---|---|
| [`docs/BUILD.md`](docs/BUILD.md) | How to build and install the mod |
| [`docs/TESTING.md`](docs/TESTING.md) | What was tested and the test steps |
| [`docs/MOD_DETAILS.md`](docs/MOD_DETAILS.md) | Every detail of the mod |

## Known limitations

- Tested single-player only, on Linux. Multiplayer, split-screen, Windows, macOS, Steam Deck and Android are untested.
- Memory use is a goal of the project (the mod must run on a computer with 1 GB of RAM in total), but it hasn't been
  measured yet.
- The mod has no settings: it always does everything.

## Credits

- Author: br93.
- Stardew Valley is by ConcernedApe. Built for SMAPI, with its build package, by Pathoschild.
