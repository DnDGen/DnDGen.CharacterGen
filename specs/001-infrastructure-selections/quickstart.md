# Quickstart: Validating Each Commit

Run from the repository root. The commit list is in [plan.md](plan.md).

## Q1: Build

```powershell
dotnet build DnDGen.CharacterGen.sln -c Release
```

Expected: no warnings (`TreatWarningsAsErrors`).

## Q2: Unit, IoC, and tables tests with coverage

```powershell
dotnet test DnDGen.CharacterGen.Tests.Unit -c Release --settings CodeCoverage.runsettings --collect "Code Coverage;Format=cobertura"
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.IoC -c Release --settings CodeCoverage.runsettings --collect "Code Coverage;Format=cobertura"
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.Tables -c Release --settings CodeCoverage.runsettings --collect "Code Coverage;Format=cobertura"
```

Expected: all pass. The tables tests prove every rewritten table holds the same values (SC-003).

## Q3: Integration and stress tests

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration -c Release --settings CodeCoverage.runsettings --collect "Code Coverage;Format=cobertura"
```

```powershell
dotnet test DnDGen.CharacterGen.Tests.Integration.Stress -c Stress --settings CodeCoverage.runsettings --collect "Code Coverage;Format=cobertura"
```

Expected: all pass, unchanged (SC-002).

## Q4: Coverage holds

Merge the five cobertura reports, as the shared `nuget-build.yml` does, and compare line and
branch rates of `DnDGen.CharacterGen.dll` with the baseline recorded in tasks.md after commit 1
(SC-004). Neither may drop.

## Q5: Nothing hand-rolled remains (after the last commit)

```powershell
git grep -n -e "IAdjustmentsSelector" -e "ISkillSelector" -e "FeatSelection\b" -- DnDGen.CharacterGen
```

```powershell
git grep -n "DataIndexConstants" -- DnDGen.CharacterGen ":!DnDGen.CharacterGen/Selectors/Selections" ":!DnDGen.CharacterGen/Tables/DataIndexConstants.cs"
```

Expected: no matches (SC-001). Record the stress tests' run time against the same run on `main`; it should be faster or the same
(R3).
