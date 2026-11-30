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

Merge the five reports exactly as CI does:

```powershell
dotnet-coverage merge (Get-ChildItem TestResults -Recurse -Filter *.cobertura.xml).FullName --output coverage.cobertura.xml --output-format cobertura
```

Compare its line and branch rates for `DnDGen.CharacterGen.dll` with the previous row of the
coverage log in tasks.md. Neither may drop (SC-004). If one drops, compare the per-tier reports. A
line or branch reached only by the Integration or Stress tiers, which are random, is a missing
deterministic case, so add one. A line the Unit, IoC, or Tables tiers do cover, but the merge
reports as 0/0, is a merge artefact, so note it in the row.

## Q5: Nothing hand-rolled remains (after the last commit)

```powershell
git grep -n -e "IAdjustmentsSelector" -e "ISkillSelector" -e "FeatSelection\b" -- DnDGen.CharacterGen
```

```powershell
git grep -n "DataIndexConstants" -- DnDGen.CharacterGen ":!DnDGen.CharacterGen/Selectors/Selections" ":!DnDGen.CharacterGen/Tables/DataIndexConstants.cs"
```

Expected: no matches (SC-001). Compare the stress tests' iterations per second with `main`'s (T076); it should be higher or the same
(R3).
