# SmartExpense

SmartExpense is a .NET 10 solution organized using Clean Architecture. Production projects are in `src/`; the single xUnit project is in `tests/`.

## Build and test

Run from the repository root:

- `dotnet build SmartExpense.slnx`
- `dotnet test SmartExpense.slnx`
- `dotnet run --project src/Api/SmartExpense.Api.csproj`

See [AGENTS.md](AGENTS.md) for architecture, repository constraints, and testing requirements. Existing feature and known-gap notes remain under `docs/features/` and `docs/known-gaps/`.

## Reserved areas

The README files in reserved directories explain which tooling, services, and infrastructure are not implemented. No SDK pin is set because the repository has no agreed SDK version or roll-forward policy. Existing package versions are centralized in [Directory.Packages.props](Directory.Packages.props). No license has been selected; see [LICENSE](LICENSE).
