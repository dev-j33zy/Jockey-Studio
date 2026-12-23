# Release Notes

All notable changes to Jockey Studio are documented here. Releases are published to GitHub, and the updater dialog shows each release's notes fetched from GitHub.

## 0.2.9 — 2026-12-23

Consistent tile zoom, adaptive deck actions, and a more discoverable, accessible experience.

- **Uniform tile zoom** — tiled decks scale in both width and height; corrected grid spacing keeps card borders and shadows intact, and drag-reorder geometry follows the scaled tiles.
- **Adaptive deck actions** — when a tile's controls no longer fit, Loop, Auto-Play and Volume stay visible while secondary actions move into a three-dot menu. All actions remain visible when they fit.
- **Discoverable import and search** — import media from the top bar and empty states; unmatched searches explain the result and offer clear, close and Escape actions.
- **Working fade defaults** — fade settings apply to existing and newly created decks. Fade-out runs during the final configured seconds of the final finite playthrough; endless loops do not fade automatically.
- **Accessibility and operation feedback** — improved Light Mode contrast, named deck controls and slider focus indicators, plus visible update/install errors and summaries for partially failed imports.

## 0.2.8 — 2026-12-20

More precise held seeking and a window size that stays remembered.

- **Smooth seek dragging** — hold and drag the playhead to scrub through a track; it follows the pointer continuously and seeks to the exact release position in both tiled and List View.
- **Accurate seek targeting** — clicks and drags use the seek track's actual thumb travel, aligning the playhead with the cursor instead of an estimated slider width.
- **Remembered window size** — the app saves its normal window dimensions and restores them on the next launch, clamped to the available work area.

## 0.2.7 — 2026-10-26

More reliable timestamp seeking, smoother volume changes, and dropdowns that stay visible.

- **Clean timestamp seeking** — seeking flushes queued device audio and resets the resampler so notes from the previous playhead position are not heard after a jump. Playback stays paused when seeking from a paused state.
- **Faster, smoother volume control** — reduced the WASAPI output buffer to 10 ms and ramped gain over 12 ms for responsive, click-free slider adjustments.
- **Adaptive deck dropdowns** — Loop, Volume, and Output Device controls open above or below their trigger based on available space, staying within the deck scroll area instead of being clipped by the top bar or window edge.
- **Reliable dropdown dismissal** — in-window dropdowns close when clicking elsewhere and the window safely handles clicks that originate on text.

## 0.2.6 — 2026-10-20

Auto-Play sequencing, Auto-mix compatibility, and clearer toggle controls.

- **Auto-Play sequencing** — enable Auto-Play globally and mark individual decks to advance to the next enabled deck in order when a track finishes naturally. Deck order is respected; sequencing does not wrap after the last eligible deck.
- **Auto-Play and Auto-mix** — decks marked for Auto-Play are excluded from Auto-mix ducking and auto-pause/resume, so Auto-mix cannot restart them after the active music ends.
- **Persistent Auto-Play settings** — the global toggle is remembered between launches, and per-deck Auto-Play selections are saved with sessions and playlists.
- **State-aware Auto-Play tooltips** — the top-bar toggle and deck controls in both tiled and List View report “Auto-Play Enabled” or “Auto-Play Disabled”.

## 0.2.5 — 2026-10-07

Compact List View, more reliable seeking, and clearer deck controls.

- **List View** — switch between tiled decks and compact stacked rows from the View menu; the choice is remembered. Rows include playback, seeking, metadata and deck controls, and can be reordered by dragging.
- **More reliable seeking** — clicking either seeker jumps directly to the requested timestamp, even during active playback or repeated clicks. Seeking keeps the play/pause state unchanged; empty-deck seekers start at the left edge.
- **List seeker hover time** — hovering the list seeker displays the timestamp at the pointer.
- **Deck control tooltips** — tile-view Loop and Auto-mix buttons now identify themselves on hover.
- **List layout refinements** — fixed the Remove button alignment and positioned metadata with the row controls.

## 0.2.4 — 2026-10-07

Seeking during playback now follows the most recent click, and update notifications compare versions strictly.

- **More reliable seeking** — clicks made while the audio pipeline is restarting are remembered; playback resumes at the latest requested position instead of an earlier seek.
- **Accurate update checks** — an update is offered only when both the installed and release versions parse as `major.minor.patch` and the release version is greater. The dialog labels the current and available versions.
- **Robust slider values** — slider converters handle common numeric value types, not just `double`.
- **Preserve settings-only state** — saved non-default settings remain restorable even when no decks or media are present; automix hold state is cleared during deck restoration.

## 0.2.3 — 2026-09-28

Sliders respond where you click, the volume button says what it is set to, and an update clears out the old 0.1.x app so the shortcuts point at this one.

- **Click a slider to jump to that point** — clicking the bar used to nudge the value by one `LargeChange` step, because the track is drawn as two transparent `RepeatButton`s bound to `Slider.Increase`/`DecreaseLarge`. This now works on the seek bar, all five auto-mix and fade sliders in Settings, and the volume fader.
- **Volume level on hover** — the volume button reports the level its deck is playing at, and stops doing so while the volume modal is open, where the level is already on screen.
- **Updates clear the 0.1.x app** — the old Tauri build was a separate per-user product with its own install folder, shortcuts and Programs entry, and it shares no AppId with this installer, so an update could never supersede it. A machine that ran 0.1.x was left with two "Jockey Studio" entries in the Start menu and in Add/Remove Programs, and the stale one kept launching the old app even after a successful update. Installing any current release now removes those leftovers for every account on the machine, so one install leaves one shortcut and one Programs entry. Your settings and deck data are untouched.

## 0.2.2 — 2026-09-27

The app is installed again, and the update loop that came with the portable build is fixed.

