
Add-Type @"
using System;
using System.Runtime.InteropServices;
public struct RECT { public int Left, Top, Right, Bottom; }
public class Q {
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern IntPtr FindWindow(string c, string n);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
}
"@
[Q]::SetProcessDPIAware() | Out-Null
$h = [Q]::FindWindow($null, "Slay the Spire 2")
if ($h -eq [IntPtr]::Zero) { $h = [Q]::GetForegroundWindow() }
[Q]::ShowWindow($h, 9) | Out-Null
[Q]::SetForegroundWindow($h) | Out-Null
Start-Sleep -Milliseconds 400
$r = New-Object RECT
[Q]::GetWindowRect($h, [ref]$r) | Out-Null
"handle=$h left=$($r.Left) top=$($r.Top) w=$($r.Right-$r.Left) h=$($r.Bottom-$r.Top)"
