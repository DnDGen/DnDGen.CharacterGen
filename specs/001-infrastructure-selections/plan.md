# Implementation Plan: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors

**Branch**: `dotnet-10` | **Date**: 2026-11-30 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-infrastructure-selections/spec.md`

## Summary

Replace CharacterGen's hand-rolled row parsing with Infrastructure 8's selectors, as TreasureGen
and CreatureGen did:

- Four feat row shapes and the skill row become internal `XDataSelection`s read through
  `ICollectionDataSelector<T>`.
- The 575 name-to-number tables become empty-type `@N` rows read through
  `ICollectionTypeAndAmountSelector`, and `IAdjustmentsSelector` is deleted.

Tables keep their files, names, and rows: only the entry format changes. The work also adds
`CodeCoverage.runsettings` and removes eight dead table constants. It ships as one pull request
of reviewed commits, released in 17.0.0.

## Technical Context

**Language/Version**: C# on `net10.0`

**Primary Dependencies**: DnDGen.Infrastructure 8.0.1 (`DataSelection<T>`, the collection
selectors, `DataHelper`, `BindDataSelection`), DnDGen.RollGen 18.0.3 (rolls the constant amounts),
DnDGen.TreasureGen 13.0.2, Ninject 3.3.6

**Storage**: XML tables embedded in `DnDGen.CharacterGen.dll`: 938 tables, about 720 of them
rewritten

**Testing**: NUnit, with Moq for test doubles and DnDGen.Stress. Five tiers: unit, IoC, tables,
integration, and stress. Coverage is measured with the new `CodeCoverage.runsettings`.

**Target Platform**: A NuGet library, loaded into the consumer's Ninject kernel

**Project Type**: Library

**Performance Goals**: No visible change. Constant rolls replace `Convert.ToInt32` (R3), and the
stress tests' run time is compared against `main`.

**Constraints**: No behaviour change a consumer can see (User Story 1). One commit per model, each
green and reviewed before the next. Coverage never drops.

**Scale/Scope**: About 720 tables (575 adjustment, 142 feat data, plus `AdditionalFeatData`,
`SkillData`, and `RequiredFeats`), about 25 source files, the tables-test bases, and 40 or more
unit fixtures

No NEEDS CLARIFICATION remain. Research is in [research.md](research.md).

## Constitution Check

*Checked before Phase 0, and again after Phase 1 design. The result is the same both times.*

| Label | Check | Result |
|---|---|---|
| I.1 | Each selection, test, binding, and table format copies CreatureGen's (`BonusDataSelection`, `AdjustmentsTests`, `SizeModifiers` `@-8`, `SelectorsModuleTests`), confirmed against TreasureGen (R2). | Pass |
| I.2 | No new pattern. Empty-type adjustments are CreatureGen's. A readable but ignored type was rejected (R3). | Pass |
| I.2.c | After the last commit there is one way to read a table row of each kind. The adjustments commit swaps every reader at once, so no commit leaves two ways (R6). | Pass |
| I.3 | No comments added. The existing `//INFO:` in `FeatsSelector` goes with the index access it explains. | Pass |
| II (tests first) | Each commit changes the selection tests and tables-test bases first, sees them fail against the old entries, then rewrites tables and code. | Pass |
| II.1.c | Each new selection has its own defaults, section count, and `Map` cases. Moved requirement logic keeps every existing case. | Pass |
| II.3.a | Tables bases compare the whole parsed entry (`DataHelper.Parse`), not single indices. | Pass |
| II.2.c (CharacterGen) | Baseline measured after commit 1. Each commit re-runs all five tiers and compares (quickstart Q4). Dead constants are removed with evidence (spec Clarifications). | Pass |
| III.1.a, III.1.b | A package update's follow-through, and replacing outdated patterns. | Pass |
| III.2 | `CodeCoverage.runsettings` and dead constants each get their own commit. | Pass |
| III.3 | The future CreatureGen consumption is out of scope. Anything found along the way becomes an issue. | Pass |
| Versioning | MAJOR, folded into the unreleased 17.0.0 (Infrastructure 7 → 8 and .NET 10 already make it MAJOR). `RequiredSkillSelection` becomes internal (see [contracts/public-api.md](contracts/public-api.md)). Release notes updated. | Pass |
| README as contract | No public member documented in the README changes. `RequiredSkillSelection` isn't in the README. | Pass |

## Commits

Each commit is reviewed by the maintainer before the next one starts (Clarifications Q2). Each one
passes quickstart Q1–Q4.

