# glazewm-config

**繁體中文** | [English](README.en.md)

一套可直接套用的 **GlazeWM + Zebar** 設定（Windows 平鋪視窗管理器），附 tiling WM 評估紀錄。
針對繁體中文輸入法與多視窗並用的日常工作調整過。

🌐 **網站：[zac15987.github.io/glazewm-config](https://zac15987.github.io/glazewm-config/)**（功能介紹、平鋪示範動畫、互動快捷鍵鍵盤、安裝步驟；可切換中英文）

> 需求：Windows 10/11、[GlazeWM](https://github.com/glzr-io/glazewm) 3.10.x（安裝時會一起裝 Zebar）。
> 請勿安裝在產線機台的工控 PC 上：WM 會攔截視窗事件，可能干擾 HMI 全螢幕或置頂視窗。

---

## Features

### GlazeWM 設定（`glazewm/config.yaml`）

- **無間距平鋪**：視窗之間與螢幕邊緣間距為 0，上方保留 40px 給狀態列。
- **大量浮動規則**：不適合平鋪的程式自動浮動，避免工具視窗、對話框、固定尺寸視窗被切進格子：
  - 3D / CAD：Blender、Unreal Editor、FreeCAD、Plasticity、eDrawings、Substance
  - EDA：LTspice
  - 工控 / 機器人 / 視覺：FANUC ROBOGUIDE、Delta ASDA Soft、LedCenterM、MVS
  - Office、Adobe（Photoshop、Illustrator、After Effects、Premiere Pro…；Acrobat 除外，維持平鋪）
  - 遠端桌面 / VM：AnyDesk、DeskIn、UltraVNC、VirtualBox
  - 其他：LINE、MATLAB、OBS、遊戲平台（Steam、Epic、EA、Ubisoft）、常見小工具
- **忽略規則**：遊戲（無邊框視窗會被平鋪）、NVIDIA Overlay。
- **Visual Studio 主視窗強制平鋪**：GlazeWM 會把 VS 啟動時的視窗判定為浮動，載入方案後自動改回平鋪。
- **社群通用規則（約 190 條）**：從 komorebi 社群維護的程式規則庫轉換而來，處理各程式的對話框、啟動畫面、浮動工具視窗；
  已排除在本環境會誤判的規則（Fork 主視窗、PowerToys Command Palette 焦點問題）。
- **`Alt+Enter` 開啟 Windows Terminal**、`cursor_jump: window_focus`（鍵盤切焦點時游標跟著跳）、`focus_follows_cursor`（試用中）。

### Zebar 狀態列（`zebar/my-bar/`）

- 以 Zebar starter `with-glazewm` 為基礎：workspace、時間、網路、CPU、記憶體、電量、天氣。
- **新增 workspace 按鈕**：workspace 列尾的 `+`，切到 1～9 中第一個沒在用的空 workspace（離開時若沒有視窗會自動消失）。
  workspace 名稱若有改，要同步修改 `main.html` 的 `WORKSPACE_NAMES`。
- **輸入法指示器**：顯示目前輸入法與輸入法內的中英模式，約 0.2 秒內更新。

  | 顯示 | 意思 |
  |---|---|
  | `⌨ 注 中` / `⌨ 注 英` | 注音，中文 / 英文模式（`Shift` 切換） |
  | `⌨ 倉 中` / `⌨ 倉 英` | 倉頡 |
  | `⌨ EN` | 英文鍵盤（`Alt+Shift` 或 `Win+Space` 切換語言） |

  Zebar 內建的 keyboard provider 只能分辨語言，所以另外寫了 `tools/ime-watch`（C#，約 7KB，無額外 runtime）
  透過 TSF 與 IMM32 讀取，實作細節見 [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md)。
- **系統匣**：狀態列最右邊的 `<` 按鈕，點一下往左展開所有系統匣圖示，滑鼠離開 3 秒後自動收起；
  工作列自動隱藏時不用再按 `Win` 叫出工作列。圖示的左鍵、右鍵、雙擊與工作列上相同，依滑鼠提示文字排序。
  `main.html` 開頭可設定（以 tooltip 比對的正規表示式）：`PINNED_TRAY` 永遠顯示、`HIDDEN_TRAY` 不顯示。
  程式結束時沒移除圖示（例如被強制結束）的話，Zebar 會一直留著；展開或滑鼠經過時會偵測並藏起這種失效圖示，`<` 的滑鼠提示會列出被藏起來的圖示。
  Zebar 3.3 抓不到部分程式的圖示（例如 NVIDIA），這是 Zebar 本身的限制（[zebar#287](https://github.com/glzr-io/zebar/issues/287)），可用 `Win+B` 開 Windows 的系統匣。
- 自訂 widget pack，Zebar 更新不會覆蓋。

### 工具（`tools/`）

- `komorebi_to_glazewm.py`：把 [komorebi 社群規則](https://github.com/LGUG2Z/komorebi-application-specific-configuration) 轉成 GlazeWM `window_rules`，
  只改寫設定檔中標記的區塊，手寫規則不受影響；可用 `EXCLUDE` / `EXCLUDE_RULES` 排除不適用的規則。
- `ime-watch/ime-watch.cs`：輸入法指示器的資料來源。
- `glazewm-launcher/glazewm-launcher.cs`：開機自動啟動用。等工作列就緒再啟動 GlazeWM（太早啟動會崩潰），失敗自動重試。

---

## Quick start

完整步驟（含驗證清單與移除方式）見 **[docs/setup-new-machine.md](docs/setup-new-machine.md)**。精簡版：

```powershell
git clone git@github.com:zac15987/glazewm-config.git
cd glazewm-config
winget install --id glzr-io.glazewm -e

# 設定檔（先放好再啟動 GlazeWM）
New-Item -ItemType Directory -Force "$env:USERPROFILE\.glzr\glazewm", "$env:USERPROFILE\.glzr\zebar" | Out-Null
Copy-Item .\glazewm\config.yaml "$env:USERPROFILE\.glzr\glazewm\config.yaml" -Force
Copy-Item .\zebar\my-bar "$env:USERPROFILE\.glzr\zebar\my-bar" -Recurse -Force
Copy-Item .\zebar\settings.json "$env:USERPROFILE\.glzr\zebar\settings.json" -Force

# 輸入法指示器（exe 不在 git 裡，需自行編譯；.NET Framework 內建的 csc 即可）
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe `
  /out:"$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe" .\tools\ime-watch\ime-watch.cs

Start-Process "C:\Program Files\glzr.io\GlazeWM\glazewm.exe"
```

> ⚠ `zebar/my-bar/zpack.json` 與 `main.html` 裡的 ime-watch 路徑寫死為 `C:/Users/Peanut/...`，
> 使用者資料夾不同時要替換，指令見 [setup-new-machine.md 第 4-1 步](docs/setup-new-machine.md#4-1-修正寫死的使用者路徑重要)。

另外建議：開機自動啟動 GlazeWM、工作列設為自動隱藏（步驟見 setup 文件第 7、8 步）。

---

## 快捷鍵

完整列表（含 Zebar 狀態列操作與 Windows 11 生產力快捷鍵）見 **[Cheat Sheet PDF](docs/cheatsheet.pdf)**，A4 橫向兩頁，可直接列印。最常用的：

| 按鍵 | 動作 |
|---|---|
| `Alt + H/J/K/L` | 焦點移到左/下/上/右的視窗 |
| `Alt + Shift + H/J/K/L` | 把視窗往左/下/上/右搬 |
| `Alt + 1~9` | 切換 workspace |
| `Alt + Shift + 1~9` | 把視窗丟到 workspace N |
| `Alt + Shift + Space` | 浮動 ↔ 平鋪 |
| `Alt + U/P`、`Alt + I/O` | 調整寬度 / 高度 |
| `Alt + Shift + P` | 暫停 / 恢復 GlazeWM |

---

## 依自己的環境調整

- **新增浮動規則**：`glazewm/config.yaml` 的「自訂：不適合平鋪的程式」區塊。規則比對的是不含 `.exe` 的程序名稱，
  先用 `Get-Process | ? MainWindowHandle -ne 0 | Select Name, MainWindowTitle` 查實際名稱。
- **更新社群規則**：

  ```powershell
  curl.exe -sL https://raw.githubusercontent.com/LGUG2Z/komorebi-application-specific-configuration/master/applications.json -o applications.json
  python tools\komorebi_to_glazewm.py applications.json "$env:USERPROFILE\.glzr\glazewm\config.yaml"
  & "C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe" command wm-reload-config
  ```

- **其他輸入法**：`zebar/my-bar/main.html` 的 `IME_LABELS` 只列了注音、倉頡、速成；其他輸入法會顯示描述的前兩個字。

---

## 已知限制

- 沒有工作階段 / 排版還原，重開機後視窗不會回到原本的 workspace 與位置。
- **不要用 `Alt+Shift+E` 來暫停**：其他 workspace 上的視窗會停在隱藏狀態、重啟後也不受管理，只能關掉重開。暫停請用 `Alt+Shift+P`。
- 社群規則中以英文標題比對的規則，在中文介面不會生效。
- 社群規則忽略標準對話框類別 `#32770`：主視窗是對話框形式的小工具也會被忽略、無法平鋪。
- 輸入法用 `Alt+Shift` 切換時，與 GlazeWM 的 `Alt+Shift+X` 共用修飾鍵，留意誤切。

---

## 文件

| 文件 | 內容 |
|---|---|
| [docs/setup-new-machine.md](docs/setup-new-machine.md) | 新電腦部署步驟、驗證清單、移除 |
| [docs/tiling-wm-comparison.md](docs/tiling-wm-comparison.md) | GlazeWM / komorebi / FancyWM / FancyZones 比較與選擇理由 |
| [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md) | 輸入法指示器的設計、API、踩過的坑 |
| [docs/cheatsheet.pdf](docs/cheatsheet.pdf) | 快捷鍵速查（A4 橫向兩頁：GlazeWM + Zebar、Windows 11）；原始檔 `docs/cheatsheet.html`；英文版 [cheatsheet.en.pdf](docs/cheatsheet.en.pdf) |
| [CHANGELOG.md](CHANGELOG.md) | 變更紀錄 |
| [CLAUDE.md](CLAUDE.md) | 維護流程與已知行為（給 Claude Code，也適合人看） |

### 評估結論摘要

| | GlazeWM | komorebi | FancyWM |
|---|---|---|---|
| 授權 | GPL-3.0 | 工作用需付費 | PolyForm Perimeter（工作用 OK） |
| 操作 | 鍵盤為主（i3 風） | 鍵盤 / CLI | 滑鼠＋鍵盤 |
| 設定 | YAML | JSON + CLI | GUI |
| 結論 | **採用** | 需要深度腳本控制時 | 備案 |

---

## Repo 結構

```
glazewm/config.yaml          GlazeWM 設定 → %USERPROFILE%\.glzr\glazewm\config.yaml
zebar/settings.json          Zebar 啟動設定 → %USERPROFILE%\.glzr\zebar\settings.json
zebar/my-bar/                自訂狀態列 → %USERPROFILE%\.glzr\zebar\my-bar\
tools/komorebi_to_glazewm.py 社群規則轉換
tools/ime-watch/             輸入法指示器資料來源（C#）
tools/glazewm-launcher/      開機自動啟動 launcher（C#）
docs/                        文件與網站（GitHub Pages）
```

repo 裡的設定是**複本**，GlazeWM / Zebar 實際讀的是 `%USERPROFILE%\.glzr\` 底下的檔案。

---

## License

Copyright (C) 2026 zac15987

本專案以 [GNU General Public License v3.0](LICENSE) 授權。

`glazewm/config.yaml` 與 `zebar/my-bar/` 分別以 GlazeWM、Zebar（皆為 GPL-3.0）的範本為基礎修改；
社群規則來自 komorebi-application-specific-configuration（MIT）。詳見 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
