# 在新電腦上部署 GlazeWM（含本 repo 的設定）

目標：在另一台 Windows 10/11 電腦上，重現這台的 GlazeWM + Zebar 環境
（平鋪規則、狀態列、輸入法指示器、開機自動啟動、工作列自動隱藏）。

所有指令都在 **PowerShell** 執行，除非另外註明。預估 15～20 分鐘。

---

## 0. 前置條件

| 項目 | 說明 |
|---|---|
| Windows 10/11 | 本 repo 在 Windows 11（單一螢幕，1920×1080 與 2560×1600@150% 都用過）驗證 |
| winget | Windows 11 內建；Windows 10 從 Microsoft Store 安裝「App Installer」 |
| git | 用來 clone 本 repo（`winget install --id Git.Git -e`） |
| .NET Framework 4.x | 編譯 ime-watch 用的 `csc.exe`，Windows 內建，不需另外安裝 |
| Python 3（選用） | 只有要更新社群規則時才需要 |

> 公司電腦：GlazeWM 是 GPL-3.0，工作用沒有授權問題。
> **不要裝在產線機台的工控 PC 上**：WM 會攔截視窗事件，可能干擾 HMI 全螢幕或置頂視窗。

---

## 1. 取得設定

```powershell
git clone git@github.com:zac15987/glazewm-config.git D:\Documents\MyProjects\glazewm-config
cd D:\Documents\MyProjects\glazewm-config
```

路徑可以自訂，下面的指令都以 repo 根目錄為目前目錄。

---

## 2. 安裝 GlazeWM（含 Zebar）

```powershell
winget install --id glzr-io.glazewm -e --accept-source-agreements --accept-package-agreements
```

- 安裝位置：`C:\Program Files\glzr.io\GlazeWM\`，CLI 在 `cli\glazewm.exe`
- 這台用 winget 安裝 GlazeWM 時，Zebar 會一起安裝到 `C:\Program Files\glzr.io\Zebar\`
- 本 repo 驗證過的版本：GlazeWM **3.10.1**、Zebar 3.3.x

**先不要啟動 GlazeWM**，把設定檔放好再啟動，可以省掉一次重新載入。

---

## 3. 放入 GlazeWM 設定

```powershell
New-Item -ItemType Directory -Force "$env:USERPROFILE\.glzr\glazewm" | Out-Null
Copy-Item .\glazewm\config.yaml "$env:USERPROFILE\.glzr\glazewm\config.yaml" -Force
```

`config.yaml` 裡的規則是依這台電腦裝的軟體寫的。新電腦沒有的程式，規則不會生效，也不會出錯，可以先不管。

---

## 4. 放入 Zebar 狀態列（my-bar）

```powershell
New-Item -ItemType Directory -Force "$env:USERPROFILE\.glzr\zebar" | Out-Null
Copy-Item .\zebar\my-bar "$env:USERPROFILE\.glzr\zebar\my-bar" -Recurse -Force
Copy-Item .\zebar\settings.json "$env:USERPROFILE\.glzr\zebar\settings.json" -Force
```

### 4-1. 修正寫死的使用者路徑（重要）

`zpack.json` 和 `main.html` 裡的 ime-watch 路徑寫死成 `C:/Users/Peanut/...`。
如果新電腦的使用者資料夾不同，要換成新的路徑，**兩個檔案必須完全一致**，否則 Zebar 會拒絕執行：

```powershell
$bar  = "$env:USERPROFILE\.glzr\zebar\my-bar"
$home2 = $env:USERPROFILE -replace '\\', '/'
foreach ($f in 'zpack.json', 'main.html') {
  $p = Join-Path $bar $f
  $text = [IO.File]::ReadAllText($p).Replace('C:/Users/Peanut', $home2)
  # 不用 Set-Content -Encoding UTF8：Windows PowerShell 5.1 會加 BOM，JSON 可能因此解析失敗
  [IO.File]::WriteAllText($p, $text, (New-Object System.Text.UTF8Encoding $false))
}
Select-String -Path "$bar\zpack.json", "$bar\main.html" -Pattern 'ime-watch.exe'
```

最後一行應該顯示兩處都是新的路徑。

---

## 5. 編譯輸入法指示器（ime-watch）

exe 不在 git 裡，要在新電腦上編譯：

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe `
  /out:"$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe" .\tools\ime-watch\ime-watch.cs
```

會出現一段「only supports language versions up to C# 5」的說明，這是正常的，不是錯誤。
產物約 7KB。

**新電腦的輸入法清單可能不同**：`main.html` 的 `IME_LABELS` 只列了注音、倉頡、速成的 profile GUID。
其他輸入法會顯示描述的前兩個字。要加對照的話，先單獨執行 ime-watch 看輸出的 GUID（見第 9 步）。

---

## 6. 啟動並確認

```powershell
Start-Process "C:\Program Files\glzr.io\GlazeWM\glazewm.exe"
Start-Sleep 15
Get-CimInstance Win32_Process -Filter "Name='glazewm.exe' or Name='zebar.exe' or Name='ime-watch.exe'" |
  Select-Object Name, ProcessId, ParentProcessId