1. **Add CodeCoverage.runsettings.** It is CreatureGen's file with the DLL name changed. Measure
   and record the coverage baseline.
2. **Remove dead table constants.** Removes the 8 constants and their `TableNameConstantsTests`
   cases.
3. **Skills: `SkillDataSelection`.**
   - Code: create `Selectors/Selections`; call `BindDataSelection` in `SelectorsModule` and add
     an IoC test; switch `SkillsGenerator` to `ICollectionDataSelector<SkillDataSelection>`;
     delete `ISkillSelector`, `SkillSelector`, and `SkillSelectorTests`.
   - Tables: rewrite `SkillData` to `@` rows, and rebase `SkillDataTests` on `DataHelper.Parse`.
4. **Required feats: `RequiredFeatDataSelection`.**
   - Tables: `RequiredFeats` becomes `Feat@Focus` rows, and `RequiredFeatsTests` is rebased.
   - Code: `FeatsSelector.GetRequiredFeats` reads through the data selector.
5. **Class feats: `CharacterClassFeatDataSelection`.**
   - Tables: every `{CLASS}FeatData` table, with the `CharacterClassFeatDataTests` base rebased.
   - Code: `FeatsSelector.SelectClass`, `ClassFeatsGenerator`, and the matching unit tests.
6. **Racial feats: `RacialFeatDataSelection`.**
   - Tables: every `{RACE}FeatData` table, with the `RacialFeatDataTests` base rebased.
   - Code: `FeatsSelector.SelectRacial`, `RacialFeatsGenerator`, and the matching unit tests.
7. **Additional feats: `AdditionalFeatDataSelection` and an internal `RequiredSkillSelection`.**
   - Tables: `AdditionalFeatData`, with the `AdditionalFeatDataTests` base rebased.
   - Code: `FeatsSelector.SelectAdditional`, `AdditionalFeatsGenerator`; `RequiredSkillSelection`
     moves to `Selectors/Selections` and becomes internal.
   - Requirement tables are still read through `IAdjustmentsSelector` until commit 8.
8. **Adjustments: `ICollectionTypeAndAmountSelector`.**
   - Tables: the 575 tables become `@N` by script; the `AdjustmentsTests` base asserts
     `TypeAndAmountDataSelection` as CreatureGen's does.
   - Code: every reader moves over (19 source files, including `AbilityAdjustmentsSelector`,
     `LeadershipSelector`, `FeatsSelector`, and `RandomizerVerifier`); the 32
     `Mock<IAdjustmentsSelector>` fixtures move to `Mock<ICollectionTypeAndAmountSelector>`;
     `IAdjustmentsSelector`, `AdjustmentsSelector`, and their tests are deleted.
9. **17.0.0 release notes.** `<PackageReleaseNotes>` adds the Infrastructure selectors and the
   now-internal `RequiredSkillSelection`.

Table rewrites are done by a throwaway script in the scratchpad, not committed. It joins each
collection's entries with `@` in their existing order, or prefixes `@` for adjustments. The tables
tests are what prove each rewrite.

## Project Structure

### Documentation (this feature)

```text
specs/001-infrastructure-selections/
├── spec.md
├── plan.md               # this file
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/public-api.md
├── checklists/requirements.md
└── tasks.md              # /speckit-tasks
```

### Source Code (repository root)

```text
CodeCoverage.runsettings                                   # new (commit 1)
DnDGen.CharacterGen/
├── Selectors/Selections/                                  # new: *DataSelection, RequiredSkillSelection
├── Selectors/AdjustmentsSelector.cs, IAdjustmentsSelector.cs   # removed (commit 8)
├── Skills/Selectors/                                      # SkillSelector, ISkillSelector, *Selection removed
├── Feats/Selectors/                                       # *Selection removed; FeatsSelector stays
├── Tables/DataIndexConstants.cs, TableNameConstants.cs    # RequiredFeatData indices; dead constants out
├── IoC/Modules/SelectorsModule.cs                         # BindDataSelection per selection
├── **/Tables/*.xml                                        # about 720 tables, entry format only
└── DnDGen.CharacterGen.csproj                             # release notes
DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/       # one XDataSelectionTests per selection
DnDGen.CharacterGen.Tests.Integration.Tables/              # AdjustmentsTests, DataTests and feat bases
DnDGen.CharacterGen.Tests.Integration.IoC/                 # data selector bindings
```

**Structure Decision**: Keep the existing single library with its five test tiers. New selections
go where CreatureGen and TreasureGen put theirs.

## Complexity Tracking

No violations.
