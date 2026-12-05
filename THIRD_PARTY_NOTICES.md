# Third-Party Notices

本專案以 GPL-3.0 授權（見 [LICENSE](LICENSE)）。以下檔案或內容來自第三方專案。

## GlazeWM

- 來源：https://github.com/glzr-io/glazewm
- 授權：GPL-3.0
- 使用方式：`glazewm/config.yaml` 以 GlazeWM 的 `resources/assets/sample-config.yaml`（v3.10.1 安裝時產生的預設設定）為基礎修改。

## Zebar

- 來源：https://github.com/glzr-io/zebar
- 授權：GPL-3.0
- 使用方式：`zebar/my-bar/main.html`、`zebar/my-bar/styles.css` 以 Zebar 內建 starter widget pack（`glzr-io.starter` 的 `with-glazewm`）為基礎修改。

## komorebi-application-specific-configuration

- 來源：https://github.com/LGUG2Z/komorebi-application-specific-configuration
- 授權：MIT
- 使用方式：`glazewm/config.yaml` 中 `# >>> komorebi-community-rules` 到 `# <<< komorebi-community-rules` 之間的規則，
  由 `tools/komorebi_to_glazewm.py` 從該專案的 `applications.json` 轉換產生。

```
MIT License

Copyright (c) 2024 Jade Iqbal

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
