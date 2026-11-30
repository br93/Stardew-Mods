#!/usr/bin/env bash
# Build Strings of the Valley on Linux and install it into the game's Mods folder.
# This script doesn't install software, use sudo, or delete mods or saves.
set -euo pipefail

MOD_NAME="StringsOfTheValley"
PROJECT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_FILE="$PROJECT_DIR/$MOD_NAME.csproj"
LOG_FILE="$PROJECT_DIR/build.log"

# Linux game folders listed at https://stardewvalleywiki.com/Modding:Player_Guide/Getting_Started
KNOWN_GAME_PATHS=(
    "$HOME/.local/share/Steam/steamapps/common/Stardew Valley"
    "$HOME/.steam/steam/steamapps/common/Stardew Valley"
    "$HOME/GOGGames/StardewValley/game"
)

usage() {
    cat <<USAGE
Usage: ./build.sh [--check] [--game-path PATH | PATH]

  (no options)      Build the mod and copy it into the game's Mods folder.
  --check           Only build. Nothing is copied to the Mods folder and no zip is created.
  --game-path PATH  The game folder (the one containing the game and SMAPI).
                    You can also set the GAME_PATH environment variable.
  -h, --help        Show this help.

Without a game path, the build package (ModBuildConfig) detects the game folder.
The build output is saved to build.log.
USAGE
}

info() { printf '%s\n' "$*"; }
warn() { printf 'WARNING: %s\n' "$*" >&2; }
fail() { printf 'ERROR: %s\n' "$*" >&2; exit 1; }
usage_error() { printf 'ERROR: %s\n\n' "$*" >&2; usage >&2; exit 2; }

# ----- arguments -----
check_only=false
game_path="${GAME_PATH:-}"
path_argument=""

set_path_argument() {
    [[ -n "$1" ]] || usage_error "The game path is empty."
    [[ -z "$path_argument" ]] || usage_error "The game path was given more than once."
    path_argument="$1"
}

while (($# > 0)); do
    case "$1" in
        --check) check_only=true ;;
        --game-path)
            (($# >= 2)) || usage_error "--game-path needs a folder."
            set_path_argument "$2"
            shift
            ;;
        --game-path=*) set_path_argument "${1#*=}" ;;
        -h | --help) usage; exit 0 ;;
        -*) usage_error "Unknown option: $1" ;;
        *) set_path_argument "$1" ;;
    esac
    shift
done

if [[ -n "$path_argument" ]]; then
    game_path="$path_argument"
fi

[[ -f "$PROJECT_FILE" ]] || fail "Project file not found: $PROJECT_FILE"

# ----- .NET SDK -----
command -v dotnet >/dev/null 2>&1 \
    || fail "'dotnet' wasn't found. Install the .NET SDK 6 or later (the SDK, not only the runtime), then open a new terminal. See https://dotnet.microsoft.com/download"

sdks="$(dotnet --list-sdks)" || fail "'dotnet --list-sdks' failed. Check your .NET installation."

has_sdk=false
has_sdk6=false
while read -r version _; do
    major="${version%%.*}"
    [[ "$major" =~ ^[0-9]+$ ]] || continue
    if ((major >= 6)); then has_sdk=true; fi
    if ((major == 6)); then has_sdk6=true; fi
done <<<"$sdks"

[[ "$has_sdk" == true ]] || fail "No .NET SDK 6 or later was found. Installed SDKs: ${sdks:-none}"

# The mod targets .NET 6. This only warns, because the check can't see every kind of installation.
dotnet_root="$(dirname -- "$(readlink -f -- "$(command -v dotnet)")")"
if [[ "$has_sdk6" == false ]] && ! compgen -G "$dotnet_root/packs/Microsoft.NETCore.App.Ref/6.*" >/dev/null; then
    warn "The .NET 6 targeting pack wasn't found. The build may need to download it from NuGet (internet required). If the build fails because of it, install the .NET 6 SDK."
