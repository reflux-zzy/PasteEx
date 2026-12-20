# PasteEx TXT · Windows 与 macOS

复制长文字后，在支持文件粘贴的聊天窗口直接粘贴 TXT。程序只生成附件，发送前由你确认。

这是基于 [huiyadanli/PasteEx](https://github.com/huiyadanli/PasteEx) 的独立双平台扩展，沿用 [GPL-3.0](LICENSE)。Windows 版复用上游热键模块，Mac 版使用 Swift 和 AppKit。原有 Windows 程序保留在下方。

| | Windows 10/11 | macOS 13+（Apple 芯片和 Intel） |
| --- | --- | --- |
| 启动 | 解压到有写入权限的目录，运行 PasteExTxt.exe | 解压后将 PasteEx TXT.app 移入「应用程序」，打开后看菜单栏 |
| 手动转附件 | Ctrl+Alt+J，冲突时尝试 Ctrl+Alt+X | Option+Command+J，冲突时用菜单 |
| 粘贴 | Ctrl+V | Command+V |
| 本地附件 | 程序旁的 temp 文件夹 | ~/Library/Application Support/PasteEx TXT/temp |
| 源码 | [Windows 版](Attachment/) | [Mac 版](macOS/) |

**隐私提醒**　默认会检查各应用新复制的文字。超过 2,000 个 Unicode 码点时，程序将文字写为本地明文 TXT 并把剪贴板换成文件。文件不会自动删除。处理敏感内容前请在菜单中暂停，发送完成后按需清理。程序不上传内容。系统和第三方剪贴板同步软件可能另行保存历史。

- 菜单可选 500、1000、2000、4000、8000 字符或仅手动，登录时启动需自行开启。
- 「还原为纯文本」只恢复当前剪贴板中最近一次生成的附件，不恢复富文本。Mac 每 0.2 秒检查一次变化，复制后稍等再粘贴。若系统提示访问剪贴板，请按需授权。
- 桌面应用须支持粘贴文件。若目标应用不支持，可以从「打开附件文件夹」拖入文件。
- 两端均未使用商业开发者证书签名。Mac 包采用本地临时签名，未经 Apple 公证。请核对来源，或使用下方命令从源码构建。

### 从源码构建

在仓库根目录执行。Mac 需要 Xcode 命令行工具，Windows 需要 PowerShell 7 与 .NET Framework 4.8。

~~~sh
bash macOS/build.sh
~~~

Mac 脚本生成通用程序并测试，输出 macOS/build/PasteExTXT-macOS.zip。

~~~powershell
./Attachment/build.ps1
~~~

Windows 输出 Attachment/PasteExTxt.exe。退出旧版后再覆盖，保留原有 temp 和 threshold.txt。

---


English | [中文](README_CN.md)

# PasteEx
[![](https://img.shields.io/badge/platform-windows-lightgrey.svg?style=flat-square)](https://www.microsoft.com/download/details.aspx?id=30653)
[![Github All Releases](https://img.shields.io/github/downloads/huiyadanli/PasteEx/total.svg?style=flat-square)](https://github.com/huiyadanli/PasteEx/releases)
[![Build status](https://img.shields.io/appveyor/ci/huiyadanli/pasteex.svg?style=flat-square)](https://ci.appveyor.com/project/huiyadanli/pasteex)

<!-- 
[![BuildTest PasteEx](https://github.com/huiyadanli/PasteEx/actions/workflows/PasteEx_Test.yml/badge.svg)](https://github.com/huiyadanli/PasteEx/actions/workflows/PasteEx_Test.yml) 
[![Build Status](https://img.shields.io/endpoint.svg?url=https%3A%2F%2Factions-badge.atrox.dev%2Fhuiyadanli%2FPasteEx%2Fbadge%3Fref%3Dmaster&style=flat-square&label=build)](https://actions-badge.atrox.dev/huiyadanli/PasteEx/goto?ref=master)
-->

Paste the contents of the clipboard into files.

* Custom text extension rules.
* Automatically identify the image file extension, and support the transparent PNG and dynamic GIF image.
* Faster and more convenient [Monitor Mode](https://github.com/huiyadanli/PasteEx/wiki#%E7%9B%91%E5%90%AC%E6%A8%A1%E5%BC%8F).

More functions and usage see [:blue_book:document](https://github.com/huiyadanli/PasteEx/wiki).

[:zap:Download v1.1.9.1 (latest version)](https://github.com/huiyadanli/PasteEx/releases/download/v1.1.9.1/PasteEx.v1.1.9.1.zip)

If you use [Scoop](https://github.com/lukesampson/scoop), you can install PasteEx using the following command:

`scoop install 'https://raw.githubusercontent.com/acdzh/zpt/master/bucket/pasteex.json'`

## Screenshot
![Screenshot](https://raw.githubusercontent.com/huiyadanli/PasteEx/master/Screenshot/Screenshot_win11_en.png)

## Usage

Requirements:

* Windows 7 or higher
* [.NET Framework 4.5.2](https://www.microsoft.com/en-us/download/details.aspx?id=42642) or higher

Download decompression and run `PasteEx.exe` . There will be UAC prompts when adding context menus.

How to uninstall: It is a portable software. Just remove the context menu on the settings page and delete it.

## Thanks
[PasteIntoFiles](https://github.com/EslaMx7/PasteIntoFiles)

[PortableSettingsProvider](https://github.com/crdx/PortableSettingsProvider)

## License
[GPLv3](https://github.com/huiyadanli/PasteEx/blob/master/LICENSE)
