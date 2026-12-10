#!/usr/bin/env bash
# Build Moonlit Confections on Linux and install it into the game's Mods folder.
# It asks before using a game folder, downloading or installing .NET, compiling (which writes build.log),
# and copying the mod into Mods. It doesn't use sudo, edit shell profiles, or run without a terminal.
set -euo pipefail

MOD_NAME="MoonlitConfections"
PROJECT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_FILE="$PROJECT_DIR/$MOD_NAME.csproj"
LOG_FILE="$PROJECT_DIR/build.log"

DOTNET_INSTALL_URL="https://dot.net/v1/dotnet-install.sh"
DOTNET_USER_DIR="$HOME/.dotnet"

KNOWN_GAME_PATHS=(
    "$HOME/.local/share/Steam/steamapps/common/Stardew Valley"
    "$HOME/.steam/steam/steamapps/common/Stardew Valley"
    "$HOME/GOGGames/StardewValley/game"
)

usage() {
    cat <<USAGE
Usage: ./build.sh [--check] [--no-dotnet-install] [--game-path PATH | PATH]

  (no options)      Find the game, build the mod, then offer to install it into Mods.
  --check           Only build. Nothing is copied to the Mods folder.
  --no-dotnet-install
                    Never offer to download or install .NET.
  --game-path PATH  Optional. Suggest this game folder (you're still asked to confirm it).
                    The GAME_PATH environment variable does the same.
  -h, --help        Show this help.

The script asks before each important action. Pressing Enter repeats the question.
It must run in a terminal, and there's no option to answer yes automatically.
USAGE
}

info() { printf '%s\n' "$*"; }
warn() { printf 'WARNING: %s\n' "$*" >&2; }
fail() { printf 'ERROR: %s\n' "$*" >&2; exit 1; }
usage_error() { printf 'ERROR: %s\n\n' "$*" >&2; usage >&2; exit 2; }
cancel() { printf '%s\n' "Cancelled. $*"; exit 3; }

# ----- questions -----
REPLY_TEXT=""
read_reply() { # prompt
    printf '%s ' "$1"
    IFS= read -r REPLY_TEXT || { printf '\n'; cancel "No answer was received."; }
}

confirm() { # question; returns 0 for yes, 1 for no. Anything else (including Enter) repeats it.
    while true; do
        read_reply "$1 [y/n]:"
        case "$REPLY_TEXT" in
            y | Y | yes | YES | Yes) return 0 ;;
            n | N | no | NO | No) return 1 ;;
            *) info "Please type y or n." ;;
        esac
    done
}

# ----- arguments -----
check_only=false
allow_dotnet_install=true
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
        --no-dotnet-install) allow_dotnet_install=false ;;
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
[[ -t 0 ]] || fail "This script asks questions, so run it in a terminal. Nothing was done."

# ----- game and SMAPI -----
has_game() { [[ -f "$1/Stardew Valley.dll" ]]; }
has_smapi() { [[ -f "$1/StardewModdingAPI.dll" ]]; }

found_games=()
add_game() { # remember a folder which has the game and SMAPI, without duplicates (e.g. symlinks)
    local dir known
    has_game "$1" && has_smapi "$1" || return 0
    dir="$(cd -- "$1" && pwd -P)" || return 0
    for known in ${found_games[@]+"${found_games[@]}"}; do
        [[ "$known" != "$dir" ]] || return 0
    done
    found_games+=("$dir")
}

