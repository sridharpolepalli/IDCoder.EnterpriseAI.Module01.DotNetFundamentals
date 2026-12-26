# Setup

Open PowerShell in this repository.

```powershell
dotnet --version
python --version
dotnet restore OrderProcessing.slnx
dotnet test OrderProcessing.slnx
```

Python lab:

```powershell
cd labs\order-processing\python
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
pytest
```

If `Activate.ps1` is blocked:

```powershell
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
```

This module does not need an API key.
