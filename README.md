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

## 檔案

- `glazewm/config.yaml`：GlazeWM 設定檔（對應 `%USERPROFILE%\.glzr\glazewm\config.yaml`）
- `glazewm-cheatsheet.md`：快捷鍵速查

## 相對預設的修改

- 間距全部 0，上方保留 40px 給 Zebar
- Blender / UnrealEditor / LTspice 一律浮動
- `cursor_jump.trigger: window_focus`
- `focus_follows_cursor: true`（試用中）

## 在新機器上套用

```powershell
winget install --id glzr-io.glazewm -e
Copy-Item .\glazewm\config.yaml "$env:USERPROFILE\.glzr\glazewm\config.yaml" -Force
```

Windows 端另外設定：

- 開機自動啟動：在 `shell:startup` 建立指向 `C:\Program Files\glzr.io\GlazeWM\glazewm.exe` 的捷徑
- 工作列：設定 → 個人化 → 工作列 → 工作列行為 → 自動隱藏工作列
