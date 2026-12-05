# Zebar 輸入法指示器實作紀錄

在 Zebar 狀態列顯示目前的輸入法：`注`（注音）、`倉`（倉頡）、`EN`（英文鍵盤），
以及輸入法內部的中英模式（注音／倉頡按 `Shift` 切換）：`注 中`、`注 英`。
滑鼠移到圖示上會顯示完整名稱（例如 `Microsoft ChangJie · 英文模式`）。

## 架構

```
ime-watch.exe (C#, 常駐)  --stdout 逐行-->  Zebar widget (main.html)  -->  ⌨ 注 中
   每 200ms 讀一次                         zebar.shellSpawn() 接收
```

| 檔案 | 位置（實際） | 角色 |
|---|---|---|
| `tools/ime-watch/ime-watch.cs` | 編譯後放到 `%USERPROFILE%\.glzr\zebar\my-bar\ime-watch.exe` | 讀取目前輸入法並輸出 |
| `zebar/my-bar/main.html` | `%USERPROFILE%\.glzr\zebar\my-bar\main.html` | 啟動 ime-watch、把 ID / 模式對應成顯示文字 |
| `zebar/my-bar/styles.css` | `%USERPROFILE%\.glzr\zebar\my-bar\styles.css` | 中英模式標籤樣式（`.ime-mode-native` / `.ime-mode-alpha`） |
| `zebar/my-bar/zpack.json` | `%USERPROFILE%\.glzr\zebar\my-bar\zpack.json` | `privileges.shellCommands` 允許執行 ime-watch |

## 為什麼不能只用 Zebar 的 keyboard provider

Zebar 內建 `keyboard` provider 只回傳語言代碼（`en-US`、`zh-TW`）。
注音、倉頡都是 `zh-TW` 底下的 TSF（Text Services Framework）輸入法，語言代碼相同，分辨不出來。
所以 `keyboard` provider 只保留作為 ime-watch 失敗時的備援顯示。

## ime-watch 怎麼讀輸入法

每次輪詢做三步：

1. **語言（EN / 中）**：`GetForegroundWindow` → `GetWindowThreadProcessId` → `GetKeyboardLayout(threadId)`
   取得前景視窗的 HKL。這是跨程序讀取，永遠是最新的。HKL 低 16 bit 是語言 ID，`0x0409` 就直接輸出 `hkl:04090409`。
2. **中文時是哪個輸入法**：在**新開的短命 STA 執行緒**裡建立
   `CLSID_TF_InputProcessorProfiles`（`33C53A50-F456-4884-B049-85FD643ECFED`），
   呼叫 `ITfInputProcessorProfileMgr::GetActiveProfile(GUID_TFCAT_TIP_KEYBOARD)` 取得 profile GUID，
   再用 `ITfInputProcessorProfiles::GetLanguageProfileDescription` 取得名稱。
3. **輸入法內部的中英模式**：`GetGUIThreadInfo(前景執行緒)` 取得焦點控制項（沒有就用前景視窗）→
   `ImmGetDefaultIMEWnd(焦點)` 取得預設 IME 視窗 →
   `SendMessageTimeout(imeWnd, WM_IME_CONTROL(0x283), IMC_GETOPENSTATUS(5))`：IME 關閉視為 `alpha`；
   開啟時再送 `IMC_GETCONVERSIONMODE(1)`，`IME_CMODE_NATIVE(0x1)` 位元為 1 → `native`（中），0 → `alpha`（英）。
   用 `SendMessageTimeout` + `SMTO_ABORTIFHUNG`（100ms），避免前景程式卡住時拖住 ime-watch。
   讀不到就輸出空字串，widget 只顯示輸入法、不顯示中英標籤。

輸出格式（ASCII，一行一筆，Tab 分隔）：

```
<id>	<description>	<mode>
B2F9C502-1742-11D4-9790-0080C882687E	Microsoft Bopomofo	native
4BDF9F03-C7D3-11D4-B2AB-0080C882687E	Microsoft ChangJie	alpha
hkl:04090409		
```

只在變化時輸出，另外每 5 秒輸出一次（心跳）。widget 端用 `IME_LABELS`（profile GUID → 字）、
`HKL_LABELS`（語言 ID → 字）、`MODE_LABELS`（`native` → 中、`alpha` → 英）對應顯示文字；
沒列到的輸入法顯示描述的前兩個字。

中英模式是**每個視窗（IME context）各自記錄**的，切換前景視窗時標籤會跟著該視窗的狀態改變，這是正常行為。
部分程式不支援 `WM_IME_CONTROL` 查詢，此時只顯示輸入法、不顯示中英標籤。

驗證方式：在終端機按 `Shift` 切換前後各讀一次，`IMC_GETCONVERSIONMODE` 從 `0x1` 變成 `0x0`
（2026-12-05 實測；之後使用者確認注音、倉頡的中英切換與 `Alt+Shift` 切英文都會即時更新）。

本機已知的 profile：

