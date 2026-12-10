# Building and installing Moonlit Confections

The mod is built from source with `build.sh`, which is meant for Linux. For what the mod is, see the [README](../README.md).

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

In the root folder of the repository (where `build.sh` is), in a terminal:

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

After installing, start the game through SMAPI, check the SMAPI log for errors, and follow [`TESTING.md`](TESTING.md).
