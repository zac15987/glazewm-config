# glazewm-config

GlazeWM + Zebar 的個人設定與評估紀錄（Windows 11，單一 1920×1080 螢幕）。

GitHub repo 已由 `tiling-wm-eval` 改名為 `glazewm-config`；本機資料夾仍是 `tiling-wm-eval`（Claude Code 專案記憶綁在這個路徑，不要改）。

## 設定檔同步方向（最重要）

repo 裡的檔案是**複本**，程式實際讀的是 `%USERPROFILE%\.glzr\`：

| repo | 實際位置 |
|---|---|
| `glazewm/config.yaml` | `%USERPROFILE%\.glzr\glazewm\config.yaml` |
| `zebar/my-bar/*` | `%USERPROFILE%\.glzr\zebar\my-bar\*` |
| `zebar/settings.json` | `%USERPROFILE%\.glzr\zebar\settings.json` |
| `tools/ime-watch/ime-watch.cs`（編譯後） | `%USERPROFILE%\.glzr\zebar\my-bar\ime-watch.exe` |
| `tools/glazewm-launcher/glazewm-launcher.cs`（編譯後） | `%USERPROFILE%\.glzr\glazewm\glazewm-launcher.exe`（排程工作 `GlazeWM` 執行它） |

流程：改實際檔案 → 套用並驗證 → 複製回 repo → 使用者要求時才 commit / push。
commit 前用 `diff -q` 確認兩邊一致。

## 開源維護

- 授權 GPL-3.0（`LICENSE`），版權人 `zac15987`。上游來源與 MIT 聲明在 `THIRD_PARTY_NOTICES.md`，新增第三方內容時要一起更新。
- 有使用者可感知的變動時，同步更新 `CHANGELOG.md`（依日期，附 commit hash）與 README 的 Features；`README.en.md` 是英文版，兩份內容要一起改。
- 首頁 `docs/index.html` 有中英切換：靜態文字的英文放在元素的 `data-en`，script 裡的文字用 `L('中文', 'English')`；改文字時兩種語言都要改。有 `data-en` 的元素裡面不能再有 `data-en`（切換是整個 innerHTML 替換）。
- 快捷鍵或 Zebar 操作有變動時，同步更新 `docs/index.html`（GitHub Pages 首頁，快捷鍵在 script 的 `MAP`）、`docs/cheatsheet.html` 與英文版 `docs/cheatsheet.en.html`，並重新產生對應的 PDF（指令在各 html 開頭註解；用 Edge headless，產生後確認仍是 2 頁、沒有內容被切掉，英文較長要特別看第 2 頁中間欄）。
- 這個 repo 會給同事使用：README / docs 不要寫個人機器專屬資訊（Wi-Fi 名稱、帳號等）；寫死的 `C:/Users/Peanut` 路徑只能出現在 zebar 設定與說明替換步驟的地方。

## 套用與驗證

- CLI：`C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe`
- 重新載入：`glazewm.exe command wm-reload-config`（回傳 success 不代表規則如預期，要再查）
- 查視窗狀態：`glazewm.exe query windows`（看 `processName` / `title` / `state.type`）
- 查排版樹：`glazewm.exe query workspaces`
- 改 Zebar 後要重啟 `zebar.exe`（kill 後重新啟動）
- 測試排版時在空的 workspace（例如 9）開 `conhost.exe cmd /k title XXX` 測試視窗，測完關掉並切回原 workspace；會改動使用者畫面的測試先告知

## window_rules 結構

1. 手寫規則：浮動清單、VS 強制平鋪、遊戲 ignore
2. `# >>> komorebi-community-rules` ～ `# <<<`：由 `tools/komorebi_to_glazewm.py` 產生，**不要手改**
   - 來源：LGUG2Z/komorebi-application-specific-configuration（MIT）的 `applications.json`
   - 要排除規則改腳本的 `EXCLUDE` / `EXCLUDE_RULES` 後重新產生

規則比對用的是 process name（不含 `.exe`）；新增前先查實際程序名稱，不要猜。

## 已知行為與坑

- GlazeWM 會在**視窗標題改變時重新套用規則**。VS 啟動視窗會被 GlazeWM 判定為浮動，靠 `devenv` + 標題 ` - Microsoft Visual Studio$` 的 `set-tiling` 規則在載入方案後改回平鋪。
- 社群規則中 Fork 的 ignore 已排除：本機 Fork 主視窗標題就是 `Fork`，會被整個忽略。
- 社群規則中 PowerToys Command Palette（`Microsoft.CmdPal.UI`）的 ignore 已排除：用程序名稱從建立時就忽略，會讓 `Win+Alt+Space` 開啟後拿不到焦點（要先點一下）。保留 GlazeWM 預設的標題比對規則即可。用 `x-cmdpal://` 開啟不會重現，只有快捷鍵會。
- 社群規則中以英文標題比對的（如 `Calculator`、`Control Panel`）在中文介面不會生效。
- 社群規則忽略類別 `#32770`（標準對話框）：主視窗是對話框形式的工控小工具也會被忽略、無法平鋪。
- 輸入法切換快捷鍵是 `Alt+Shift`，與 GlazeWM 的 `Alt+Shift+X` 綁定共用修飾鍵，留意誤切。
- `focus_follows_cursor: true` 仍在試用觀察中。
- 開機自動啟動用排程工作 `GlazeWM`（登入觸發），不用啟動資料夾：啟動資料夾排在 Run 機碼之後，會比 TwinCAT 等常駐程式晚約 1 分鐘。排程工作要關掉預設的 72 小時執行上限、電池限制，優先權設 4。
  排程工作的動作是 `glazewm-launcher.exe`，不能直接開 glazewm.exe，原因有兩個：
  1. glazewm.exe 有 `uiAccess="true"`，CreateProcess 會失敗 `0x800702E4`（ERROR_ELEVATION_REQUIRED, 740），必須 ShellExecute。
  2. 登入當下工作列還沒建立時啟動，GlazeWM 會立刻崩潰（應用程式事件記錄：`ucrtbase.dll`、`0xc0000409`）。explorer 代開、rundll32 ShellExec_RunDLL 都試過，一樣崩潰。
  launcher 等 `Shell_TrayWnd` 出現 + 2 秒後 ShellExecute，再觀察 15 秒、失敗重試最多 5 次；紀錄在 `%USERPROFILE%\.glzr\glazewm\launcher.log`。
  `Start-ScheduledTask` 手動測試時桌面早已就緒，測不出問題；改開機啟動方式**一定要實際重開機驗證**，並看應用程式事件記錄有沒有 glazewm 崩潰。
- Zebar 輸入法指示器（ime-watch）的設計與踩坑全記在 `docs/zebar-ime-indicator.md`，改之前先讀。重點：TSF active profile 是每執行緒各自的；ime-watch 靠監看父程序退出，不能靠 stdout 斷線；main.html 的 JS 語法錯誤會讓整條狀態列空白且沒有錯誤紀錄。
- 用 bash heredoc + Python 寫入含 `\t`、`\n`、`\v` 等反斜線的內容（JS/C#、Windows 路徑）會被轉成真正的控制字元；這類修改優先用 Edit 工具，改完 grep 確認。
- `wm-exit`（`Alt+Shift+E`）不會還原其他 workspace 上被 cloak 的視窗：它們會停在不可見（DWM cloaked=2）且重啟 GlazeWM 後也不受管理，只能關掉重開。需要重啟 GlazeWM 做測試時，先確認其他 workspace 沒有視窗；暫時停用改用 `Alt+Shift+P`。真正重開機不受影響。
- 模擬按鍵（SendInput）無法切換輸入法，也可能在前景視窗打出亂碼；輸入法相關行為請使用者手動驗證。

## 不放進 repo

- 原始對話匯出檔（含 claude.ai 連結）
- `config.default.yaml`、`settings.starter.json`（原始預設的本機備份）
- `applications.json`（已在 `.gitignore`）
