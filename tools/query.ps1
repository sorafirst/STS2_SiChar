
Add-Type -AssemblyName System.Windows.Forms
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Q {
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
}
"@
Write-Output ("screen(before DPI aware): " + [System.Windows.Forms.SystemInformation]::PrimaryMonitorSize)
[Q]::SetProcessDPIAware() | Out-Null
Write-Output ("screen(after): " + [System.Windows.Forms.SystemInformation]::PrimaryMonitorSize)
$p = Get-Process SlayTheSpire2
$h = $p.MainWindowHandle
$r = New-Object Q+RECT
[Q]::GetWindowRect($h, [ref]$r) | Out-Null
Write-Output ("window: {0},{1} {2}x{3}" -f $r.Left,$r.Top,($r.Right-$r.Left),($r.Bottom-$r.Top))
$c = New-Object Q+RECT
[Q]::GetClientRect($h, [ref]$c) | Out-Null
$pt = New-Object Q+POINT
[Q]::ClientToScreen($h, [ref]$pt) | Out-Null
Write-Output ("client: {0}x{1} at {2},{3}" -f ($c.Right-$c.Left),($c.Bottom-$c.Top),$pt.X,$pt.Y)