- **Windows installer** — releases now ship `JockeyStudio_<version>_x64-setup.exe` (Inno Setup) instead of a bare executable. It installs to `C:\Program Files\Jockey Studio` for all users, adds a Start Menu shortcut (plus an optional desktop shortcut) and an Add/Remove Programs entry, and installs over an existing copy. Installing and updating both ask for UAC approval.
- **Auto-update fixed** — 0.2.0 and 0.2.1 updated by copying the new executable over the running one from a generated `.cmd`. The copy failed silently whenever the app's path contained a space, so the update never landed and the update prompt came back on every launch. Updates now download the installer, hand it to Windows, and let it upgrade the install and relaunch the app.
- **Safer update payload** — the updater now only accepts a `-setup.exe` release asset, so a portable build or any other `.exe` on a release can no longer be mistaken for the installer and copied over the running app.
- **CI guards** — the release workflow now fails if the built setup's filename does not match the tag being released, or if `CHANGELOG.md` has no section for that version.

**To get 0.2.2**, download `JockeyStudio_0.2.2_x64-setup.exe` from the releases page and run it. Version 0.2.0 and 0.2.1 cannot update themselves from a path containing a space, so this one release has to be installed by hand; in-app updates work from then on. The portable `.exe` still runs fine if you prefer it, but only the installed copy can update itself.

## 0.2.1 — 2026-09-27

Polish and packaging follow-ups to the 0.2.0 WPF rewrite.

- **Mouse-wheel volume faders** — the mouse wheel over a deck's volume fader now nudges its level (wheel up raises), so a fader can be set without dragging it; the wheel no longer scrolls whatever is behind the fader.
- **App icon** — the Jockey Studio icon is now embedded in the executable and shown in the window, Settings and About, replacing the default WPF icon.
- **Space-free release asset** — the published installer is `JockeyStudio_<version>_x64.exe` (no spaces), which is what CI names the asset and what the in-app updater expects.
- **Automated releases** — pushing a `v*` tag now builds the self-contained executable and publishes it to GitHub Releases with the matching section of this file as its release notes; installers are no longer tracked in the repository.
- **App identifier** — settings and state now live under `com.jockeystudio.app`. **Note:** installs that were on `com.cjaycapillo.jockeystudio` start with default settings; the old folder can be deleted once the new layout looks right (see the README for paths).
- **README** — corrected copyright and the cleanup steps for machines still carrying a 0.1.x Tauri/Rust install.

## 0.2.0 — 2026-09-24

Native WPF rewrite (Windows).

- **Native WPF rewrite** — the desktop app is now a .NET 8 / WPF (NAudio) Windows app, replacing the Tauri + React + Rust core. No WebView2 runtime, lower memory footprint, native rendering.
- **Feature parity** — multi-deck mixing, per-deck volume/mute/fades/loop/output device, auto-mix ducking with fade-pause/resume, drag & drop loading and reordering, playlists, themes, full screen and zoom all carry over to the rewrite.
- **Media library + new deck UX** — a top bar with icon-only New Deck / Library buttons and a sliding media library drawer; Settings, About, What's New and Check for Updates moved to menu-driven windows.
- **Live loop switching** — changing a deck's loop mode while it plays no longer tears down the pipeline; the current playthrough becomes #1 of the new selection in place.
- **Cleaner popups** — loop, volume and output device modals close when they lose focus and switch cleanly when another control is clicked (one modal at a time across all decks).
- **Loop dropdown polish** — aligned `Off / Endless / 2×–5×` items with the repeat badge kept on the deck's loop button as the active-mode indicator.
- **Self-contained installer** — distributed as a self-contained single-file `JockeyStudio_<version>_x64.exe`; the updater replaces the executable in place and relaunches.

## 0.1.2 — 2026-09-16

Windows and macOS installers, built on CI.

- **Windows: WebView2 bundled** — the NSIS installer now embeds the WebView2 bootstrapper and provisions the runtime silently during setup, so Windows no longer requires a separately installed WebView2 runtime.
- **Windows: correct DLL bundling** — release builds now target `x86_64-pc-windows-gnu` so `WebView2Loader.dll` is bundled with the executable.
- **macOS** — refreshed Apple Silicon (aarch64) `.dmg` from CI.

## 0.1.1 — 2026-09-16

Self-update on macOS, default output device setting, and playback/reorder refinements.

- **Self-update on macOS** — in-app updates now work on macOS via `.dmg`: download, mount, swap the `.app` into `/Applications`, and relaunch.
- **Default device output** — a default output device can be set in **Settings** (`System Default` or any device); decks follow it unless given a specific output, and per-deck picks persist until the deck is removed.
- **Drag-to-any-position reorder** — dragging a deck by its header can now move it to any position, not just within the same row.
- **Seeker accuracy + start-position resume** — the seeker tracks precisely and playback resumes from the deck's stored position (live pos handled separately from the stream position).
- **Deck-level loop mode** — loop repeats (off / endless / repeat 2–5×) are per deck; changing one deck no longer affects the others, and counted loops fade in each new playthrough.
- **Cross-platform installer CI** — GitHub Actions builds Windows (NSIS `.exe`) and macOS (Apple Silicon `.dmg`) and attaches both to versioned releases.

## 0.1.0 — 2026-09-16

Initial release.

- Multi-deck mixing on floating tiles, each with its own volume, mute, fades, loop and output device.
- Native per-deck device routing via rodio, with the full layout and settings persisted between sessions.
- Auto-mix (vMix-style ducking) with configurable amount, gate, attack/release/hold.
- Drag & drop file loading and deck reordering; browser mode for development.
- In-app auto-update (Windows) with silent check, bubble, and one-click installer update with relaunch.