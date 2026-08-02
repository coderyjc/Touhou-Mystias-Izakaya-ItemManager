param(
    [string]$GameDir = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = $PSScriptRoot
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$stubSrc = Join-Path $repoRoot "src\Stubs"
$stubBin = Join-Path $repoRoot "build\stubs"
$distDir = Join-Path $repoRoot "dist"
$pluginOut = Join-Path $distDir "ItemManager.dll"
$sourceFile = Join-Path $repoRoot "src\ItemManagerPlugin.cs"
$itemsCsv = Join-Path $repoRoot "config\items.csv"

if (!(Test-Path -LiteralPath $csc -PathType Leaf)) {
    throw "Cannot find csc.exe at $csc"
}

New-Item -ItemType Directory -Path $stubBin -Force | Out-Null
New-Item -ItemType Directory -Path $distDir -Force | Out-Null

function Invoke-Csc {
    & $csc @args
    if ($LASTEXITCODE -ne 0) {
        throw "csc failed with exit code $LASTEXITCODE"
    }
}

Invoke-Csc /nologo /target:library /out:"$stubBin\Il2CppInterop.Runtime.dll" "$stubSrc\Il2CppInterop.Runtime.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\Il2Cppmscorlib.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" "$stubSrc\Il2Cppmscorlib.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\UnityEngine.CoreModule.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" "$stubSrc\UnityEngine.CoreModule.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\UnityEngine.IMGUIModule.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" /r:"$stubBin\Il2Cppmscorlib.dll" /r:"$stubBin\UnityEngine.CoreModule.dll" "$stubSrc\UnityEngine.IMGUIModule.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\UnityEngine.InputLegacyModule.dll" /r:"$stubBin\UnityEngine.CoreModule.dll" "$stubSrc\UnityEngine.InputLegacyModule.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\BepInEx.Core.dll" "$stubSrc\BepInEx.Core.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\BepInEx.Unity.IL2CPP.dll" /r:"$stubBin\BepInEx.Core.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" "$stubSrc\BepInEx.Unity.IL2CPP.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\Assembly-CSharp-firstpass.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" /r:"$stubBin\Il2Cppmscorlib.dll" /r:"$stubBin\UnityEngine.CoreModule.dll" "$stubSrc\Assembly-CSharp-firstpass.cs"
Invoke-Csc /nologo /target:library /out:"$stubBin\Assembly-CSharp.dll" /r:"$stubBin\Il2CppInterop.Runtime.dll" /r:"$stubBin\Il2Cppmscorlib.dll" /r:"$stubBin\Assembly-CSharp-firstpass.dll" "$stubSrc\Assembly-CSharp.cs"

Invoke-Csc /nologo /codepage:65001 /target:library /out:"$pluginOut" `
    /r:"$stubBin\BepInEx.Core.dll" `
    /r:"$stubBin\BepInEx.Unity.IL2CPP.dll" `
    /r:"$stubBin\Il2CppInterop.Runtime.dll" `
    /r:"$stubBin\Il2Cppmscorlib.dll" `
    /r:"$stubBin\UnityEngine.CoreModule.dll" `
    /r:"$stubBin\UnityEngine.IMGUIModule.dll" `
    /r:"$stubBin\UnityEngine.InputLegacyModule.dll" `
    /r:"$stubBin\Assembly-CSharp-firstpass.dll" `
    /r:"$stubBin\Assembly-CSharp.dll" `
    "$sourceFile"

Write-Host "Built $pluginOut"

if (![string]::IsNullOrWhiteSpace($GameDir)) {
    if (!(Test-Path -LiteralPath $GameDir -PathType Container)) {
        throw "GameDir does not exist: $GameDir"
    }

    $pluginDir = Join-Path $GameDir "BepInEx\plugins"
    $configDir = Join-Path $GameDir "BepInEx\config\ItemManager"
    New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
    New-Item -ItemType Directory -Path $configDir -Force | Out-Null
    Copy-Item -LiteralPath $pluginOut -Destination (Join-Path $pluginDir "ItemManager.dll") -Force
    Copy-Item -LiteralPath $itemsCsv -Destination (Join-Path $configDir "items.csv") -Force
    Write-Host "Installed files to $GameDir"
}
