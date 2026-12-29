# SPDX-License-Identifier: MPL-2.0
#requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PortableZip,
    [Parameter(Mandatory)][ValidatePattern('^[0-9a-fA-F]{64}$')][string]$Sha256,
    [string]$Compiler = 'ISCC.exe',
    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$manifest = [xml](Get-Content -LiteralPath "$project\package\AppxManifest.xml" -Raw)
$version = ([version]$manifest.Package.Identity.Version).ToString(3)
$zip = (Get-Item -LiteralPath $PortableZip).FullName
if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $Sha256) {
    throw 'Portable archive SHA-256 mismatch.'
}
$iscc = (Get-Command -Name $Compiler -CommandType Application -ErrorAction Stop).Source
if (!$OutputDirectory) { $OutputDirectory = Join-Path $project "artifacts\$version" }
$out = [IO.Directory]::CreateDirectory([IO.Path]::GetFullPath($OutputDirectory)).FullName
$name = "ALsTaskPulse-$version-win-x64-Setup.exe"
$target = Join-Path $out $name
if ((Test-Path -LiteralPath $target) -or (Test-Path -LiteralPath "$target.sha256")) {
    throw 'Choose an output directory without an existing installer or checksum.'
}

# Accept exactly the application and its legal files. Never pack a working directory.
$files = @('ALsTaskPulse.exe', 'Legal/LICENSE', 'Legal/SOURCE.md', 'Legal/ASSETS.md',
    'Legal/THIRD_PARTY_NOTICES.md', 'Legal/TRADEMARKS.md')
$files += @('Apache-2.0', 'CC-BY-4.0', 'CsWinRT-MIT', 'DotNet-MIT', 'DotNet-Third-Party-Notices',
    'Microsoft-NET-Library', 'Microsoft-Windows-SDK', 'SQLite-Public-Domain',
    'WPF-Third-Party-Notices', 'WinForms-Third-Party-Notices') | ForEach-Object { "Legal/licenses/$_.txt" }

$stage = [IO.Directory]::CreateTempSubdirectory('PulseSetup-').FullName
try {
    $archive = [IO.Compression.ZipFile]::OpenRead($zip)
    try {
        if ($archive.Entries.Count -ne $files.Count) { throw 'Unexpected portable file count.' }
        foreach ($file in $files) {
            $entry = $archive.GetEntry("ALsTaskPulse/$file")
            if (!$entry -or $entry.Length -eq 0) { throw "Missing portable file $file" }
            $path = Join-Path $stage "ALsTaskPulse/$file"
            [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $path)
        }
    } finally { $archive.Dispose() }

    $exe = Get-Item -LiteralPath "$stage\ALsTaskPulse\ALsTaskPulse.exe"
    if ($exe.VersionInfo.ProductName -ne 'ALsTaskPulse' -or
        ($exe.VersionInfo.ProductVersion -split '\+')[0] -ne $version) {
        throw 'Program identity or version does not match the package manifest.'
    }

    $legal = Join-Path $stage 'ALsTaskPulse\Legal\licenses'
    $terms = @(
        "ALsTaskPulse $version  ·  Windows x64"
        '本版使用 Codex 桌面版的本地记录追踪任务。请先安装 Codex 桌面版并完成一次本地聊天。'
        '安装后可从托盘的「许可与源码」查看程序、素材和第三方组件的完整授权说明。'
        '程序代码采用 MPL-2.0。下列条款仅适用于随附的微软组件。'
        '一、Microsoft .NET Library'
        (Get-Content -LiteralPath "$legal\Microsoft-NET-Library.txt" -Raw -Encoding utf8)
        '二、Microsoft Windows SDK'
        (Get-Content -LiteralPath "$legal\Microsoft-Windows-SDK.txt" -Raw -Encoding utf8)
    )
    $terms | Set-Content -LiteralPath "$stage\Components.txt" -Encoding utf8BOM
    & $iscc --no-ide-signtools "--define=ReleaseVersion=$version" "--define=Stage=$stage" `
        "--output-dir=$stage" "$project\package\ALsTaskPulse.iss"
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup exited with code $LASTEXITCODE." }
    $built = Join-Path $stage $name
    $hash = (Get-FileHash -LiteralPath $built -Algorithm SHA256).Hash.ToLowerInvariant()
    [IO.File]::Copy($built, $target, $false)
    [IO.File]::WriteAllText("$target.sha256", "$hash  $name`n", [Text.Encoding]::ASCII)
    Write-Output "$hash  $name"
} finally {
    # Remove only the fresh random staging directory created by this invocation.
    $info = Get-Item -LiteralPath $stage -Force
    if ($info.FullName -eq $stage -and $info.Parent.FullName -eq [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -and
        $info.Name.StartsWith('PulseSetup-') -and !$info.LinkType) {
        Remove-Item -LiteralPath $info.FullName -Recurse -Force
    }
}
