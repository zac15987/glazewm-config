# glazewm-config

[繁體中文](README.md) | **English**

A ready-to-use **GlazeWM + Zebar** setup (a tiling window manager for Windows), plus notes from evaluating tiling WMs.
Tuned for daily work with many windows and Traditional Chinese input methods.

🌐 **Website: [zac15987.github.io/glazewm-config](https://zac15987.github.io/glazewm-config/?lang=en)** (features, tiling demo, interactive shortcut keyboard, install steps)

> Requirements: Windows 10/11, [GlazeWM](https://github.com/glzr-io/glazewm) 3.10.x (Zebar is installed with it).
> Don't install it on production-line industrial PCs: the WM hooks window events and can interfere with fullscreen or always-on-top HMI windows.
>
> The cheat sheet has an English version; the other docs (setup guide, changelog, design notes) are in Chinese. The commands in them work as-is.

---

## Features

### GlazeWM config (`glazewm/config.yaml`)

- **Gapless tiling**: no gaps between windows or at the screen edges; the top 40px is kept for the status bar.
- **Lots of floating rules**: apps that don't tile well float automatically, so tool windows, dialogs and fixed-size windows don't get squeezed into the grid:
  - 3D / CAD: Blender, Unreal Editor, FreeCAD, Plasticity, eDrawings, Substance
  - EDA: LTspice
  - Industrial / robotics / vision: FANUC ROBOGUIDE, Delta ASDA Soft, LedCenterM, MVS
  - Office, Adobe (Photoshop, Illustrator, After Effects, Premiere Pro…; Acrobat stays tiled)
  - Remote desktop / VMs: AnyDesk, DeskIn, UltraVNC, VirtualBox
  - Others: LINE, MATLAB, OBS, game launchers (Steam, Epic, EA, Ubisoft), common small utilities
- **Ignore rules**: games (borderless windows would otherwise get tiled), NVIDIA Overlay.
- **Visual Studio main window forced to tile**: GlazeWM treats VS's startup window as floating; it's switched back to tiling once a solution loads.
- **Community rules (~190)**: converted from the komorebi community's per-app rule set, covering dialogs, splash screens and floating tool windows of many apps.
  Rules that misfire in this environment are excluded (the Fork main window, the PowerToys Command Palette focus issue).
- **`Alt+Enter` opens Windows Terminal**, `cursor_jump: window_focus` (the cursor follows keyboard focus changes), `focus_follows_cursor` (on trial).

### Zebar status bar (`zebar/my-bar/`)

- Based on the Zebar starter `with-glazewm`: workspaces, clock, network, CPU, memory, battery, weather.
- **New-workspace button**: the `+` at the end of the workspace list jumps to the first unused workspace among 1–9 (it disappears again if you leave it empty).
  If you rename workspaces, update `WORKSPACE_NAMES` in `main.html` too.
- **Input method indicator**: shows the current IME and its Chinese/English mode, updated within ~0.2 s.

  | Shows | Meaning |
  |---|---|
  | `⌨ 注 中` / `⌨ 注 英` | Zhuyin (Bopomofo), Chinese / English mode (toggle with `Shift`) |
  | `⌨ 倉 中` / `⌨ 倉 英` | Cangjie |
  | `⌨ EN` | English keyboard (switch language with `Alt+Shift` or `Win+Space`) |

  Zebar's built-in keyboard provider only knows the language, so `tools/ime-watch` (C#, ~7 KB, no extra runtime)
  reads the state through TSF and IMM32. Implementation notes: [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md) (Chinese).
- **System tray**: the `<` button at the far right of the bar expands all tray icons to the left and collapses 3 s after the mouse leaves,
  so with the taskbar on auto-hide you don't need `Win` to reach the tray. Left click, right click and double click work as on the taskbar; icons are sorted by tooltip.
  At the top of `main.html` (regexes matched against the tooltip): `PINNED_TRAY` is always shown, `HIDDEN_TRAY` is never shown.
  If an app exits without removing its icon (e.g. it was killed), Zebar keeps showing it; the bar detects such dead icons when the tray opens or on hover and hides them; the `<` tooltip lists what was hidden.
  Zebar 3.3 misses some apps' icons (e.g. NVIDIA); that's a Zebar limitation ([zebar#287](https://github.com/glzr-io/zebar/issues/287)). Use `Win+B` to reach the Windows tray for those.
- A custom widget pack, so Zebar updates won't overwrite it.

### Tools (`tools/`)

- `komorebi_to_glazewm.py`: converts the [komorebi community rules](https://github.com/LGUG2Z/komorebi-application-specific-configuration) into GlazeWM `window_rules`.
  It only rewrites the marked block in the config, leaving hand-written rules alone; `EXCLUDE` / `EXCLUDE_RULES` drop rules that don't fit.
- `ime-watch/ime-watch.cs`: data source for the input method indicator.
- `glazewm-launcher/glazewm-launcher.cs`: for autostart. Waits for the taskbar before starting GlazeWM (it crashes if started too early) and retries on failure.

---

## Quick start

Full steps (with a checklist and uninstall instructions): **[docs/setup-new-machine.md](docs/setup-new-machine.md)** (Chinese). Short version:

```powershell
git clone git@github.com:zac15987/glazewm-config.git
cd glazewm-config
winget install --id glzr-io.glazewm -e

# Config files (put them in place before starting GlazeWM)
New-Item -ItemType Directory -Force "$env:USERPROFILE\.glzr\glazewm", "$env:USERPROFILE\.glzr\zebar" | Out-Null
Copy-Item .\glazewm\config.yaml "$env:USERPROFILE\.glzr\glazewm\config.yaml" -Force
Copy-Item .\zebar\my-bar "$env:USERPROFILE\.glzr\zebar\my-bar" -Recurse -Force
Copy-Item .\zebar\settings.json "$env:USERPROFILE\.glzr\zebar\settings.json" -Force

# IME indicator (the exe isn't in git; build it with the csc that ships with .NET Framework)
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe `
  /out:"$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe" .\tools\ime-watch\ime-watch.cs

Start-Process "C:\Program Files\glzr.io\GlazeWM\glazewm.exe"
```

> ⚠ The ime-watch path in `zebar/my-bar/zpack.json` and `main.html` is hard-coded as `C:/Users/Peanut/...`.
> If your user folder is different, replace it; the command is in [setup-new-machine.md step 4-1](docs/setup-new-machine.md#4-1-修正寫死的使用者路徑重要).

Also recommended: start GlazeWM automatically at login and set the taskbar to auto-hide (setup guide steps 7 and 8).

---

## Shortcuts

The full list (including Zebar controls and Windows 11 productivity shortcuts) is in the **[cheat sheet PDF](docs/cheatsheet.en.pdf)**, two A4 landscape pages ready to print. The most used ones:

| Keys | Action |
|---|---|
| `Alt + H/J/K/L` | Focus the window left/down/up/right |
| `Alt + Shift + H/J/K/L` | Move the window left/down/up/right |
| `Alt + 1~9` | Switch workspace |
| `Alt + Shift + 1~9` | Send the window to workspace N |
| `Alt + Shift + Space` | Toggle floating ↔ tiling |
| `Alt + U/P`, `Alt + I/O` | Adjust width / height |
| `Alt + Shift + P` | Pause / resume GlazeWM |

---

## Adapting it to your setup

- **Add floating rules**: the "custom: apps that shouldn't tile" block in `glazewm/config.yaml`. Rules match the process name without `.exe`;
  check the real name first with `Get-Process | ? MainWindowHandle -ne 0 | Select Name, MainWindowTitle`.
- **Update the community rules**:

  ```powershell
  curl.exe -sL https://raw.githubusercontent.com/LGUG2Z/komorebi-application-specific-configuration/master/applications.json -o applications.json
  python tools\komorebi_to_glazewm.py applications.json "$env:USERPROFILE\.glzr\glazewm\config.yaml"
  & "C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe" command wm-reload-config
  ```

- **Other input methods**: `IME_LABELS` in `zebar/my-bar/main.html` only lists Zhuyin, Cangjie and Quick; other IMEs show the first two characters of their description.

---

## Known limitations

- No session / layout restore: after a reboot, windows don't return to their workspaces or positions.
- **Don't use `Alt+Shift+E` to pause**: windows on other workspaces stay hidden and aren't managed after a restart; they have to be closed and reopened. Use `Alt+Shift+P` to pause.
- Community rules that match English window titles don't apply under a Chinese Windows UI.
- The community rules ignore the standard dialog class `#32770`: small tools whose main window is a dialog are ignored too and can't be tiled.
- Switching IMEs with `Alt+Shift` shares modifiers with GlazeWM's `Alt+Shift+X` bindings; watch out for accidental switches.

---

## Docs

In Chinese, except the cheat sheet.

| Doc | Contents |
|---|---|
| [docs/setup-new-machine.md](docs/setup-new-machine.md) | Setting up a new machine, checklist, uninstall |
| [docs/tiling-wm-comparison.md](docs/tiling-wm-comparison.md) | GlazeWM / komorebi / FancyWM / FancyZones comparison and why GlazeWM |
| [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md) | Design, APIs and pitfalls of the IME indicator |
| [docs/cheatsheet.en.pdf](docs/cheatsheet.en.pdf) | Shortcut cheat sheet in English (two A4 landscape pages: GlazeWM + Zebar, Windows 11); source `docs/cheatsheet.en.html`. Chinese: [cheatsheet.pdf](docs/cheatsheet.pdf) |
| [CHANGELOG.md](CHANGELOG.md) | Changelog |
| [CLAUDE.md](CLAUDE.md) | Maintenance workflow and known behavior (for Claude Code, readable by humans too) |

### Evaluation summary

| | GlazeWM | komorebi | FancyWM |
|---|---|---|---|
| License | GPL-3.0 | Paid for work use | PolyForm Perimeter (OK for work) |
| Control | Keyboard-first (i3-style) | Keyboard / CLI | Mouse + keyboard |
| Config | YAML | JSON + CLI | GUI |
| Verdict | **Chosen** | When you need deep scripting | Fallback |

---

## Repo layout

```
glazewm/config.yaml          GlazeWM config → %USERPROFILE%\.glzr\glazewm\config.yaml
zebar/settings.json          Zebar startup settings → %USERPROFILE%\.glzr\zebar\settings.json
zebar/my-bar/                Custom status bar → %USERPROFILE%\.glzr\zebar\my-bar\
tools/komorebi_to_glazewm.py Community rule converter
tools/ime-watch/             IME indicator data source (C#)
tools/glazewm-launcher/      Autostart launcher (C#)
docs/                        Docs and the website
```

The config files in the repo are **copies**; GlazeWM / Zebar actually read the files under `%USERPROFILE%\.glzr\`.

---

## License

Copyright (C) 2026 zac15987

Licensed under the [GNU General Public License v3.0](LICENSE).

`glazewm/config.yaml` and `zebar/my-bar/` are based on the GlazeWM and Zebar templates (both GPL-3.0);
the community rules come from komorebi-application-specific-configuration (MIT). See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
