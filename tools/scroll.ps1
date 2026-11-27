
param([int]$X, [int]$Y, [int]$N = 5, [string]$Dir = "down")
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class S {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, int d, IntPtr e);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
}
"@
[S]::SetProcessDPIAware() | Out-Null
$p = Get-Process SlayTheSpire2
[S]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
Start-Sleep -Milliseconds 300
[S]::SetCursorPos($X, $Y) | Out-Null
$sign = 1
if ($Dir -eq "down") { $sign = -1 }
$delta = 120 * $N * $sign
[S]::mouse_event(0x0800, 0, 0, $delta, [IntPtr]::Zero)
Start-Sleep -Milliseconds 500
Write-Output ("scrolled {0} x{1} at {2},{3}" -f $Dir, $N, $X, $Y)
