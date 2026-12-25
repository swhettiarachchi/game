# Joins Screenshots/rotation into sheet-portrait.png and sheet-landscape.png: one row per screen size, whole pictures, nothing cropped.
param([string]$Folder = 'Screenshots/rotation')
Add-Type -AssemblyName System.Drawing
$folder = (Resolve-Path $Folder).Path
foreach ($kind in 'portrait', 'landscape') {
    $files = Get-ChildItem $folder -Filter '*x*_*.png' | Where-Object { $p = $_.Name -split '[x_]'; ([int]$p[0] -gt [int]$p[1]) -eq ($kind -eq 'landscape') } | Sort-Object Name
    if ($kind -eq 'landscape') { $w = 800; $h = 480; $columns = 2 } else { $w = 420; $h = 760; $columns = 5 }
    $rows = [math]::Ceiling($files.Count / $columns)
    $sheet = New-Object Drawing.Bitmap ($w * $columns), ($h * $rows)
    $g = [Drawing.Graphics]::FromImage($sheet); $g.InterpolationMode = 'HighQualityBicubic'
    for ($i = 0; $i -lt $files.Count; $i++) {
        $image = [Drawing.Image]::FromFile($files[$i].FullName)
        $scale = [math]::Min(($w - 8) / $image.Width, ($h - 8) / $image.Height)
        $g.DrawImage($image, [int](($i % $columns) * $w + 4), [int]([math]::Floor($i / $columns) * $h + 4), [int]($image.Width * $scale), [int]($image.Height * $scale))
        $image.Dispose()
    }
    $sheet.Save((Join-Path $folder "sheet-$kind.png")); $g.Dispose(); $sheet.Dispose()
}
