$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $root

Write-Host "dotnet $(dotnet --version)"
dotnet test OrderProcessing.slnx --nologo
dotnet run --project labs\lab-01-runtime\dotnet\RuntimeInspector.csproj --nologo
dotnet run --project labs\order-processing\dotnet\src\OrderProcessing.Cli\OrderProcessing.Cli.csproj --nologo

$python = Join-Path $root "labs\order-processing\python\.venv\Scripts\python.exe"
if (-not (Test-Path $python)) {
    python -m venv labs\order-processing\python\.venv
    & $python -m pip install -r labs\order-processing\python\requirements.txt
}

& $python -m pytest labs\order-processing\python
Push-Location labs\order-processing\python
& $python src\main.py
Pop-Location
python labs\lab-01-runtime\python\inspect_runtime.py

Write-Host "Module 01 verification completed."
