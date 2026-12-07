# Changelog

本專案的重要變更。日期為 commit 日期，格式參考 [Keep a Changelog](https://keepachangelog.com/zh-TW/1.1.0/)。

## 2026-12-07

### Added
- **首頁提示**：Claude Code 貼圖片的 `Alt+V` 被 GlazeWM 攔走時，改綁 `chat:imagePaste` 到 `Alt+Shift+V`。`7bb8f84`
- **排版技巧**：Cheat Sheet（中英）與首頁加入「三欄改成左一、右上下」的操作（焦點中間 `Alt+V`，再焦點右邊 `Alt+Shift+H`）。`7bda7c6`
- **英文版**：首頁右上角可切換中文 / English（記住選擇，也可用 `?lang=en` 直接開英文版）；新增 `README.en.md` 與英文版 Cheat Sheet（`docs/cheatsheet.en.html` / `.pdf`），英文模式的首頁會連到英文版。`8a68bc3`

### Changed
- 首頁「快速開始」的指令改用變數縮短，步驟 3、4 改為整列寬，桌面寬度下不再出現捲軸。`e1d0a0d`

### Fixed
- **系統匣殘留圖示**：程式結束時沒移除圖示（例如 PowerToys 退出後、被強制結束的程式），Zebar 會一直顯示到重啟。現在啟動 5 秒後與每次展開時會逐一檢查（只送滑鼠移動訊息，等同滑鼠經過）：曾經能操作、之後送動作失敗的圖示就藏起來，`<` 的滑鼠提示會列出來；同 GUID 的程式重新啟動後會再出現。Windows 自己的音量、Windows 安全性圖示在 Zebar 本來就無法操作，不會被誤藏。`6509d43`
- **開機自動啟動**：排程工作登入時啟動 GlazeWM 失敗，原因有兩個：
  1. `glazewm.exe` 宣告了 `uiAccess="true"`，排程工作直接執行會失敗 `0x800702E4`（ERROR_ELEVATION_REQUIRED），必須 ShellExecute。
  2. 登入當下工作列還沒建立時啟動，GlazeWM 會立刻崩潰（`ucrtbase.dll`、`0xc0000409`）；explorer 代開、rundll32 都一樣。
  新增 `tools/glazewm-launcher`（C#，無額外 runtime）：等工作列出現後再以 ShellExecute 啟動，並觀察 15 秒、失敗自動重試，
  系統較慢的電腦也不用猜延遲秒數；過程記錄在 `%USERPROFILE%\.glzr\glazewm\launcher.log`。
  已依舊步驟設定的電腦，重新執行 `docs/setup-new-machine.md` 第 7 步即可（`Register-ScheduledTask` 前先 `Unregister-ScheduledTask GlazeWM -Confirm:$false`）。`8ab41d9`

## 2026-12-06

### Added
- **網站**：GitHub Pages 首頁 `docs/index.html`（平鋪示範動畫、狀態列導覽、互動快捷鍵鍵盤、快速開始、比較表、文件連結）。
- **Zebar**：workspace 列尾的 `+` 按鈕，切到第一個沒在用的空 workspace。
- **Zebar**：系統匣按鈕 `<`（`systray` provider），點擊後在狀態列往左展開圖示、滑鼠離開 3 秒自動收起；
  圖示支援左鍵／右鍵／雙擊／中鍵。可用 `PINNED_TRAY` 讓特定圖示常駐、`HIDDEN_TRAY` 隱藏特定圖示。
  Zebar client 從 `zebar@3.0` 升到 `zebar@3.3`（`systray` provider 需要）。

### Changed
- **Cheat sheet**：改為可列印的 `docs/cheatsheet.pdf`（原始檔 `docs/cheatsheet.html`），A4 橫向兩頁：
  GlazeWM + Zebar 狀態列操作、Windows 11 生產力快捷鍵（電源、截圖、剪貼簿、檔案總管、輸入法、與 GlazeWM 的衝突）。
  移除 `glazewm-cheatsheet.md`。
- **Zebar**：時間改為絕對置中、右側不換行，避免系統匣圖示加入後把 Wi-Fi 名稱與輸入法標籤擠到換行。
- **開機自動啟動**：GlazeWM 改用登入時觸發的排程工作啟動，取代「啟動」資料夾捷徑。
  啟動資料夾要等 Run 機碼的常駐程式（如 TwinCAT `TcSysUI`）都跑完才輪到，實測登入後約 56 秒才啟動；
  排程工作可在登入後數秒內啟動。步驟見 `docs/setup-new-machine.md` 第 7 步。

## 2026-12-05

### Changed
- **GlazeWM**：Adobe Acrobat 從浮動清單移除，改為平鋪（方便與其他視窗並排看 PDF）。
- **Repo 改名**：`tiling-wm-eval` → `glazewm-config`（GitHub 會自動轉址，既有 clone 不受影響；可用 `git remote set-url origin git@github.com:zac15987/glazewm-config.git` 更新）。

### Added
- **授權**：改以 GPL-3.0 開源，新增 `LICENSE`、`THIRD_PARTY_NOTICES.md`、`CHANGELOG.md`。
- **文件**：`docs/setup-new-machine.md`，在新電腦上從零部署的完整步驟（含使用者路徑替換、ime-watch 編譯、開機啟動、工作列自動隱藏、驗證清單、移除）。`6c5fdf5`
- **文件**：`docs/tiling-wm-comparison.md`，GlazeWM / komorebi / FancyWM / FancyZones 比較與選擇理由。`6c5fdf5`
- **Zebar**：輸入法內部的中英模式顯示（注音／倉頡按 `Shift` 切換），例如 `注 中`、`注 英`。`69aea01`
- **Zebar**：顯示目前輸入法（`注`、`倉`、`EN`），由新的 `tools/ime-watch`（C#）提供資料。`74966f0`

### Fixed
- **GlazeWM**：用 `Win+Alt+Space` 開啟 PowerToys Command Palette 後拿不到焦點、要先點一下。
  原因是社群規則以程序名稱忽略 `Microsoft.CmdPal.UI`，已排除該規則。`5f8c808`
- **ime-watch**：Zebar 結束後 ime-watch 會殘留成孤兒程序；改為監看父程序，Zebar 結束 2 秒內一起退出。`74966f0`

## 2026-12-04

### Added
- **CLAUDE.md**：設定檔同步流程、驗證指令、已知行為與坑。`f154d94`
- **Zebar**：自訂狀態列 `my-bar`（以 starter `with-glazewm` 為基礎），加上鍵盤配置（語言）顯示。`79f540f`
- **GlazeWM**：浮動規則，涵蓋 LINE、Office、Adobe、3D/CAD、工控／機器人／視覺、遠端桌面／VM、小工具、MATLAB、OBS、遊戲平台。`339836f`
- **GlazeWM**：忽略規則，涵蓋遊戲（Forza Horizon 6、Watch_Dogs）與 NVIDIA Overlay。`339836f`
- **GlazeWM**：Visual Studio 主視窗強制平鋪（VS 啟動時會被判定為浮動）。`339836f`
- **GlazeWM**：轉換並套用 komorebi 社群規則（約 190 條），新增轉換腳本 `tools/komorebi_to_glazewm.py`。`339836f`
- **GlazeWM**：`Alt+Enter` 改為開啟 Windows Terminal。`c12e275`
- **初版**：平鋪 WM 評估結論、GlazeWM 設定、快捷鍵速查表。`c6f2f76`
  - 間距歸 0（上方保留 40px 給 Zebar）
  - `cursor_jump` 改為 `window_focus`、`focus_follows_cursor` 開啟（試用中）
