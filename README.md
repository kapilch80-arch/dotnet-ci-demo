# dotnet-ci-demo

A minimal **.NET Core (C#)** solution used to demonstrate automated CI bootstrapping.

- `src/Calculator` — a small class library (`Add`, `Subtract`, `Multiply`, `Divide`).
- `tests/Calculator.Tests` — xUnit tests for the library.

There is intentionally **no CI workflow** in this repo — it's meant to have one
generated and added via a pull request.

## Build & test locally

```bash
dotnet restore
dotnet build --configuration Release
dotnet test
```
