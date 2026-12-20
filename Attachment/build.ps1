$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
$src=Get-Content ../PasteEx/Forms/Hotkey/HotkeyHook.cs -Raw -Encoding UTF8
$src=$src.Replace('using PasteEx.Library;','').Replace('User32.','Native.').Replace('Resources.Strings.TipHotkeyBeInUse','"Ctrl+Alt+X 已被占用"').Replace('Resources.Strings.TipHotkeyRegisterFailed','"快捷键注册失败"').Replace('{ get; }','{ get; private set; }').Replace('(int)m.LParam','m.LParam.ToInt32()')
("// Adapted from PasteEx HotkeyHook for .NET Framework csc, 2026-12-19`n"+$src) | Set-Content Hook.cs -Encoding utf8BOM
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /win32icon:Paper.ico /out:PasteExTxt.exe Hook.cs App.cs
if($LASTEXITCODE){throw 'Build failed'}
} finally { Pop-Location }
