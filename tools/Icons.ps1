# SPDX-License-Identifier: MPL-2.0
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$folder = Join-Path $PSScriptRoot '..\src\Assets'
New-Item -ItemType Directory -Path $folder -Force | Out-Null
function New-PulsePng([int]$Size) {
    $image = [Drawing.Bitmap]::new($Size,$Size)
    $draw = [Drawing.Graphics]::FromImage($image)
    $draw.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $draw.ScaleTransform($Size / 256.0, $Size / 256.0)
    $path = [Drawing.Drawing2D.GraphicsPath]::new()
    $path.AddArc(6,6,142,142,180,90)
    $path.AddArc(108,6,142,142,270,90)
    $path.AddArc(108,108,142,142,0,90)
    $path.AddArc(6,108,142,142,90,90)
    $path.CloseFigure()
    $fill=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Rectangle]::new(0,0,256,256),[Drawing.Color]::Blue,[Drawing.Color]::Cyan,48.0)
    $gradient=[Drawing.Drawing2D.ColorBlend]::new(3)
    $gradient.Colors=[Drawing.Color[]]@([Drawing.Color]::FromArgb(112,78,244),[Drawing.Color]::FromArgb(67,105,240),[Drawing.Color]::FromArgb(21,193,190))
    $gradient.Positions=[single[]]@(0,.54,1)
    $fill.InterpolationColors=$gradient
    $draw.FillPath($fill,$path)
    $pen=[Drawing.Pen]::new([Drawing.Color]::White,15)
    $pen.LineJoin=[Drawing.Drawing2D.LineJoin]::Round
    $pen.StartCap=$pen.EndCap=[Drawing.Drawing2D.LineCap]::Round
    $p=[Drawing.Point[]]@([Drawing.Point]::new(43,130),[Drawing.Point]::new(85,130),[Drawing.Point]::new(110,60),[Drawing.Point]::new(145,197),[Drawing.Point]::new(170,126),[Drawing.Point]::new(213,126))
    $draw.DrawLines($pen,$p)
    $stream=[IO.MemoryStream]::new()
    $image.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
    $pen.Dispose()
    $fill.Dispose()
    $path.Dispose()
    $draw.Dispose()
    $image.Dispose()
    $bytes=$stream.ToArray()
    $stream.Dispose()
    return ,$bytes
}
foreach($s in @(44,50,150)) {
    [IO.File]::WriteAllBytes((Join-Path $folder "Logo$s.png"), (New-PulsePng $s))
}
$sizes=@(16,20,24,32,40,48,64,128,256)
$ico=[IO.BinaryWriter]::new([IO.File]::Create((Join-Path $folder 'Pulse.ico')))
try {
    $ico.Write([uint16]0)
    $ico.Write([uint16]1)
    $ico.Write([uint16]$sizes.Count)
    $offset=6+16*$sizes.Count
    $payload=[Collections.Generic.List[byte[]]]::new()
    foreach($s in $sizes) {
        $png=New-PulsePng $s
        $payload.Add($png)
        $ico.Write([byte]($s % 256))
        $ico.Write([byte]($s % 256))
        $ico.Write([uint16]0)
        $ico.Write([uint16]1)
        $ico.Write([uint16]32)
        $ico.Write([uint32]$png.Length)
        $ico.Write([uint32]$offset)
        $offset+=$png.Length
    }
    foreach($item in $payload){ $ico.Write([byte[]]$item) }
} finally { $ico.Dispose() }
