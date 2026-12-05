# GlazeWM Cheat Sheet（依目前 config.yaml）

方向鍵：H ← / J ↓ / K ↑ / L →（也可以用方向鍵）

## 視窗
| 按鍵 | 動作 |
|---|---|
| Alt + H/J/K/L | 焦點移到左/下/上/右的視窗 |
| Alt + Shift + H/J/K/L | 把視窗往左/下/上/右搬 |
| Alt + Space | 在平鋪與浮動視窗之間切換焦點 |
| Alt + V | 切換下一個視窗的分割方向（左右 ↔ 上下） |
| Alt + Shift + Space | 浮動 ↔ 平鋪 |
| Alt + T | 切回平鋪 |
| Alt + F | 全螢幕 |
| Alt + M | 最小化 |
| Alt + Shift + Q | 關閉視窗 |
| Alt + Enter | 開 Windows Terminal |

## 大小
| 按鍵 | 動作 |
|---|---|
| Alt + U / Alt + P | 寬度 −2% / +2% |
| Alt + I / Alt + O | 高度 −2% / +2% |
| Alt + R | 調整模式：H/J/K/L 連續調，Esc / Enter 離開 |

## Workspace
| 按鍵 | 動作 |
|---|---|
| Alt + 1~9 | 切到 workspace 1~9 |
| Alt + Shift + 1~9 | 把視窗丟到 workspace N 並跟過去 |
| Alt + D | 回到上一個 workspace |
| Alt + A / Alt + S | 上一個 / 下一個有視窗的 workspace |

## WM 控制
| 按鍵 | 動作 |
|---|---|
| Alt + Shift + P | 暫停 / 恢復 GlazeWM（快捷鍵衝突時用） |
| Alt + Shift + R | 重新載入設定檔 |
| Alt + Shift + W | 重新排版（畫面亂掉時用） |
| Alt + Shift + E | 結束 GlazeWM（⚠ 其他 workspace 的視窗會停在隱藏狀態，暫停請用 Alt + Shift + P） |

## 檔案位置
- 設定檔：`%USERPROFILE%\.glzr\glazewm\config.yaml`
- 原始預設：GlazeWM 第一次啟動時產生；建議套用本 repo 設定前先備份成 `config.default.yaml`
- 自訂內容：間距 0（上方 40px 留給 Zebar）；不適合平鋪的程式強制浮動、遊戲與 NVIDIA Overlay 忽略（清單見 config.yaml window_rules）；工作列自動隱藏；cursor_jump = window_focus（鍵盤切焦點時游標跟著跳）；focus_follows_cursor = true（試用中）
