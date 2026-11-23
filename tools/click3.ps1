param([int]$X, [int]$Y, [int]$Hold = 160)
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class M3 {
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, IntPtr e);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
}
"@
[M3]::SetProcessDPIAware() | Out-Null
$p = Get-Process SlayTheSpire2 | Select-Object -First 1
$h = $p.MainWindowHandle
if ([M3]::GetForegroundWindow() -ne $h) { [M3]::SetForegroundWindow($h) | Out-Null; Start-Sleep -Milliseconds 700 }
[M3]::SetCursorPos($X, $Y) | Out-Null
Start-Sleep -Milliseconds 300
[M3]::mouse_event(0x0002, 0, 0, 0, [IntPtr]::Zero)
Start-Sleep -Milliseconds $Hold
[M3]::mouse_event(0x0004, 0, 0, 0, [IntPtr]::Zero)
Start-Sleep -Milliseconds 400
Write-Output ("click3 {0},{1} hold={2}" -f $X, $Y, $Hold)
