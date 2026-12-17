# Junimo Nonogram

A Stardew Valley mod that replaces the Junimo Kart game in the Stardrop Saloon with a nonogram puzzle game. Playing
the nonogram gives the same rewards and marks as playing Junimo Kart. Journey of the Prairie King isn't touched.

The machine (in the Stardrop Saloon, and the arcade you can have on the farm) asks which game you want:

- **Progress Mode**: 30 puzzles in 6 levels, from easy to hard. The run is saved as you go, and you can continue it later.
- **Endless Mode**: random puzzles, one after the other, with a score, a best score and the board of Mr. Qi's order.
- **Free Mode**: a list of all the 828 puzzles, with a Stardrop for each mode where you solved one. A tab shows only the puzzles still to do.
- **Change Keys**: choose the keyboard keys and gamepad buttons for Contains, Does not contain, Finish and Leave.

Solving every puzzle gives the achievement "Nonogram Master". Every puzzle is made from the sprites of the game itself.

## What you need

- Stardew Valley 1.6 on Linux.
- [SMAPI](https://smapi.io) 4.5.2 or later.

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
- The puzzles come only from the sprites of the base game: items from other mods are left out.
- Memory use is a goal of the project (the mod must run on a computer with 1 GB of RAM in total), but it hasn't been
  measured yet.
- The mod has no settings: it always does everything.

## License

The code is under the [MIT License](LICENSE). It covers only the code of the mod: the sprites, names and everything else of Stardew Valley belong to ConcernedApe, and the mod doesn't include any of them (the list of puzzles only says where each sprite is).

## Credits

- Author: br93.
- Stardew Valley is by ConcernedApe. Built for SMAPI, with its build package, by Pathoschild.
