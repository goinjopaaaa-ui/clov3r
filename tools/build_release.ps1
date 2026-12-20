$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) {
    throw "C# compiler not found: $csc"
}

# 1. Build the small helper that registers .bp/.bpi/.bpm file associations.
& $csc /nologo /target:winexe /optimize+ /out:"$root\tools\Clov3r Registry.exe" "$root\tools\clov3r_registry.cs"
if ($LASTEXITCODE -ne 0) {
    throw "Registry helper build failed"
}

# 2. Pack the embedded runtime into two archives (v1.2.0):
#    runtime.zip - Localization, Help, Lib, Icons and the helper (extracted at startup);
#    media.zip   - Media (EV3 brick images and sounds, extracted lazily on first use).
& powershell -NoProfile -ExecutionPolicy Bypass -File "$root\tools\pack_runtime.ps1" -DeployDir "$root\runtime_assets" -OutZip "$root\src\runtime\runtime.zip" -OutMediaZip "$root\src\runtime\media.zip" -RegistryExe "$root\tools\Clov3r Registry.exe"
if ($LASTEXITCODE -ne 0) {
    throw "Runtime pack failed"
}

# 3. Build the Release executable (runtime archives and DLLs are embedded into Clov3r.exe).
Push-Location "$root\src"
try {
    dotnet build -c Release
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build failed"
    }
}
finally {
    Pop-Location
}

$out = Join-Path $root 'src\bin\Release\net48\Clov3r.exe'
Write-Output ("Built: " + $out + " (" + (Get-Item -LiteralPath $out).Length + " bytes)")
