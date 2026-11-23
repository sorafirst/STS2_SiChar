
Add-Type @"
using System;
using System.Runtime.InteropServices;
public struct R2 { public int Left, Top, Right, Bottom; }
public class RQ {
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R2 r);
}
"@
[RQ]::SetProcessDPIAware() | Out-Null
$p = Get-Process SlayTheSpire2 | Select-Object -First 1
$r = New-Object R2
[RQ]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null
"left=$($r.Left) top=$($r.Top) w=$($r.Right-$r.Left) h=$($r.Bottom-$r.Top)"
