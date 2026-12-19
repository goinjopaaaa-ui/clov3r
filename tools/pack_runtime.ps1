param(
    [string]$DeployDir = (Join-Path (Split-Path -Parent $PSScriptRoot) 'runtime_assets'),
    [string]$OutZip = (Join-Path (Split-Path -Parent $PSScriptRoot) 'src\runtime\runtime.zip'),
    [string]$RegistryExe = (Join-Path $PSScriptRoot 'Clov3r Registry.exe')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$folders = @('Localization', 'Help', 'Lib', 'Icons', 'Media')

if (-not (Test-Path -LiteralPath $RegistryExe)) {
    throw "Registry exe not found: $RegistryExe"
}

$outDir = Split-Path -Parent $OutZip
if (-not (Test-Path -LiteralPath $outDir)) {
    New-Item -ItemType Directory -Path $outDir -Force | Out-Null
}
if (Test-Path -LiteralPath $OutZip) {
    Remove-Item -LiteralPath $OutZip -Force
}

$zip = [System.IO.Compression.ZipFile]::Open($OutZip, [System.IO.Compression.ZipArchiveMode]::Create)
$count = 0
$totalBytes = 0

function Add-ZipFile {
    param([string]$Source, [string]$EntryName)
    $entry = [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $Source, $EntryName, [System.IO.Compression.CompressionLevel]::Optimal)
    $script:count++
    $script:totalBytes += (Get-Item -LiteralPath $Source).Length
}

try {
    Add-ZipFile -Source $RegistryExe -EntryName 'Clov3r Registry.exe'
    foreach ($folder in $folders) {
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
            Add-ZipFile -Source $file.FullName -EntryName ($folder + '/' + $rel)
        }
    }
}
finally {
    $zip.Dispose()
}

$info = Get-Item -LiteralPath $OutZip
Write-Output ("runtime zip: entries=" + $count + " sourceBytes=" + $totalBytes + " zipBytes=" + $info.Length + " path=" + $OutZip)
