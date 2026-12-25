# Paints names and signatures out of CC0 textures. The untouched file stays beside it as *.orig. Safe to repeat.
Add-Type -AssemblyName System.Drawing
$raw = Join-Path $PSScriptRoot '..\Downloads_Fab\PolyHaven'
# file, then patches in 2048 pixels: x, y, width, height, and where to copy clean surface from (x, y)
$work = @(
  @{ f = 'wall_clock\textures\wall_clock_diff_2k.jpg'; p = @(, @(496, 1212, 128, 112, 496, 1340)) },
  @{ f = 'classic_laptop\textures\classic_laptop_diff_2k.jpg'; p = @(@(1138, 1536, 58, 122, 1040, 1536), @(916, 974, 94, 52, 916, 1030)); fill = @(6, 772, 884, 340) }
)
foreach ($w in $work) {
  $path = Join-Path $raw $w.f; $keep = "$path.orig"
  if (-not (Test-Path $keep)) { Copy-Item $path $keep }
  $from = New-Object Drawing.Bitmap $keep; $to = New-Object Drawing.Bitmap $from
  $g = [Drawing.Graphics]::FromImage($to)
  foreach ($p in $w.p) { $g.DrawImage($from, (New-Object Drawing.Rectangle $p[0], $p[1], $p[2], $p[3]), (New-Object Drawing.Rectangle $p[4], $p[5], $p[2], $p[3]), [Drawing.GraphicsUnit]::Pixel) }
  if ($w.fill) { $c = $from.GetPixel($w.fill[0] + 20, $w.fill[1] + 20); $g.FillRectangle((New-Object Drawing.SolidBrush $c), $w.fill[0], $w.fill[1], $w.fill[2], $w.fill[3]) }
  $g.Dispose(); $from.Dispose()
  $codec = [Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object MimeType -eq 'image/jpeg'
  $q = New-Object Drawing.Imaging.EncoderParameters 1; $q.Param[0] = New-Object Drawing.Imaging.EncoderParameter ([Drawing.Imaging.Encoder]::Quality), 94L
  $to.Save($path, $codec, $q); $to.Dispose(); "cleaned $($w.f)"
}
