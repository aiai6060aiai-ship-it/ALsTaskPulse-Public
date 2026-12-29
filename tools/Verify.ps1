# SPDX-License-Identifier: MPL-2.0
# Verify local release integrity without adding a machine trust anchor.
param([version]$Version)
$ErrorActionPreference='Stop'
if(!$Version){$Version=[version]([xml](Get-Content -LiteralPath "$PSScriptRoot\..\package\AppxManifest.xml" -Raw)).Package.Identity.Version}
$tag=$Version.ToString(3)
$dir=(Resolve-Path (Join-Path $PSScriptRoot '..\artifacts')).Path
if($tag -ne '1.0.0'){$dir=Join-Path $dir $tag}
$package=Join-Path $dir "ALsTaskPulse_${tag}_x64.msix"
$zip=[IO.Compression.ZipFile]::OpenRead($package)
try {
    Add-Type -AssemblyName System.Security.Cryptography.Pkcs
    $data=[IO.MemoryStream]::new()
    $sign=$zip.GetEntry('AppxSignature.p7x').Open()
    $sign.CopyTo($data)
    $sign.Dispose()
    $cms=[Security.Cryptography.Pkcs.SignedCms]::new()
    $cms.Decode($data.ToArray()[4..($data.Length-1)])
    $data.Dispose()
    $cms.CheckSignature($true)
    $public=[System.Security.Cryptography.X509Certificates.X509Certificate2]::new((Join-Path $dir 'ALsTaskPulse.cer'))
    if($cms.SignerInfos.Count -ne 1 -or $cms.SignerInfos[0].Certificate.Thumbprint -ne $public.Thumbprint){ throw 'Package signer differs from exported certificate' }
    $mapStream=$zip.GetEntry('AppxBlockMap.xml').Open()
    $reader=[IO.StreamReader]::new($mapStream)
    [xml]$map=$reader.ReadToEnd()
    $reader.Dispose()
    $buffer=[byte[]]::new(65536)
    $hasher=[Security.Cryptography.SHA256]::Create()
    $blocks=0
    $files=0
    foreach($file in $map.BlockMap.File) {
        $name=[Uri]::UnescapeDataString($file.Name.Replace('\','/'))
        $entry=$zip.GetEntry($name)
        if(!$entry -or ($entry.Length -ne [long]$file.Size)){throw "File mismatch $name"}
        $stream=$entry.Open()
        try {
            foreach($block in $file.Block){
                $bytes=$stream.ReadAtLeast($buffer,65536,$false)
                if([Convert]::ToBase64String($hasher.ComputeHash($buffer,0,$bytes)) -ne $block.Hash){throw "Block mismatch $name"}
                $blocks++
            }
            if($stream.ReadByte() -ne -1){throw "Extra bytes $name"}
            $files++
        } finally {$stream.Dispose()}
    }
    $hasher.Dispose()
    # Validate the portable notices and the signed package against this source tree.
    $sourceRoot=Split-Path -Parent $PSScriptRoot
    $legal=@('LICENSE','SOURCE.md','TRADEMARKS.md','ASSETS.md','THIRD_PARTY_NOTICES.md')
    $legal+=@(Get-ChildItem -LiteralPath (Join-Path $sourceRoot 'licenses') -File -Filter '*.txt' |
        ForEach-Object { 'licenses/'+$_.Name })
    foreach($relative in $legal){
        $expected=(Get-FileHash -LiteralPath (Join-Path $sourceRoot $relative) -Algorithm SHA256).Hash
        $copy=Join-Path $dir "Legal/$relative"
        if((Get-FileHash -LiteralPath $copy -Algorithm SHA256).Hash -ne $expected){
            throw "Portable notice mismatch $relative"
        }
        $entry=$zip.GetEntry("Legal/$relative")
        if(!$entry){throw "Missing MSIX notice $relative"}
        $stream=$entry.Open()
        try{
            if((Get-FileHash -InputStream $stream -Algorithm SHA256).Hash -ne $expected){
                throw "MSIX notice mismatch $relative"
            }
        }finally{$stream.Dispose()}
    }
    Write-Output "Verified $($legal.Count) legal documents in both outputs"
    Write-Output "Verified CMS signature and matched public certificate $($public.Thumbprint)"
    Write-Output "Verified $files files and $blocks blocks against AppxBlockMap.xml"
    $public.Dispose()
}finally{ $zip.Dispose() }
Get-ChildItem -LiteralPath $dir -File | Where-Object Extension -In @('.msix','.exe','.cer') | Get-FileHash -Algorithm SHA256 | ForEach-Object {"$($_.Hash)  $([IO.Path]::GetFileName($_.Path))"}
