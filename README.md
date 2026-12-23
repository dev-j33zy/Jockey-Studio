# Jockey Studio

Multi-deck audio mixing workstation for Windows, built with **.NET 8 / WPF** and **NAudio**. Load music onto decks, route each deck to any output device, and mix with fades, loops and per-deck auto-mix.

## Features

- **Multiple persistent decks** — every deck has its own volume, mute, loop repeats (off / endless / 2×–5×), output device and fade settings; the full layout is saved between sessions.
- **Native device routing** — a default output device can be set in Settings (System Default or any device); every deck follows it unless you pick a specific output on the deck, and per-deck picks persist until the deck is removed.
- **Fade defaults** — configurable default fade-in/out durations (seconds) apply to existing and newly created decks; fade-out runs during the final configured seconds of the final finite playthrough.
- **Auto-mix (vMix group style)** — per-deck on/off. While a deck's signal is above the gate, it ducks every OTHER deck that also has auto-mix engaged; once it stays below the gate for the hold time, the others ramp back up. Decks without auto-mix or with Auto-Play enabled are never touched. Timing is configurable (seconds, decimal precision).
- **Live loop switching** — changing a deck's loop mode while it plays applies immediately in place; the current playthrough becomes #1 of the new selection, no pipeline restart.
- **Media library** — a sliding drawer on the right lists your library for one-click loading; dropping files onto a deck loads them too.
- **Drag & drop reorder** — drag a deck by its header to reorder tiles to any position.
- **Playlists** — open/save decks as playlists (`File → Open/Save Playlist`), including layout, device, loop and per-deck Auto-Play settings.
- **Clear all decks** — stop all playback and reset every deck to a fresh empty state (decks and their order are kept).
- **Deck views** — switch between the tiled deck layout and a compact stacked list from **View → List View**; the selection is remembered between launches.
- **Adaptive tile zoom and actions** — tiled cards scale in both dimensions. When controls no longer fit, Loop, Auto-Play and Volume stay visible and secondary actions move into a three-dot menu; all actions remain visible when they fit.
- **Import and search feedback** — browse for media from the top bar and empty states; unmatched searches show a clear-search action and the Find bar closes with Escape.
- **Auto-Play** — enable the top-bar toggle, then mark individual decks with their Auto-Play button. When a deck finishes naturally, the next enabled deck in deck order starts automatically; sequencing does not wrap after the last eligible deck. The global setting persists between launches and per-deck settings persist with sessions and playlists. Tooltips show whether each toggle is enabled or disabled.
- **Auto-Play and Auto-mix** — Auto-Play decks are excluded from Auto-mix ducking and automatic pause/resume, so Auto-mix cannot restart them after another deck ends.
- **Responsive seeking** — timestamp jumps flush pending output and reset the resampler, preventing notes from the old playhead position from playing after a seek. Seeking while paused keeps playback paused.
- **Smooth, accurate seeking** — click to jump or hold and drag the playhead; it follows the cursor continuously and commits to the target timestamp on release in tiled and List View.
- **Smooth, low-latency volume control** — the audio output buffer is tuned for responsive fader changes, with a short gain ramp to avoid abrupt volume steps.
- **Adaptive in-window controls** — Loop, Volume and Output Device dropdowns flip above or below their deck controls to stay visible within the scroll area.
- **Appearance & layout** — light/dark/system themes, remembered window size, full screen (F11), zoom, and a deck finder (Ctrl+F).
- **Accessibility and errors** — named deck controls, visible keyboard focus for sliders, improved Light Mode contrast, and clear feedback for update and media-import failures.
- **In-app auto-update** — a silent check against GitHub releases at launch, an update bubble + dialog, and a one-click update that swaps in the new build and relaunches (self-contained single-file `.exe`).

<img width="1486" height="893" alt="Jockey Studio screenshot" src="https://github.com/user-attachments/assets/9e46ccbb-7fbe-430f-bb57-07600d3fc0f8" />

## Installation

