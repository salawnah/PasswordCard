# Run this after changing Resources\AppIcon\appicon.svg. It rebuilds the Windows icon, which MAUI makes in one size only,
# and the installer's pictures.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot
# The build can reuse pictures of the old design, so remove them first.
Get-ChildItem (Join-Path $root 'obj') -Recurse -Force | Where-Object { $_.Name -eq 'resizetizer' -or $_.Name -like 'mauiimage.*' } |
    Remove-Item -Recurse -Force
dotnet build (Join-Path $root 'PasswordCard.csproj') -f net10.0-windows10.0.19041.0 -c Release -r win-x64
if ($LASTEXITCODE -ne 0) { throw 'Building the app failed.' }
$pngs = Join-Path $root 'obj\Release\net10.0-windows10.0.19041.0\win-x64\resizetizer\r'
$large = [Drawing.Image]::FromFile((Join-Path $pngs 'appiconLogo.altform-unplated_targetsize-256.png'))

function New-Picture($width, $height, $color, $size) {
    $bitmap = New-Object Drawing.Bitmap $width, $height
    $g = [Drawing.Graphics]::FromImage($bitmap)
    $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
    $g.Clear($color)
    $area = New-Object Drawing.Rectangle ([int](($width - $size) / 2)), ([int](($height - $size) / 2)), $size, $size
    $wrap = New-Object Drawing.Imaging.ImageAttributes; $wrap.SetWrapMode('TileFlipXY')
    $g.DrawImage($large, $area, 0, 0, $large.Width, $large.Height, 'Pixel', $wrap)
    $g.Dispose()
    $bitmap
}

# An .ico file is a list of sizes followed by a picture for each: a PNG for 256, plain bitmaps for the rest.
$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$images = foreach ($size in $sizes) {
    $stream = New-Object IO.MemoryStream
    $picture = New-Picture $size $size ([Drawing.Color]::Transparent) $size
    if ($size -eq 256) { $picture.Save($stream, [Drawing.Imaging.ImageFormat]::Png) }
    else {
        $w = New-Object IO.BinaryWriter $stream
        # Header: its length, width, double height (picture and mask), 1 plane, 32 bits, then unused fields.
        $w.Write([int]40); $w.Write([int]$size); $w.Write([int](2 * $size)); $w.Write([int16]1); $w.Write([int16]32)
        1..6 | ForEach-Object { $w.Write([int]0) }
        for ($y = $size - 1; $y -ge 0; $y--) { for ($x = 0; $x -lt $size; $x++) { $w.Write($picture.GetPixel($x, $y).ToArgb()) } }
        $w.Write((New-Object byte[] ([math]::Ceiling($size / 32) * 4 * $size))) # empty mask: the colors carry transparency
    }
    , $stream.ToArray()
}
$file = New-Object IO.MemoryStream
$writer = New-Object IO.BinaryWriter $file
$writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $edge = [byte]($sizes[$i] % 256) # 0 means 256
    $writer.Write($edge); $writer.Write($edge); $writer.Write([uint16]0)
    $writer.Write([uint16]1); $writer.Write([uint16]32)
    $writer.Write([uint32]$images[$i].Length); $writer.Write([uint32]$offset)
    $offset += $images[$i].Length
}
foreach ($image in $images) { $writer.Write([byte[]]$image) }
[IO.File]::WriteAllBytes((Join-Path $root 'Platforms\Windows\appicon.ico'), $file.ToArray())

$bmp = [Drawing.Imaging.ImageFormat]::Bmp
(New-Picture 147 147 ([Drawing.Color]::White) 141).Save((Join-Path $PSScriptRoot 'wizard-small.bmp'), $bmp)
(New-Picture 410 785 ([Drawing.ColorTranslator]::FromHtml('#FCE6DA')) 256).Save((Join-Path $PSScriptRoot 'wizard-large.bmp'), $bmp)
$large.Dispose()