# Look in the usual folders, then in extra Steam libraries, then search for SMAPI.
detect_games() {
    local candidate root vdf library file
    for candidate in "${KNOWN_GAME_PATHS[@]}"; do add_game "$candidate"; done

    for root in "$HOME/.local/share/Steam" "$HOME/.steam/steam" \
        "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam"; do
        add_game "$root/steamapps/common/Stardew Valley"
        vdf="$root/steamapps/libraryfolders.vdf"
        [[ -f "$vdf" ]] || continue
        while IFS= read -r library; do
            add_game "$library/steamapps/common/Stardew Valley"
        done < <(sed -n 's/^[[:space:]]*"path"[[:space:]]*"\(.*\)"[[:space:]]*$/\1/p' "$vdf")
    done

    ((${#found_games[@]} == 0)) || return 0
    info "It isn't in the usual folders. Searching your home folder and other drives (this may take a while)..."
    while IFS= read -r -d '' file; do
        add_game "$(dirname -- "$file")"
    done < <(find "$HOME" /mnt /media /run/media -maxdepth 8 \
        \( -name Trash -o -name .cache \) -prune -o -type f -name StardewModdingAPI.dll -print0 2>/dev/null || true)
}

# Why a folder can't be used, or nothing if it can.
game_problem() {
    if [[ ! -d "$1" ]]; then printf "The game folder doesn't exist: %s" "$1"
    elif ! has_game "$1"; then printf "'Stardew Valley.dll' isn't in: %s" "$1"
    elif ! has_smapi "$1"; then printf "SMAPI wasn't found in: %s (install it first: https://smapi.io)" "$1"
    fi
}

# Ask which folder to use: a number from the other folders found, or a typed path.
ask_other_folder() { # other candidates...
    local others=("$@") i answer problem
    while true; do
        info "Which game folder do you want to use?"
        for i in "${!others[@]}"; do printf '  %s) %s\n' "$((i + 1))" "${others[$i]}"; done
        info "Type a number from the list (if any) or the full folder path, or q to cancel."
        read_reply "Folder:"
        answer="$REPLY_TEXT"
        case "$answer" in
            "") continue ;;
            q | Q) cancel "No game folder was chosen." ;;
        esac
        if [[ "$answer" =~ ^[0-9]+$ ]] && ((${#answer} < 4 && 10#$answer >= 1 && 10#$answer <= ${#others[@]})); then
            answer="${others[$((10#$answer - 1))]}"
        fi
        # allow a quoted path and a leading ~
        if [[ "$answer" == \"*\" || "$answer" == \'*\' ]]; then answer="${answer:1:${#answer}-2}"; fi
        if [[ "$answer" == "~" || "$answer" == "~/"* ]]; then answer="$HOME${answer:1}"; fi
        problem="$(game_problem "$answer")"
        if [[ -n "$problem" ]]; then warn "$problem"; continue; fi
        game_path="$(cd -- "$answer" && pwd)"
        return 0
    done
}

others=()
suggested=""
if [[ -n "$game_path" ]]; then
    problem="$(game_problem "$game_path")"
    if [[ -n "$problem" ]]; then
        warn "$problem"
    else
        suggested="$(cd -- "$game_path" && pwd)"
    fi
else
    info "Looking for the game (this only reads folder and file names, and Steam's library list)..."
    detect_games
    if ((${#found_games[@]} > 0)); then
        suggested="${found_games[0]}"
        others=("${found_games[@]:1}")
    else
        warn "The game with SMAPI wasn't found automatically."
    fi
fi

game_path=""
if [[ -n "$suggested" ]]; then
    info "Found the game with SMAPI in: $suggested"
    if confirm "Is this the correct folder, and do you want to use it?"; then
        game_path="$suggested"
    fi
fi
if [[ -z "$game_path" ]]; then
    ask_other_folder ${others[@]+"${others[@]}"}
fi
info "Using the game folder: $game_path"

# The folders are always passed explicitly, so the files go where the questions say.
build_args=(build "$PROJECT_FILE" -c Release -p:EnableModZip=false "-p:GamePath=$game_path" "-p:GameModsPath=$game_path/Mods")

# ----- .NET SDK -----
# Whether the given 'dotnet' command has a .NET 6 SDK.
has_sdk6() {
    local list
    list="$("$1" --list-sdks 2>/dev/null)" || return 1
    grep -q '^6\.' <<<"$list"
}

installer=""
cleanup() { if [[ -n "$installer" ]]; then rm -f -- "$installer"; fi; }
trap cleanup EXIT

install_dotnet6() {
    info "Installing the .NET 6 SDK..."
    installer="$(mktemp)" || fail "Couldn't create a temporary file."
    if command -v curl >/dev/null 2>&1; then
        curl --proto '=https' --tlsv1.2 -fsSL -o "$installer" "$DOTNET_INSTALL_URL" \
            || fail "Couldn't download $DOTNET_INSTALL_URL. Check your internet connection."
    elif command -v wget >/dev/null 2>&1; then
        wget --https-only -q -O "$installer" "$DOTNET_INSTALL_URL" \
            || fail "Couldn't download $DOTNET_INSTALL_URL. Check your internet connection."
    else
        fail "'curl' or 'wget' is needed to download the .NET SDK. Install one of them and try again."
    fi
    [[ -s "$installer" ]] || fail "The downloaded .NET install script is empty."
    bash "$installer" --channel 6.0 --install-dir "$DOTNET_USER_DIR" --no-path \
        || fail "The .NET 6 SDK installation failed. See the messages above."
}

describe_install() {
    info "Installing .NET 6 means: download Microsoft's script from $DOTNET_INSTALL_URL"
    info "(HTTPS; its signature isn't checked) and run it to download and install the SDK into $DOTNET_USER_DIR,"
    info "for your user only, without sudo. Microsoft no longer supports .NET 6; the mod targets it."
}

# A 'dotnet' command which has an SDK newer than 6, if any.
find_newer_sdk() {
    local command_name list
    for command_name in dotnet "$DOTNET_USER_DIR/dotnet"; do
        command -v "$command_name" >/dev/null 2>&1 || continue
        list="$("$command_name" --list-sdks 2>/dev/null)" || continue
        if awk -F. '$1 + 0 > 6 { found = 1 } END { exit !found }' <<<"$list"; then
            command -v "$command_name"
            return 0
        fi
    done
    return 1
}

finish_install() {
    install_dotnet6
    [[ -x "$DOTNET_USER_DIR/dotnet" ]] && has_sdk6 "$DOTNET_USER_DIR/dotnet" \
        || fail "The .NET 6 SDK doesn't work after installing. Your system may be missing libraries .NET needs: see https://learn.microsoft.com/dotnet/core/install"
    use_user_dotnet
    info "The .NET 6 SDK was installed."
}

use_user_dotnet() {
    export DOTNET_ROOT="$DOTNET_USER_DIR"
    export PATH="$DOTNET_USER_DIR:$PATH"
    hash -r
}

# don't send .NET usage data from the commands run by this script
export DOTNET_CLI_TELEMETRY_OPTOUT=1

newer=""
if command -v dotnet >/dev/null 2>&1 && has_sdk6 dotnet; then
    info "Found the .NET 6 SDK."
elif [[ -x "$DOTNET_USER_DIR/dotnet" ]] && has_sdk6 "$DOTNET_USER_DIR/dotnet"; then
    info "Using the .NET 6 SDK in: $DOTNET_USER_DIR"
    use_user_dotnet
elif newer="$(find_newer_sdk)"; then
    info "The .NET 6 SDK wasn't found, but there's a newer .NET SDK:"
    "$newer" --list-sdks
    if [[ "$allow_dotnet_install" == true ]]; then describe_install; fi
    while true; do
        if [[ "$allow_dotnet_install" == true ]]; then info "  1) Download and install the .NET 6 SDK"; fi
        info "  2) Try to build with the newer SDK (not tested)"
        info "  3) Cancel"
        read_reply "Choose an option:"
        case "$REPLY_TEXT" in
            1) [[ "$allow_dotnet_install" == true ]] || continue; finish_install; break ;;
            2)
                newer_dir="$(dirname -- "$newer")"
                export PATH="$newer_dir:$PATH"
                if [[ "$newer_dir" == "$DOTNET_USER_DIR" ]]; then export DOTNET_ROOT="$newer_dir"; fi
                hash -r
                break
                ;;
            3) cancel "Nothing was installed or built." ;;
            *) info "Please type the number of an option." ;;
        esac
    done
elif [[ "$allow_dotnet_install" == true ]]; then
    info "The .NET 6 SDK wasn't found."
    describe_install
    confirm "Download and install the .NET 6 SDK now?" || cancel "The mod can't be built without a .NET SDK."
    finish_install
else
    fail "No .NET 6 SDK was found, and installing was disabled by --no-dotnet-install."
fi

sdks="$(dotnet --list-sdks)" || fail "'dotnet --list-sdks' failed. Check your .NET installation."

# ----- compile -----
info "Compiling will: download missing packages from NuGet (internet), create the bin and obj folders in"
info "$PROJECT_DIR, and write build.log there (replacing the old one). Nothing is copied to Mods yet."
confirm "Compile now and save build.log?" || cancel "Nothing was compiled."

{
    date
    printf 'dotnet'
    printf ' %q' "${build_args[@]}"
    printf '\n%s\n' "$sdks"
} >"$LOG_FILE" || fail "Couldn't write the log file: $LOG_FILE"

run_build() { # extra dotnet options
    if ! dotnet "${build_args[@]}" "$@" 2>&1 | tee -a "$LOG_FILE"; then
        fail "The build failed. The full output is in: $LOG_FILE"
    fi
}

run_build -p:EnableModDeploy=false
info "The mod compiled. Log: $LOG_FILE"

if [[ "$check_only" == true ]]; then
    info "Build finished (check mode). Nothing was installed."
    exit 0
fi

# ----- install -----
installed="$game_path/Mods/$MOD_NAME"
info "Installing will build again and copy the mod into: $installed"
info "(the output is added to build.log). Back up your saves first."
confirm "Install the mod into the Mods folder?" || cancel "The mod was compiled, but not installed."

if [[ -e "$installed" ]]; then
    warn "This folder already exists: $installed"
    info "Its files may be overwritten or removed by the build package. No backup is made."
    confirm "Are you sure you want to overwrite it?" || cancel "The mod was compiled, but not installed. The existing folder wasn't changed."
fi

run_build -p:EnableModDeploy=true

# ----- check the installed files -----
missing=()
# add each feature's files here when the feature is added
for file in manifest.json "$MOD_NAME.dll" assets/letter-bg.png assets/items.png assets/machines.png assets/ghost.png assets/music/moonlit-bar.ogg assets/music/phantom-truffle.ogg assets/music/honey-wisp.ogg assets/music/midnight-heart.ogg assets/music/autumn-ember.ogg assets/music/dawn-mocha.ogg assets/music/starlit-praline.ogg assets/music/ancient-reverie.ogg assets/music/memory-of-beginnings.ogg assets/music/heart-of-the-journey.ogg assets/music/crown-of-mastery.ogg assets/music/moonlit-crown.ogg assets/sounds/hit-perfect.wav assets/sounds/hit-good.wav assets/sounds/miss.wav assets/charts/moonlit-bar.json assets/charts/phantom-truffle.json assets/charts/honey-wisp.json assets/charts/midnight-heart.json assets/charts/autumn-ember.json assets/charts/dawn-mocha.json assets/charts/starlit-praline.json assets/charts/ancient-reverie.json assets/charts/memory-of-beginnings.json assets/charts/heart-of-the-journey.json assets/charts/crown-of-mastery.json assets/charts/moonlit-crown.json i18n/default.json; do
    [[ -f "$installed/$file" ]] || missing+=("$file")
done

if ((${#missing[@]} > 0)); then
    fail "The build finished, but these files are missing from '$installed': ${missing[*]}. Don't play with this installation; see $LOG_FILE"
fi
if [[ -e "$installed/preview" ]]; then
    warn "A 'preview' folder is in '$installed'. It isn't part of the mod."
fi

info "Build finished and the expected files are in: $installed"
info "This doesn't show that the mod works. Start the game with SMAPI and follow docs/TESTING.md."
