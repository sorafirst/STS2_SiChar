param([string]$Keys)
Add-Type -AssemblyName System.Windows.Forms
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class K1 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int cx, int cy, uint f);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
}
"@
$p = Get-Process SlayTheSpire2 | Select-Object -First 1
$h = $p.MainWindowHandle
[K1]::SetWindowPos($h, [IntPtr](-1), 0, 0, 0, 0, 0x0003) | Out-Null
[K1]::SetForegroundWindow($h) | Out-Null
Start-Sleep -Milliseconds 350
[System.Windows.Forms.SendKeys]::SendWait($Keys)
Start-Sleep -Milliseconds 250
$fg = [K1]::GetForegroundWindow()
[K1]::SetWindowPos($h, [IntPtr](-2), 0, 0, 0, 0, 0x0003) | Out-Null
Write-Output ("keys {0} fgMatch={1}" -f $Keys, ($fg -eq $h))
