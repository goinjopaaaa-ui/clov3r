param(
    [string]$DeployDir = (Join-Path (Split-Path -Parent $PSScriptRoot) 'runtime_assets'),
    [string]$OutZip = (Join-Path (Split-Path -Parent $PSScriptRoot) 'src\runtime\runtime.zip'),
    [string]$OutMediaZip = (Join-Path (Split-Path -Parent $PSScriptRoot) 'src\runtime\media.zip'),
    [string]$RegistryExe = (Join-Path $PSScriptRoot 'Clov3r Registry.exe')
)

# v1.2.0: the runtime is packed into two archives.
#   runtime.zip - files required to start the IDE (Localization, Help, Lib, Icons, Registry exe): extracted on first launch.
#   media.zip   - heavy EV3 brick help media (512 files, ~4 MB): extracted lazily on first use of the brick help.
# The Media folder is optional when packing from an existing deployment: the current src\runtime\media.zip is kept then.

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$coreFolders = @('Localization', 'Help', 'Lib', 'Icons')

if (-not (Test-Path -LiteralPath $RegistryExe)) {
    throw "Registry exe not found: $RegistryExe"
}

function New-ZipFromFiles {
    param([string]$ZipPath, [string]$BaseDir, [System.Collections.ArrayList]$Items)

    $outDir = Split-Path -Parent $ZipPath
    if (-not (Test-Path -LiteralPath $outDir)) {
        New-Item -ItemType Directory -Path $outDir -Force | Out-Null
    }
    if (Test-Path -LiteralPath $ZipPath) {
        Remove-Item -LiteralPath $ZipPath -Force
    }
    $zip = [System.IO.Compression.ZipFile]::Open($ZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
    $count = 0
    $totalBytes = 0
    try {
        foreach ($item in $Items) {
            $entry = [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $item.Source, $item.Entry, [System.IO.Compression.CompressionLevel]::Optimal)
            $count++
            $totalBytes += (Get-Item -LiteralPath $item.Source).Length
        }
    }
    finally {
        $zip.Dispose()
    }
    $info = Get-Item -LiteralPath $ZipPath
    Write-Output ("zip: entries=" + $count + " sourceBytes=" + $totalBytes + " zipBytes=" + $info.Length + " path=" + $ZipPath)
}

$coreItems = New-Object System.Collections.ArrayList
[void]$coreItems.Add(@{ Source = $RegistryExe; Entry = 'Clov3r Registry.exe' })
foreach ($folder in $coreFolders) {
    $root = Join-Path $DeployDir $folder
    if (-not (Test-Path -LiteralPath $root)) {
        throw "Folder not found: $root"
    }
    $rootFull = (Resolve-Path -LiteralPath $root).Path.TrimEnd('\')
    foreach ($file in (Get-ChildItem -LiteralPath $rootFull -Recurse -File -Force)) {
        if ($folder -eq 'Localization' -and $file.Extension -eq '.zip') {
            continue
        }
        $rel = $file.FullName.Substring($rootFull.Length + 1).Replace('\', '/')
        [void]$coreItems.Add(@{ Source = $file.FullName; Entry = ($folder + '/' + $rel) })
    }
}
New-ZipFromFiles -ZipPath $OutZip -BaseDir $DeployDir -Items $coreItems

$mediaRoot = Join-Path $DeployDir 'Media'
if (Test-Path -LiteralPath $mediaRoot) {
    $mediaItems = New-Object System.Collections.ArrayList
    $rootFull = (Resolve-Path -LiteralPath $mediaRoot).Path.TrimEnd('\')
    foreach ($file in (Get-ChildItem -LiteralPath $rootFull -Recurse -File -Force)) {
        $rel = $file.FullName.Substring($rootFull.Length + 1).Replace('\', '/')
        [void]$mediaItems.Add(@{ Source = $file.FullName; Entry = ('Media/' + $rel) })
    }
    New-ZipFromFiles -ZipPath $OutMediaZip -BaseDir $DeployDir -Items $mediaItems
}
else {
    Write-Output ("Media folder not found in " + $DeployDir + " - keeping existing " + $OutMediaZip)
}
