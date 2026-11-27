$a=[System.Reflection.Assembly]::LoadFile("D:\steam\steamapps\workshop\content\2868840\3747508952\figure_Saya.dll")
$a.GetManifestResourceNames() | ForEach-Object { $_ }
$out="E:\ai\杀戮尖塔2mod\_decomp_saya\res"
New-Item -ItemType Directory -Force -Path $out | Out-Null
foreach($n in $a.GetManifestResourceNames()){
  $s=$a.GetManifestResourceStream($n)
  $f=Join-Path $out ($n -replace '[^A-Za-z0-9._-]','_')
  $fs=[System.IO.File]::Create($f)
  $s.CopyTo($fs); $fs.Close(); $s.Close()
  Write-Output ("{0} -> {1} ({2} bytes)" -f $n, $f, (Get-Item $f).Length)
}