```

應該看到三個程序，而且父子關係是 `glazewm → zebar → ime-watch`
（GlazeWM 的 `startup_commands` 會啟動 Zebar，Zebar 的 widget 會啟動 ime-watch）。

畫面上應該有：上方 40px 的狀態列（workspace 編號、時間、網路、`⌨ 注 中` 之類的輸入法、CPU、記憶體）。

---

## 7. 開機自動啟動

用「登入時觸發的排程工作」執行本 repo 的小工具 `glazewm-launcher`，由它等桌面就緒後再開 GlazeWM
（只需要 GlazeWM，Zebar 和 ime-watch 會被它帶起來）。

先編譯啟動器（約 7KB，與 ime-watch 一樣用內建的 csc）：

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe `
  /out:"$env:USERPROFILE\.glzr\glazewm\glazewm-launcher.exe" .\tools\glazewm-launcher\glazewm-launcher.cs
```

再建立排程工作：

```powershell
$user = "$env:USERDOMAIN\$env:USERNAME"
$action = New-ScheduledTaskAction -Execute "$env:USERPROFILE\.glzr\glazewm\glazewm-launcher.exe"
$trigger = New-ScheduledTaskTrigger -AtLogOn -User $user
$principal = New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Limited
$settings = New-ScheduledTaskSettingsSet -ExecutionTimeLimit ([TimeSpan]::Zero) -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -Priority 4
Register-ScheduledTask -TaskName "GlazeWM" -Action $action -Trigger $trigger -Principal $principal -Settings $settings
```

為什麼不用「啟動」資料夾捷徑：Windows 會先跑完 Run 機碼（TwinCAT `TcSysUI`、各家驅動常駐程式）才處理啟動資料夾，
實測登入後約 1 分鐘 GlazeWM 才啟動，期間開的視窗都不會被平鋪；排程工作在登入後幾秒內就會啟動。

**為什麼不能讓排程工作直接開 `glazewm.exe`**（兩個都是實際踩到的）：

1. **`uiAccess`**：`glazewm.exe` 的 manifest 宣告了 `uiAccess="true"`（才能操作其他程式的視窗），
   只能經由 ShellExecute 啟動（檔案總管、捷徑、`Start-Process`）。排程工作直接執行用的是 CreateProcess，
   會失敗並回傳 `0x800702E4`（`ERROR_ELEVATION_REQUIRED`）。
2. **啟動太早會崩潰**：登入當下工作列還沒建立，GlazeWM 一啟動就中止（事件檢視器 → Windows 記錄 → 應用程式，
   `glazewm.exe`、`ucrtbase.dll`、例外碼 `0xc0000409`）。用 `explorer.exe` 或 `rundll32 … ShellExec_RunDLL` 代開都一樣會崩潰；
   固定延遲幾秒則是用猜的，慢的電腦仍可能失敗。

`glazewm-launcher` 的做法：等工作列視窗（`Shell_TrayWnd`）出現 → 再等 2 秒 → 用 ShellExecute 開 GlazeWM →
觀察 15 秒，若 GlazeWM 中途結束就重試（最多 5 次）。每一步都寫在 `%USERPROFILE%\.glzr\glazewm\launcher.log`，
開機後沒啟動時先看這個檔案。參數可調：`glazewm-launcher.exe [等待秒數] [glazewm.exe 路徑]`。

> `Start-ScheduledTask` 手動觸發時桌面早已就緒，**測不出啟動太早的問題**；改了開機啟動方式一定要實際重開機驗證。

設定值說明（排程工作的預設值不適合常駐程式）：

| 參數 | 原因 |
|---|---|
| `-ExecutionTimeLimit 0` | 預設 72 小時後強制結束 |
| `-AllowStartIfOnBatteries` / `-DontStopIfGoingOnBatteries` | 預設筆電用電池時不啟動、拔掉電源就停止 |
| `-Priority 4` | 預設 7 會讓程序以「低於一般」優先權執行 |
| `-RunLevel Limited` | 不需要系統管理員權限 |

設定完先用 `Start-ScheduledTask GlazeWM` 做初步檢查（約 3 秒後 GlazeWM 啟動，`launcher.log` 最後一行是 `glazewm is running, done`），
再重開機確認一次。

取消：`Unregister-ScheduledTask GlazeWM -Confirm:$false`，或在工作排程器停用。
從舊版（啟動資料夾捷徑）改過來的話，記得刪掉 `"$env:APPDATA\Microsoft\Windows\Start Menu\Programs\Startup\GlazeWM.lnk"`，避免重複啟動。

---

## 8. 工作列自動隱藏

GlazeWM 的 `outer_gap.bottom` 是 0，工作列常駐的話會蓋住視窗底部（或擠壓排版）。

手動：設定 → 個人化 → 工作列 → 工作列行為 → 勾選「自動隱藏工作列」。

或用指令（效果相同，會保留到重開機後）：

```powershell
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class AppBar {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int l,t,r,b; }
  [StructLayout(LayoutKind.Sequential)] public struct APPBARDATA { public int cbSize; public IntPtr hWnd; public uint uCallbackMessage; public uint uEdge; public RECT rc; public IntPtr lParam; }
  [DllImport("shell32.dll")] public static extern UIntPtr SHAppBarMessage(uint msg, ref APPBARDATA d);
  [DllImport("user32.dll")] public static extern IntPtr FindWindow(string c, string w);
  public static void AutoHide(bool on) { var d = new APPBARDATA(); d.cbSize = Marshal.SizeOf(d); d.hWnd = FindWindow("Shell_TrayWnd", null); d.lParam = (IntPtr)(on ? 1 : 0); SHAppBarMessage(10, ref d); }
}
'@
[AppBar]::AutoHide($true)
& "C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe" command wm-redraw
```

---

## 9. 驗證清單

| 項目 | 怎麼確認 |
|---|---|
| 平鋪 | 開兩個視窗，應自動左右對半、無間距 |
| 浮動規則 | 開 LINE / Blender / Office 等，應為浮動；`glazewm.exe query windows` 看 `state.type` |
| VS 主視窗 | 開一個方案，主視窗應為 `tiling`（VS 啟動時會先被判定浮動，標題變成「<方案> - Microsoft Visual Studio」後才改平鋪） |
| Command Palette | `Win+Alt+Space` 開啟後可以直接打字（不用先點） |
| 輸入法指示器 | 切注音／倉頡、按 `Shift` 切中英、`Alt+Shift` 切英文鍵盤，狀態列約 0.2 秒內更新 |
| ime-watch 不殘留 | 結束 zebar 後 2 秒內 ime-watch 也應結束 |
| 開機啟動 | 重開機，或 `glazewm.exe command wm-exit` 後執行啟動捷徑，三個程序都會起來 |

查 ime-watch 對目前輸入法的輸出（用來補 `IME_LABELS` 對照）：

```powershell
$p = New-Object System.Diagnostics.Process
$p.StartInfo.FileName = "$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe"
$p.StartInfo.UseShellExecute = $false; $p.StartInfo.RedirectStandardOutput = $true
$p.Start() | Out-Null; Start-Sleep 1; $p.Kill(); $p.StandardOutput.ReadToEnd()
```

---

## 10. 依新電腦調整（選用）

- **本機軟體的浮動規則**：`config.yaml` 裡「自訂：不適合平鋪的程式」那段。新增前先查實際程序名稱
  （`Get-Process | ? MainWindowHandle -ne 0 | Select Name, MainWindowTitle`），規則用的是不含 `.exe` 的名稱。
- **社群通用規則**：要更新時（需要 Python）：

  ```powershell
  curl.exe -sL https://raw.githubusercontent.com/LGUG2Z/komorebi-application-specific-configuration/master/applications.json -o applications.json
  python tools\komorebi_to_glazewm.py applications.json "$env:USERPROFILE\.glzr\glazewm\config.yaml"
  & "C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe" command wm-reload-config
  ```

- **多螢幕**：預設每台螢幕會分配到 workspace。要固定某些 workspace 在某台螢幕，用 `workspaces` 的 `bind_to_monitor`。
  不同 DPI 的螢幕之間搬視窗偶爾尺寸會跑掉，`Alt+Shift+W` 重新排版。
- **狀態列高度**：`outer_gap.top: 40px` 是配合 Zebar 的 40px 高度；改了 Zebar 的 `height` 要一起改。

---

## 11. 已知注意事項

- **不要用 `Alt+Shift+E`（wm-exit）來暫停**：其他 workspace 上的視窗會停在被隱藏（cloaked）的狀態，
  重啟 GlazeWM 後也不會被管理，只能關掉重開。暫停請用 `Alt+Shift+P`。
- 輸入法切換用 `Alt+Shift` 時，跟 GlazeWM 的 `Alt+Shift+X` 共用修飾鍵，留意是否誤切。
- 社群規則中以英文標題比對的規則，在中文介面不會生效。
- 更多細節見 [`../CLAUDE.md`](../CLAUDE.md)「已知行為與坑」與 [`zebar-ime-indicator.md`](zebar-ime-indicator.md)。

---

## 12. 移除 / 還原

```powershell
Unregister-ScheduledTask GlazeWM -Confirm:$false -ErrorAction SilentlyContinue
Remove-Item "$env:APPDATA\Microsoft\Windows\Start Menu\Programs\Startup\GlazeWM.lnk" -ErrorAction SilentlyContinue  # 舊版
& "C:\Program Files\glzr.io\GlazeWM\cli\glazewm.exe" command wm-exit
winget uninstall --id glzr-io.glazewm -e
# 設定資料夾（要保留就不要刪）
# Remove-Item "$env:USERPROFILE\.glzr" -Recurse
```

工作列改回常駐：設定 → 個人化 → 工作列 → 取消「自動隱藏工作列」，或上面的 `[AppBar]::AutoHide($false)`。
