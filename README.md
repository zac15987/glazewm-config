# tiling-wm-eval

Windows 平鋪視窗管理器評估與 GlazeWM 個人設定。

## 評估結論（2026-12）

| | GlazeWM | FancyWM | komorebi |
|---|---|---|---|
| 授權 | GPL-3.0 | PolyForm Perimeter 1.0.1（工作用 OK） | Komorebi License（工作用需付費訂閱） |
| 操作 | 鍵盤為主（i3 風） | 滑鼠＋鍵盤 | 鍵盤 / CLI |
| 設定 | YAML | GUI、幾乎免設定 | JSON + CLI |
| 適合 | 主力 | 備案（3D 工作滑鼠重度時） | 需要腳本深度控制時 |

選擇 **GlazeWM**：免費可用於工作、規則系統夠用、社群推薦度高。
完整比較（含 PowerToys FancyZones、實際踩到的缺點、其他平台）見 [docs/tiling-wm-comparison.md](docs/tiling-wm-comparison.md)。

## 文件

- [docs/setup-new-machine.md](docs/setup-new-machine.md)：在新電腦上從零部署（安裝、設定、路徑修正、編譯 ime-watch、開機啟動、驗證、移除）
- [docs/tiling-wm-comparison.md](docs/tiling-wm-comparison.md)：GlazeWM / komorebi / FancyWM / FancyZones 比較與選擇理由
- [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md)：Zebar 輸入法指示器實作紀錄
- [glazewm-cheatsheet.md](glazewm-cheatsheet.md)：快捷鍵速查

## 檔案

- `glazewm/config.yaml`：GlazeWM 設定檔（對應 `%USERPROFILE%\.glzr\glazewm\config.yaml`）
- `glazewm-cheatsheet.md`：快捷鍵速查
- `zebar/my-bar/`：自訂 Zebar 狀態列（基於 glzr-io.starter 的 with-glazewm，加上輸入法顯示），對應 `%USERPROFILE%\.glzr\zebar\my-bar\`
- `zebar/settings.json`：Zebar 啟動設定（使用 my-bar）
- `tools/komorebi_to_glazewm.py`：把 komorebi 社群規則轉成 GlazeWM window_rules
- `tools/ime-watch/ime-watch.cs`：讀取目前輸入法（注音／倉頡／EN）與輸入法內的中英模式給 Zebar 顯示，實作紀錄見 [docs/zebar-ime-indicator.md](docs/zebar-ime-indicator.md)

## 相對預設的修改

- 間距全部 0，上方保留 40px 給 Zebar
- 浮動：3D/CAD（Blender、UE5、FreeCAD…）、EDA（LTspice）、Office、Adobe、工控/視覺、遠端桌面/VM、小工具、MATLAB、OBS、LINE、遊戲平台
- 強制平鋪：Visual Studio 主視窗（GlazeWM 會把 VS 啟動時的視窗判定為浮動）
- 忽略：遊戲（Forza Horizon 6、Watch_Dogs）、NVIDIA Overlay
- 完整清單見 `glazewm/config.yaml` 的 window_rules
- `cursor_jump.trigger: window_focus`
- `focus_follows_cursor: true`（試用中）
- 社群通用規則：由 [komorebi-application-specific-configuration](https://github.com/LGUG2Z/komorebi-application-specific-configuration)（MIT）轉換而來，約 190 條，主要針對各程式的對話框、啟動畫面、浮動工具視窗

## 更新社群通用規則

```bash
curl -sL https://raw.githubusercontent.com/LGUG2Z/komorebi-application-specific-configuration/master/applications.json -o applications.json
python tools/komorebi_to_glazewm.py applications.json "$USERPROFILE/.glzr/glazewm/config.yaml"
```

腳本只會改寫 `# >>> komorebi-community-rules` 到 `# <<<` 之間的區塊，手寫的規則不受影響。
不適用的規則放在腳本的 `EXCLUDE`（目前排除 Fork：會讓 Fork 主視窗被忽略；PowerToys Command Palette：用快捷鍵開啟後拿不到焦點）。

## 在新機器上套用

完整步驟見 [docs/setup-new-machine.md](docs/setup-new-machine.md)，以下是精簡版：

```powershell
winget install --id glzr-io.glazewm -e
Copy-Item .\glazewm\config.yaml "$env:USERPROFILE\.glzr\glazewm\config.yaml" -Force
Copy-Item .\zebar\my-bar "$env:USERPROFILE\.glzr\zebar\my-bar" -Recurse -Force
Copy-Item .\zebar\settings.json "$env:USERPROFILE\.glzr\zebar\settings.json" -Force

# 輸入法指示器（exe 不進 git，需自行編譯）
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /optimize /target:winexe /out:"$env:USERPROFILE\.glzr\zebar\my-bar\ime-watch.exe" .\tools\ime-watch\ime-watch.cs
```

換帳號時，`zebar/my-bar/zpack.json` 與 `main.html` 裡寫死的 `C:/Users/Peanut/...` 路徑要一起改。

Windows 端另外設定：

- 開機自動啟動：在 `shell:startup` 建立指向 `C:\Program Files\glzr.io\GlazeWM\glazewm.exe` 的捷徑
- 工作列：設定 → 個人化 → 工作列 → 工作列行為 → 自動隱藏工作列
