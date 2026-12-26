# Troubleshooting

| Symptom | Cause | Fix |
| --- | --- | --- |
| `dotnet` targets net8.0 or command fails | .NET 10 SDK missing | Install .NET 10 SDK and reopen the terminal |
| `NETSDK1045` | Project targets a newer framework than the SDK | Confirm `dotnet --version` starts with 10 |
| `samples/orders.json` not found | Command run from the wrong folder | Run from the module repository root |
| `pytest` not found | Virtual environment not activated | Activate `.venv` and reinstall requirements |
| Python totals differ | `float` used instead of `Decimal` | Keep money as `Decimal` |
| Receipt file locked | Writer not disposed | Use `using` / `with` |
