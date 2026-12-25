# The browser pictures are larger than the icon. Cuts every icon to its own size.
param([string]$Folder = "$PSScriptRoot\..\unity\Assets\_Game\UI\Icons")
Add-Type -AssemblyName System.Drawing
foreach ($f in Get-ChildItem $Folder -Filter *.png) {
  $w = if ($f.Name -like 'card *') { 512 } else { 192 }
  $p = [Drawing.Bitmap]::FromFile($f.FullName); if ($p.Width -eq $w -and $p.Height -eq 192) { $p.Dispose(); continue }
  $c = $p.Clone((New-Object Drawing.Rectangle 0, 0, $w, 192), [Drawing.Imaging.PixelFormat]::Format32bppArgb); $p.Dispose(); $c.Save($f.FullName); $c.Dispose()
}
