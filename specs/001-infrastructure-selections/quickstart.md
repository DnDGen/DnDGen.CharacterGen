# Quickstart: Validating Each Commit

Run from the repository root. The commit list is in [plan.md](plan.md).

## Q1: Build

```powershell
dotnet build DnDGen.CharacterGen.sln -c Release
```

Expected: no warnings (`TreatWarningsAsErrors`).

## Q2: Unit, IoC, tables, and integration tests with coverage

Run them the way the shared `nuget-build.yml` does: the default configuration, with coverage and
`CodeCoverage.runsettings`.

```powershell
dotnet test DnDGen.CharacterGen.Tests.Unit --collect "Code Coverage;Format=cobertura" --settings CodeCoverage.runsettings --results-directory TestResults
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.IoC --collect "Code Coverage;Format=cobertura" --settings CodeCoverage.runsettings --results-directory TestResults
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.Tables --collect "Code Coverage;Format=cobertura" --settings CodeCoverage.runsettings --results-directory TestResults
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration --collect "Code Coverage;Format=cobertura" --settings CodeCoverage.runsettings --results-directory TestResults
```

Expected: all pass. The tables tests prove every rewritten table holds the same values (SC-003),
and the integration tests pass unchanged (SC-002).

## Q3: Stress tests, short run

Locally, the stress tests run in the default configuration. That is the short run
(`IsFullStress = false`). The full run (`--configuration Stress`) takes about an hour and is left
to CI, which runs it on every pull request.

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.Stress --collect "Code Coverage;Format=cobertura" --settings CodeCoverage.runsettings --results-directory TestResults
```

Expected: all pass, unchanged (SC-002).

## Q4: Coverage holds

Compute the union of the five reports line by line. A line is covered if any tier hit it, and its
branches are the most any tier covered. Compare its line and branch rates for
`DnDGen.CharacterGen.dll` with the previous row of the coverage log in tasks.md. Neither may drop
(SC-004).

`dotnet-coverage merge`, which CI uses, isn't used for the log. Its cobertura branch total depends
on which lines the random tiers hit, so it isn't comparable from run to run (see the coverage log's
note). Every row is measured the same way, with the short stress run.

## Q5: Nothing hand-rolled remains (after the last commit)

```powershell
git grep -n -e "IAdjustmentsSelector" -e "ISkillSelector" -e "FeatSelection\b" -- DnDGen.CharacterGen
```

```powershell
git grep -n "DataIndexConstants" -- DnDGen.CharacterGen ":!DnDGen.CharacterGen/Selectors/Selections" ":!DnDGen.CharacterGen/Tables/DataIndexConstants.cs"
```

Expected: no matches (SC-001). Compare the stress tests' iterations per second with `main`'s (T076); it should be higher or the same
(R3).