fi
runtimes="$(dotnet --list-runtimes 2>/dev/null || true)"
if ! grep -q '^Microsoft\.NETCore\.App 6\.' <<<"$runtimes"; then
    warn "No system-wide .NET 6 runtime was found. That shouldn't stop the build."
fi

# ----- game and SMAPI -----
# NOT VERIFIED in the docs: the names of the two files used to recognise the game and SMAPI.
has_game() { [[ -f "$1/Stardew Valley.dll" ]]; }
has_smapi() { [[ -f "$1/StardewModdingAPI.dll" ]]; }

build_args=(build "$PROJECT_FILE" -c Release -p:EnableModZip=false)

if [[ -n "$game_path" ]]; then
    [[ -d "$game_path" ]] || fail "The game folder doesn't exist: $game_path"
    game_path="$(cd -- "$game_path" && pwd)"
    has_game "$game_path" || fail "'Stardew Valley.dll' isn't in: $game_path (use the Linux version of the game, and the folder which contains it)."
    has_smapi "$game_path" || fail "SMAPI wasn't found in: $game_path. Install SMAPI first: https://smapi.io"
    info "Game folder: $game_path"
    build_args+=("-p:GamePath=$game_path")
else
    found_smapi=false
    for candidate in "${KNOWN_GAME_PATHS[@]}"; do
        if has_game "$candidate" && has_smapi "$candidate"; then
            info "Found the game with SMAPI in: $candidate"
            found_smapi=true
        fi
    done
    if [[ "$found_smapi" == false ]]; then
        warn "SMAPI couldn't be checked: it wasn't found in the usual game folders. If the build fails, install SMAPI or run: ./build.sh --game-path \"/path/to/game\""
    fi
    info "The build package will detect which game folder to use."
fi

# ----- build -----
if [[ "$check_only" == true ]]; then
    info "Check mode: building only. Nothing will be copied to the Mods folder."
    build_args+=(-p:EnableModDeploy=false)
else
    info "NOTICE: a successful build COPIES the mod into the game's Mods folder, overwriting this mod's files there."
    info "To only build, use: ./build.sh --check"
    info "Before playing, back up your saves or use a new save: this mod hasn't been tested."
    build_args+=(-p:EnableModDeploy=true)
fi

info "Building... (the first build may download packages from NuGet)"
{
    date
    printf 'dotnet'
    printf ' %q' "${build_args[@]}"
    printf '\n%s\n' "$sdks"
} >"$LOG_FILE" || fail "Couldn't write the log file: $LOG_FILE"

if ! dotnet "${build_args[@]}" 2>&1 | tee -a "$LOG_FILE"; then
    fail "The build failed. The full output is in: $LOG_FILE"
fi

if [[ "$check_only" == true ]]; then
    info "Build finished (check mode). Nothing was installed. Log: $LOG_FILE"
    exit 0
fi

# ----- check the installed files -----
if [[ -z "$game_path" ]]; then
    info "Build finished. Log: $LOG_FILE"
    warn "The installed files weren't checked, because no game path was given. Check that Mods/$MOD_NAME contains the files listed in TESTING.md, or run again with --game-path."
    exit 0
fi

installed="$game_path/Mods/$MOD_NAME"
missing=()
for file in manifest.json "$MOD_NAME.dll" i18n/default.json assets/items.png \
    assets/audio/harp_calm.ogg assets/audio/harp_folk.ogg assets/audio/harp_mystic.ogg; do
    [[ -f "$installed/$file" ]] || missing+=("$file")
done

if ((${#missing[@]} > 0)); then
    fail "The build finished, but these files are missing from '$installed': ${missing[*]}. Don't play with this installation; see $LOG_FILE"
fi
if [[ -e "$installed/preview" ]]; then
    warn "A 'preview' folder is in '$installed'. It isn't part of the mod."
fi

info "Build finished and the expected files are in: $installed"
info "This doesn't show that the mod works. Start the game with SMAPI and follow TESTING.md."
