# Jockey Studio UX Audit

**Baseline date:** 2026-12-23
**Scope:** WPF main window, grid/list deck controls, media library, settings, About/update flows, themes, keyboard interaction, and accessibility signals. This baseline is source-based; it has not been validated through a moderated usability study or a screen-reader session.

This audit is a required UX acceptance standard for future Jockey Studio changes. See [`.github/copilot-instructions.md`](.github/copilot-instructions.md) for the repository rule that applies it to future work.

## Findings

### High priority

#### UX-01 — Playback fade defaults do not reliably affect playback

The Playback settings expose and persist default fade-in and fade-out durations. The engine stored these global values, but deck playback used `Deck.Fades.FadeIn`, which was initialized separately; no playback path consumed `FadeOut`.

- **Impact:** Users can adjust a setting and reasonably expect playback to change, but see no effect.
- **Required outcome:** Apply the configured defaults to existing and newly created decks. Fade-in is used on a fresh playback start. Fade-out is applied during the final configured seconds of the final finite playthrough; endless looping has no natural end to fade.
- **Status:** Implemented — settings now apply to current and new decks; fade-out covers the final configured seconds of the final finite playthrough. Build passes; manual playback verification remains recommended.

#### UX-02 — Light Mode semantic colors fail small-text contrast

The current light palette reuses bright semantic colors from the dark palette. Against white, the warning color is approximately **1.89:1**, the danger color **3.00:1**, and the accent **3.22:1**. Small status/error text should target at least **4.5:1**; normal-sized control text and essential icon states should also be checked against their actual surfaces.

- **Impact:** Warnings, errors, and active states can be difficult to read in Light Mode.
- **Required outcome:** Use light-theme semantic colors that meet contrast targets across panel surfaces, buttons, hover states, and status text.
- **Status:** Fixed — Light Mode semantic colors now meet at least 4.5:1 against the app's `#FFFFFF`, `#F6F7FA`, and `#EAEDF2` surfaces. White text on semantic button fills also meets 4.5:1.

### Medium priority

#### UX-03 — First-run media import is not discoverable

The first launch creates four empty decks, so the “No decks yet” onboarding state is not shown. Browsing for media is available through **File → Open File**; the empty library explains drag-and-drop but has no browse/import action.

- **Impact:** New users can land on empty decks without an obvious primary way to add audio.
- **Recommended outcome:** Provide a visible import action and consistent first-run guidance for browsing and drag-and-drop.
- **Status:** Implemented — media import is available from the top bar, the initial empty-deck state, and the empty media library.

#### UX-04 — Search with no matches looks like a blank failure

Search collapses nonmatching deck cards, but the empty state only checks whether any decks exist. A query with zero matches therefore leaves an empty deck area without explanation. The Find bar also has no explicit clear/close action.

- **Impact:** Users may think their decks disappeared and have no obvious way to recover.
- **Recommended outcome:** Show a no-results state with a clear-search action and support an obvious close/escape behavior for the Find bar.
- **Status:** Implemented — unmatched searches show a clear-search action; the Find bar has clear, close, and Escape-to-close behavior.

#### UX-05 — Icon controls and sliders need stronger accessibility support

Many primary deck actions are icon-only, and the XAML does not provide explicit `AutomationProperties` names. The shared slider style also removes its focus visual.

- **Impact:** Screen-reader users may not get meaningful control names or state; keyboard users may not be able to see which slider has focus.
- **Recommended outcome:** Give controls programmatic names and useful state/value announcements; provide a clearly visible keyboard-focus indicator and verify keyboard operation.
- **Status:** Implemented — deck controls now expose descriptive, state-aware automation names/status; sliders have explicit names and visible keyboard focus rings. Screen-reader and interactive keyboard verification remains recommended.

#### UX-06 — Some operation failures are silent

Update-check errors clear the checking status, installer errors reset the dialog without an explanation, and unsupported files can be skipped during media import without a result summary.

- **Impact:** Users cannot tell whether an operation failed, what caused it, or how to retry.
- **Recommended outcome:** Show concise, actionable failure feedback and summarize partial results for batch operations.
- **Status:** Implemented — manual update-check and installer failures show retry guidance, and partial media imports summarize skipped files. Silent startup update checks remain silent by design.

#### UX-07 — Tile zoom clips card geometry and crowds actions

Grid zoom changed the minimum width without scaling tile height, and the layout panel subtracted a gap from every column, including the outer edge. The five-button footer and row action set also competed for limited space at smaller zoom levels.

- **Impact:** Tiles can be clipped mid-card, breaking their borders and shadows; controls become crowded or hard to use.
- **Required outcome:** Scale grid tiles uniformly in both dimensions, size columns using only inter-column gaps, and show an in-app overflow menu only when the tile's action buttons no longer fit.
- **Status:** Implemented — grid zoom scales cards in both dimensions and the panel accounts only for gaps between columns. All actions stay visible when they fit; on overflow, Loop, Auto-Play, and Volume remain visible while secondary actions move to the three-dot menu. Build passes; visual runtime verification remains recommended.

## UX acceptance checklist for future changes

- The primary action and next step are discoverable, including on first use and in empty/no-result states.
- Interactive controls have clear visible labels or tooltips and meaningful programmatic names; active, disabled, and error states are understandable without relying on color alone.
- Keyboard users can reach and operate controls, see focus, and dismiss transient UI.
- Text and essential control states meet appropriate contrast targets in both themes and across their actual backgrounds.
- Success, progress, empty, partial-success, and failure outcomes are communicated; failures are actionable rather than silently swallowed.
- Destructive or replacing actions are predictable and provide a recovery path where appropriate.
- Settings visibly affect the behavior they describe. Validate them through the user-facing workflow, not only persistence or control values.
- Review relevant open findings in this audit before implementation, avoid regressions, and update this document when a finding is fixed or new UX risk is discovered.
