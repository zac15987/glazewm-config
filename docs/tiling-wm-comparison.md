# Windows 平鋪視窗管理器比較

評估日期：2026-12-04～05。GitHub 數字查詢於 2026-12-05。
結論：**選 GlazeWM**，FancyWM 為備案，komorebi 只在需要深度腳本控制時考慮。

---

## 總表

| | **GlazeWM** | **komorebi** | **FancyWM** | PowerToys FancyZones |
|---|---|---|---|---|
| 類型 | 自動平鋪（i3 風格） | 自動平鋪（BSP 等多種版面） | 動態自動平鋪 | 手動分區（不會自動平鋪） |
| 語言 | Rust | Rust | C#（WPF） | C++ |
| 授權 | **GPL-3.0** | Komorebi License（改自 PolyForm Strict） | PolyForm Perimeter 1.0.1 | MIT |
| 工作用 | ✅ 免費 | ❌ 需付費訂閱 | ✅ 免費（只禁止做競品） | ✅ 免費 |
| GitHub 星數 | 13.1k | 15.4k | 1.3k | （PowerToys 整體 141k） |
| 最新版本 | v3.10.1（2026-03-21） | v0.1.41（2026-05-03） | v2.19.0（2026-03-14） | v0.102（2026-12-01） |
| 最近 push | 2026-06-20 | 2026-11-29 | 2026-09-21 | 2026-12-04 |
| 操作 | 鍵盤為主 | 鍵盤 / CLI（需搭配 whkd 或 AHK 綁鍵） | 滑鼠＋鍵盤（兩段式快捷鍵） | 滑鼠拖曳（Shift 拖到分區） |
| 設定 | YAML | JSON + CLI | GUI，幾乎免設定 | GUI 版面編輯器 |
| 上手難度 | 中 | 高 | 低 | 最低 |
| 可程式化 | 中：CLI + IPC（WebSocket），可 query 視窗樹 | 強：CLI 功能最完整 | 弱 | 無 |
| 視窗規則 | `window_rules`（程序／類別／標題，equals / regex） | 最完整，且有社群維護的 228 個程式規則庫 | 只能逐一手動切浮動 | — |
| 狀態列 | Zebar（HTML/JS widget，可自訂） | komorebi-bar | 無 | 無 |
| macOS | ✅ v3.10 起支援 | 另有 macOS 版（另需授權） | ❌ | ❌ |
| 工作階段還原 | ❌（社群工具 rallypoint 可還原 workspace 與狀態，不含分割排版） | 未查證 | ❌ | PowerToys Workspaces 可一鍵開一組程式 |

---

## 各自的優缺點

### GlazeWM（採用）

**優點**
- GPL-3.0，公司電腦可以合法免費使用。
- i3 風格的鍵盤操作在論壇上評價最好，新手推薦度最高。
- `window_rules` 夠用：可用程序名稱、視窗類別、標題（含 regex）決定浮動／忽略／平鋪；**標題改變時會重新套用規則**（VS 主視窗靠這點才能平鋪）。
- CLI / IPC 可以 query 完整的視窗樹（workspace → split → `tilingSize`），寫外部工具或驗證很方便。
- 內建 Zebar 狀態列，widget 是 HTML/JS，可以加自己的 provider 或用 `shellSpawn` 接外部程式（本 repo 的輸入法指示器就是這樣做）。

**缺點（實際踩到的）**
- 沒有「平均分配所有視窗大小」的指令，只有 `size` / `resize`。
- 會把 VS 啟動時的視窗判定為浮動，要額外寫規則。
- `wm-exit` 不會還原其他 workspace 上被 cloak 的視窗。
- 沒有工作階段／排版還原。
- 最近一次 push 是 2026-06，更新步調比 komorebi 慢。

### komorebi

**優點**
- 功能與可調性最強：多種版面、規則、CLI 控制最完整。
- 社群維護 `komorebi-application-specific-configuration`（MIT），228 個程式的規則。
  本 repo 已用 `tools/komorebi_to_glazewm.py` 把它轉成 GlazeWM 規則。
- 維護最活躍（2026-11 仍有 push）。

**缺點**
- **授權**：個人免費，**工作用需付費**（Individual Commercial Use License；查到的價格是月 $15 / 年 $165，可能是舊資料）。在公司管理的電腦上開機會跳授權提醒。
- 上手門檻最高；快捷鍵要另外靠 whkd 或 AutoHotkey 綁定。
- 授權不允許再散布，也不允許修改／衍生作品，不能 fork 來改。

### FancyWM

**優點**
- 幾乎零設定，有 GUI；開關視窗時動態產生版面。
- 滑鼠照常可用（拖曳重排），最貼近 Windows 原生操作，適合 3D 軟體這類滑鼠重度工作。
- C# / WPF 寫的，熟 C# 的話讀原始碼很順。
- 授權 PolyForm Perimeter：除了做競品，其他用途（含工作）都允許。

**缺點**
- 客製化最少：不能寫規則，遇到不合的程式只能逐一手動切成浮動。
- 不能外部腳本控制。
- 社群規模小很多（1.3k 星）。

### PowerToys FancyZones

- 不是平鋪 WM：只是預先畫好分區，把視窗拖進去（或用快捷鍵吸附）。不會自動排版。
- 與其他程式衝突最少，適合「只想要分割畫面」的需求。
- 搭配 PowerToys Workspaces 可以一鍵開一組程式並放到指定位置；但跟 GlazeWM 同時用時，位置會被平鋪覆蓋。

---

## 為什麼選 GlazeWM

1. **工作電腦能合法免費使用**：直接排除 komorebi（除非付費）。
2. **規則系統夠用**：這台電腦有大量浮動視窗很多的軟體（UE5、Blender、FreeCAD、ROBOGUIDE、Office、Adobe、LTspice…），需要用規則整批處理；FancyWM 做不到。
3. **可以驗證、可以擴充**：CLI `query windows / workspaces` 讓每次改規則都能用指令確認結果；Zebar 的 `shellSpawn` 讓狀態列能接自己寫的 C# 小工具。
4. **社群規則可以借用**：komorebi 的社群規則庫能轉成 GlazeWM 格式，補上「GlazeWM 沒有通用規則清單」的缺口。

**FancyWM 是備案**：如果日後發現純鍵盤操作跟 3D 軟體的滑鼠工作衝突太大，就換 FancyWM。

---

## 其他平台（未實際評估，僅供參考）

| 平台 | 常見選擇 |
|---|---|
| Linux X11 | i3（入門最多人推薦） |
| Linux Wayland | Sway（i3 相容）、Hyprland（動畫華麗、社群活躍）、niri（橫向無限捲動，寬螢幕適合） |
| macOS | AeroSpace（i3 風格）、yabai、GlazeWM（v3.10 起） |

---

## 參考來源

- GlazeWM：https://github.com/glzr-io/glazewm
- komorebi：https://github.com/LGUG2Z/komorebi 、授權說明 https://komorebi.lgug2z.com/about/licensing/
- komorebi 社群規則：https://github.com/LGUG2Z/komorebi-application-specific-configuration
- FancyWM：https://github.com/FancyWM/fancywm （LICENSE：PolyForm Perimeter 1.0.1）
- PowerToys：https://github.com/microsoft/PowerToys 、Workspaces https://learn.microsoft.com/windows/powertoys/workspaces
- rallypoint（GlazeWM 工作階段還原）：https://github.com/CLBRITTON2/rallypoint
