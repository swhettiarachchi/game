# Joins the ten pictures of a folder into one overview.png, five per row.
param([Parameter(Mandatory)][string]$Folder, [int]$Width = 400)
Add-Type -AssemblyName System.Drawing
$files = Get-ChildItem $Folder -Filter '*.png' | Where-Object Name -match '^\d' | Sort-Object Name
$h = [int]($Width * 2400 / 1080); $rows = [math]::Ceiling($files.Count / 5)
$sheet = New-Object Drawing.Bitmap (($Width + 6) * 5), (($h + 6) * $rows)
$g = [Drawing.Graphics]::FromImage($sheet); $g.InterpolationMode = 'HighQualityBicubic'; $i = 0
foreach ($f in $files) { $p = [Drawing.Image]::FromFile($f.FullName); $g.DrawImage($p, ($i % 5) * ($Width + 6), [math]::Floor($i / 5) * ($h + 6), $Width, $h); $p.Dispose(); $i++ }
$g.Dispose(); $sheet.Save((Join-Path (Resolve-Path $Folder) 'overview.png')); $sheet.Dispose()
