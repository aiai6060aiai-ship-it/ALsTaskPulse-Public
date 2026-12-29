# SPDX-License-Identifier: MPL-2.0
param([switch]$Offline,[switch]$SkipPackage,[switch]$TestWindows)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try{
    $feed=@()
    if($Offline){$feed=@("-p:RestoreSources=$env:USERPROFILE\.nuget\packages")}
    & .\tools\Icons.ps1
    dotnet build .\ALsTaskPulse.slnx -m:1 --nologo -c Release @feed
    if($LASTEXITCODE){throw 'Build failed'}
    $test='.\tests\bin\Release\net10.0-windows10.0.19041.0\win-x64\Pulse.Tests.exe'
    & $test
    if($LASTEXITCODE){throw 'Tests failed'}
    if($TestWindows){
        & $test --licenses
        if($LASTEXITCODE){throw 'License viewer checks failed'}
        & $test --failures
        if($LASTEXITCODE){throw 'Retained failure checks failed'}
        & $test --history
        if($LASTEXITCODE){throw 'Chat history checks failed'}
        & $test --request-window
        if($LASTEXITCODE){throw 'Docked request size test failed'}
        & $test --ui
        if($LASTEXITCODE){throw 'Overlay tests failed'}
        & $test --interaction
        if($LASTEXITCODE){throw 'Window motion and scroll checks failed'}
        & $test --morph
        if($LASTEXITCODE){throw 'Continuous dock spring checks failed'}
        & $test --hover-motion
        if($LASTEXITCODE){throw 'Hover motion checks failed'}
        & $test --notification-motion
        if($LASTEXITCODE){throw 'Notification and drawer concurrency checks failed'}
        & $test --height
        if($LASTEXITCODE){throw 'Continuous drawer height checks failed'}
        & $test --gallery
        if($LASTEXITCODE){throw 'Skin gallery checks failed'}
        & $test --journeys
        if($LASTEXITCODE){throw 'Travel and space skin checks failed'}
        & $test --motions
        if($LASTEXITCODE){throw 'Motion gallery checks failed'}
        & $test --styles
        if($LASTEXITCODE){throw 'Motion and skin selection checks failed'}
        & $test --op
        if($LASTEXITCODE){throw 'Pixel and curved dock checks failed'}
        & $test --continuous
        if($LASTEXITCODE){throw 'Continuous projection and counter checks failed'}
        & $test --entry
        if($LASTEXITCODE){throw 'Badge entrance checks failed'}
        & $test --wheel
        if($LASTEXITCODE){throw 'Running count wheel checks failed'}
        & $test --icons
        if($LASTEXITCODE){throw 'Icon checks failed'}
        & $test --icon-size
        if($LASTEXITCODE){throw 'Icon size checks failed'}
        & $test --book
        if($LASTEXITCODE){throw 'Spellbook page turn checks failed'}
        & $test --emblems
        if($LASTEXITCODE){throw 'Collapsed emblem motion checks failed'}
        & $test --plume
        if($LASTEXITCODE){throw 'Knight plume motion checks failed'}
        & $test --refresh
        if($LASTEXITCODE){throw 'High refresh rate checks failed'}
        & $test --busy-frames
        if($LASTEXITCODE){throw 'Busy dispatcher checks failed'}
        & $test --attention
        if($LASTEXITCODE){throw 'Notification-only light checks failed'}
        & $test --symbols
        if($LASTEXITCODE){throw 'Task symbol motion checks failed'}
        & $test --continuity
        if($LASTEXITCODE){throw 'Dock host continuity checks failed'}
        & $test --live-preview
        if($LASTEXITCODE){throw 'Live preview checks failed'}
        & $test --support
        if($LASTEXITCODE){throw 'Support link checks failed'}
        & $test --hover
        if($LASTEXITCODE){throw 'Task hover checks failed'}
        & $test --toast
        if($LASTEXITCODE){throw 'Toast motion checks failed'}
        & $test --delivery
        if($LASTEXITCODE){throw 'Notification timing and list checks failed'}
    }
    $manifest=[xml](Get-Content -LiteralPath '.\package\AppxManifest.xml' -Raw)
    $version=([version]$manifest.Package.Identity.Version).ToString(3)
    dotnet publish .\src\ALsTaskPulse.csproj --nologo -r win-x64 -c Release --self-contained true -p:DebugType=None -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o "artifacts\$version" @feed
    if($LASTEXITCODE){throw 'Portable publish failed'}
    if(!$SkipPackage){
        dotnet publish .\src\ALsTaskPulse.csproj --nologo -r win-x64 -c Release --self-contained true -p:DebugType=None -o .build\win64 @feed
        if($LASTEXITCODE){throw 'MSIX publish failed'}
        & .\tools\Package.ps1
    }
}finally{ Pop-Location }