Grab `JockeyStudio_<version>_x64-setup.exe` from the [GitHub releases page](https://github.com/dev-j33zy/Jockey-Studio/releases) and run it. The setup installs Jockey Studio to `C:\Program Files\Jockey Studio` for every user on the machine, adds a Start Menu shortcut (and, if you tick the box, a desktop shortcut) and an Add/Remove Programs entry you can uninstall from. It asks for UAC approval, and running it again over an existing install upgrades it in place.

The app itself is a self-contained single-file `.exe` carrying its own .NET 8 runtime, so the installed copy runs on any Windows 10/11 (x64) machine with nothing else to install.

A portable copy still works — grab the `JockeyStudio_<version>_x64.exe` build and run it from anywhere — but **only the installed copy can update itself**, because an in-place update needs write access to its own folder. A portable build still detects new releases; installing from that prompt is how you move to the installed version.

### Building the installer yourself

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and [Inno Setup 6](https://jrsoftware.org/isdl.php):

```
dotnet publish src-wpf\JockeyStudio.Wpf\JockeyStudio.Wpf.csproj -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
  -p:DebugType=None -p:DebugSymbols=false -o publish_out
iscc /DAppVersion=0.2.9 /DPublishDir=publish_out /DOutputDir=artifacts installer\jockeystudio.iss
```

The setup lands in `artifacts\`. `installer/jockeystudio.iss` is the single source of truth for the install layout, shortcuts and the installer name the updater looks for.

### Releases (CI)

Every `v*` tag triggers `.github/workflows/build.yml`, which publishes the Windows build on GitHub Actions and attaches `JockeyStudio_<version>_x64-setup.exe` to the matching release with its `CHANGELOG.md` section as the notes. That setup is exactly what the in-app updater downloads — the release and its asset are the app's update feed.

### Upgrading a machine that ran the 0.1.x (Tauri/Rust) builds

The old Rust app was a separate per-user product with its own install folder, shortcuts and Add/Remove Programs entry, and shares no AppId with this installer — so an update cannot supersede it, and a machine that ran 0.1.x ends up with two "Jockey Studio" entries, the stale one still launching the old app.

Current releases clear those leftovers automatically: once the install has laid down its own files and shortcuts, `installer/jockeystudio.iss` walks the machine's profiles and removes the 0.1.x install folder, shortcuts and Programs entry from every account, so the shortcuts it just created are the only ones left. Install the current release (`JockeyStudio_<version>_x64-setup.exe`) once and the machine is clean. Two cases it cannot reach, and what to do about them: a logged-off account keeps an inert Programs entry (it points at an app that is now deleted) until it next signs in, and on 0.2.2 or older the cleanup does not run at all — in that case do it by hand, per user account:

In the old app folder — `%LOCALAPPDATA%\Jockey Studio\`, or `%LOCALAPPDATA%\Programs\Jockey Studio\` (occasionally on a non-system drive):

- **Delete** the whole folder: `jockey-studio.exe`, `uninstall.exe`, `WebView2Loader.dll`, the `resources\` folder, `unins000.exe` / `unins000.dat`. The Rust app's shortcut pointed here, so repoint or remove the old Start Menu / desktop shortcut.
- `%APPDATA%\Microsoft\Windows\Start Menu\Programs\Jockey Studio.lnk` and any desktop `Jockey Studio.lnk` — the old shortcuts.
- The old Programs entry: `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\Jockey Studio`, which is what keeps a second "Jockey Studio" in Add/Remove Programs.
- `%LOCALAPPDATA%\com.cjaycapillo.jockeystudio\` and `%APPDATA%\com.cjaycapillo.jockeystudio\` — data folders from older builds that used the old bundle identifier (present only if such a build ran on the machine).
- Old `Downloads\Jockey.Studio_0.1.x_x64-setup.exe` installers, and any portable `JockeyStudio_*.exe` left in Downloads, if any.

**Keep** (do not delete):

- `%APPDATA%\com.jockeystudio.app\` — the app's settings/state folder (current bundle identifier), shared by the installed and portable copies.
- `%TEMP%\jockey-studio-update\` — the current updater's staging folder. The Rust builds used the same name, so it can hold leftovers, but the in-app updater stages the setup it is running there too, so clear it between runs at most rather than during one.

## Auto-update

- Updates are fetched from `https://github.com/dev-j33zy/Jockey-Studio/releases/latest`.
- Version tags are compared with semver (a leading `v` is stripped). The update package is the release's `-setup.exe` asset — the Inno Setup installer, matched by that suffix so the portable `.exe` on the same release can never be mistaken for it.
- Flow: silent check on launch → bottom-right bubble → updater dialog with the release notes → **Install Now** downloads the installer, hands it to Windows (UAC), the app closes, and the setup upgrades the install in place and relaunches it.
- The app must be installed, not run as a portable copy: the app is in Program Files, so the update is a reinstall, which needs elevation. A portable build still detects releases, and installing from that prompt is how you move to the installed version.
- Manual check: **Help → Check for Updates**, or **Help → About → Updates** tab.

## Development

Prerequisites: .NET 8 SDK (Windows).

```
dotnet run --project src-wpf\JockeyStudio.Wpf    # run the desktop app in dev mode
dotnet build src-wpf\JockeyStudio.Wpf\JockeyStudio.Wpf.csproj -c Debug
```

## Structure

```
src-wpf/
  JockeyStudio.Wpf/           .NET 8 / WPF app (NAudio)
    Controls/                 tile cards, top bar, library drawer, settings/about/update dialogs
    Engine/                   deck player (WASAPI), auto-mix, looping, device library, updater, persistence
    Helpers/                  app preferences, theme manager
    Themes/                   colors (dark/light) and control styles
installer/jockeystudio.iss   Inno Setup script: install layout, shortcuts, installer name
.github/workflows/            CI: publish + attach release assets on v* tags
CHANGELOG.md                  release notes
```

Engine settings (auto-mix amount, gate, attack/release/hold, default device) live in the persisted app state.

## License

Copyright (c) 2026 dev-j33zy.
