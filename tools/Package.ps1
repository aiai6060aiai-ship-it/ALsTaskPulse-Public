# SPDX-License-Identifier: MPL-2.0
# Requires PowerShell 7. Creates an ephemeral signing identity and exports only its public certificate.
param([string]$Publisher='CN=ALsTaskPulse')
$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$build=Join-Path $root '.build'
$manifest=[xml](Get-Content -LiteralPath "$root\package\AppxManifest.xml" -Raw)
$version=([version]$manifest.Package.Identity.Version).ToString(3)
$out=Join-Path $root "artifacts\$version"
$folder=Join-Path $build 'win64'
$sdk=Join-Path $build 'sdk\bin\10.0.26100.0\x64'
if(!(Test-Path -LiteralPath "$sdk\makeappx.exe")){
    $nupkg=Join-Path $build 'sdk-tools.nupkg'
    if(!(Test-Path -LiteralPath $nupkg)){
        Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/microsoft.windows.sdk.buildtools/10.0.26100.9457/microsoft.windows.sdk.buildtools.10.0.26100.9457.nupkg' -OutFile $nupkg -TimeoutSec 140
    }
    if((Get-FileHash -LiteralPath $nupkg).Hash -ne '4C2E0D85F3490E7F7C065C35B4C47FE913B1BC9627E9711AE349B2CDC7EDC791'){throw 'SDK archive hash mismatch'}
    Expand-Archive -LiteralPath $nupkg -DestinationPath "$build\sdk" -Force
}
foreach($name in @('signtool.exe','makeappx.exe')){
    $signature=Get-AuthenticodeSignature -LiteralPath (Join-Path $sdk $name)
    if($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notlike '*Microsoft Corporation*'){throw "SDK signature failed $name"}
}
New-Item -ItemType Directory -Path $out,"$folder\Assets" -Force | Out-Null
Copy-Item -LiteralPath "$root\package\AppxManifest.xml" -Destination $folder -Force
foreach($size in @(44,50,150)){Copy-Item -LiteralPath "$root\src\Assets\Logo$size.png" -Destination "$folder\Assets" -Force}
$msix=Join-Path $out "ALsTaskPulse_${version}_x64.msix"
& "$sdk\makeappx.exe" pack /d $folder /p $msix /o /v 2>&1 | Out-File "$build\pack.log"
if($LASTEXITCODE -ne 0){Get-Content "$build\pack.log" -Tail 12;throw 'makeappx failed'}
$key=[Security.Cryptography.RSA]::Create(3072)
$pfx=Join-Path $build ([guid]::NewGuid().ToString('N')+'.pfx')
try{
    $request=[Security.Cryptography.X509Certificates.CertificateRequest]::new($Publisher,$key,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pkcs1)
    $request.CertificateExtensions.Add([Security.Cryptography.X509Certificates.X509BasicConstraintsExtension]::new($false,$false,0,$true))
    $request.CertificateExtensions.Add([Security.Cryptography.X509Certificates.X509KeyUsageExtension]::new([Security.Cryptography.X509Certificates.X509KeyUsageFlags]::DigitalSignature,$true))
    $purposes=[Security.Cryptography.OidCollection]::new()
    $null=$purposes.Add([Security.Cryptography.Oid]::new('1.3.6.1.5.5.7.3.3'))
    $request.CertificateExtensions.Add([Security.Cryptography.X509Certificates.X509EnhancedKeyUsageExtension]::new($purposes,$true))
    $cert=$request.CreateSelfSigned([DateTimeOffset]::UtcNow.AddMinutes(-10),[DateTimeOffset]::UtcNow.AddYears(2))
    $password=[Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
    [IO.File]::WriteAllBytes($pfx,$cert.Export([Security.Cryptography.X509Certificates.X509ContentType]::Pfx,$password))
    & "$sdk\signtool.exe" sign /fd SHA256 /f $pfx /p $password $msix
    if($LASTEXITCODE -ne 0){throw 'signtool failed'}
    $publicFile=Join-Path $out 'ALsTaskPulse.cer'
    [IO.File]::WriteAllBytes($publicFile,$cert.Export([Security.Cryptography.X509Certificates.X509ContentType]::Cert))
    $signed=Get-AuthenticodeSignature -LiteralPath $msix
    if($signed.SignerCertificate.Thumbprint -ne $cert.Thumbprint -or $signed.Status -eq 'HashMismatch'){throw 'Signature cross-check failed'}
    Write-Output "Signer $($cert.Thumbprint) / machine trust $($signed.Status)"
}finally{
    if(Test-Path -LiteralPath $pfx){Remove-Item -LiteralPath $pfx -Force}
    if($cert){$cert.Dispose()}
    $key.Dispose()
}
