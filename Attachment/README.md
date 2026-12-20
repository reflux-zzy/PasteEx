# PasteEx TXT

基于上级目录的 PasteEx 全局热键模块，沿用上游 GPLv3，见 ../LICENSE。独立托盘版，未复制 Copy2File 代码。

启动 PasteExTxt.exe 后，点击复制按钮或 Ctrl+C 都会触发检测。超过 2,000 个 Unicode 码点自动转为 UTF-8 TXT 文件，按 Ctrl+V 粘贴。不会自动发送。手动转换用 Ctrl+Alt+J，占用时备用 Ctrl+Alt+X。

右键托盘图标可选择暂停、500、1000、2000、4000 或 8000 字符。退出后也可把 threshold.txt 改为其他正整数，0 为暂停。还原纯文本仅适用于当前剪贴板中的最近一次附件，不恢复富文本格式。

所有应用的长文字都可能保存在 temp 中，文件不会自动删除。跳过常见隐私标记、文件和图片，但无法判断所有敏感内容。处理隐私信息前请暂停。status.log 只记录启动状态或异常。

退出旧实例后在 PowerShell 7 运行 ./build.ps1。--test 验证阈值、文本往返和内存 FileDrop，不改变系统剪贴板。

托盘菜单「登录时启动」管理当前用户 Run 键下的 PasteExTxt 启动项。图标源文件 Paper.png，多尺寸图标 Paper.ico。