| 輸入法 | TIP CLSID | Profile GUID |
|---|---|---|
| Microsoft Bopomofo | `B115690A-EA02-48D5-A231-E3578D2FDF80` | `B2F9C502-1742-11D4-9790-0080C882687E` |
| Microsoft ChangJie | `531FDEBF-9B4C-4A43-A2AA-960E8FCDC732` | `4BDF9F03-C7D3-11D4-B2AB-0080C882687E` |
| （第三個）| `13F2EF08-575C-4D8C-88E0-F67BB8052B84` | `CE45F71D-CE79-41D1-967D-640B65A380E3`：語言清單裡有，但 TIP 已未註冊，無法使用 |

## 踩過的坑

### 1. TSF 的 active profile 是「每個執行緒」各自的

第一版在同一個執行緒上重複呼叫 `GetActiveProfile`，結果永遠停在啟動那一刻的輸入法，
切換倉頡、切英文都不會更新。
用一次性的新程序探測時卻讀得到最新值，因為新程序/新執行緒建立時會拿到當下的全域輸入法。
長壽執行緒沒有訊息迴圈，也沒有 `ITfThreadMgr::Activate`，收不到切換通知。

解法：語言改用前景視窗 HKL（跨程序、即時）；TSF profile 每次在新的 STA 執行緒讀取。

### 2. stdout 斷線不是可靠的退出訊號

原本靠「寫 stdout 失敗（IOException）就退出」來避免孤兒程序，
但實測強制結束 Zebar 後，ime-watch 照樣活著，寫入也沒失敗：
pipe 的讀取端很可能被 Zebar 的 WebView2 子程序繼承了。
殘留的孤兒程序還曾讓重啟後的 Zebar 狀態列沒出現。

解法：啟動時用 `NtQueryInformationProcess(ProcessBasicInformation)` 取得父程序 ID，
`OpenProcess(SYNCHRONIZE)` 後每次輪詢 `WaitForSingleObject(parent, 0)`，父程序結束就退出。
實測：Zebar 被結束後 2 秒內 ime-watch 跟著結束，重啟 Zebar 會再帶起新的。

### 3. 用 heredoc + Python 寫入 JS/C# 時跳脫字元被轉換

`'\t'`、`/\r?\n/` 經過 bash heredoc 再進 Python 字串，被轉成真正的 Tab / 換行，
JS 的正規表達式斷成兩行 → 整個 widget 語法錯誤、狀態列一片空白（Zebar 不會留錯誤紀錄）。
之後修改這類檔案優先用 Edit 工具直接改，或改完 `grep` 確認跳脫字元還在。

### 4. 模擬按鍵無法切換輸入法

用 SendInput 類工具送 `Win+Space`、`Win+Alt+Space`，或對前景視窗送
`WM_INPUTLANGCHANGEREQUEST`，都沒有真的切換輸入法（送 `Win+Alt+Space` 甚至在終端機打出亂碼）。
驗證切換行為需要使用者手動切換。

## 建置與部署

```powershell
cd tools\ime-watch
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /optimize /target:winexe /out:ime-watch.exe ime-watch.cs
Get-Process zebar, ime-watch -ErrorAction SilentlyContinue | Stop-Process -Force
Copy-Item ime-watch.exe "$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe" -Force
Start-Process "C:\Program Files\glzr.io\Zebar\zebar.exe"
```

- 用 .NET Framework 內建的 `csc`（只支援 C# 5），產物約 7KB，不需要額外 runtime，啟動快。
- `/target:winexe`：Zebar 啟動它時不會閃出主控台視窗；被 redirect 的 stdout 仍然可用。
- 程式執行檔不進 git（`.gitignore`），換機器要重新編譯。

## Zebar 端設定

`zpack.json`：

```json
"privileges": {
  "shellCommands": [
    { "program": "C:/Users/Peanut/.glzr/zebar/my-bar/ime-watch.exe", "argsRegex": ".*" }
  ]
}
```

`main.html` 用 `zebar.shellSpawn(<同一個路徑>)`，`onStdout` 收到的是任意切塊，
所以先累積到 buffer、以 `/\r?\n/` 切行、取最後一個完整行再解析。

注意：**路徑寫死使用者名稱**。換電腦或換帳號時，`zpack.json` 和 `main.html` 兩處都要改，
且 `shellSpawn` 的程式路徑必須與 `shellCommands.program` 完全一致。

## 驗證方式

- `Get-CimInstance Win32_Process -Filter "Name='ime-watch.exe'"`：確認只有一個，且父程序是目前的 zebar
- 手動切換注音 / 倉頡 / `Alt+Shift` 英文，狀態列應在約 0.2 秒內更新（2026-12-05 使用者實測通過）
- 單獨執行並讀取輸出：

```powershell
$p = New-Object System.Diagnostics.Process
$p.StartInfo.FileName = (Resolve-Path ime-watch.exe).Path
$p.StartInfo.UseShellExecute = $false; $p.StartInfo.RedirectStandardOutput = $true
$p.Start() | Out-Null; Start-Sleep 1; $p.Kill(); $p.StandardOutput.ReadToEnd()
```
