# Implementation Plan: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors

**Branch**: `dotnet-10` | **Date**: 2026-11-30 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-infrastructure-selections/spec.md`

## Summary

Replace CharacterGen's hand-rolled row parsing with Infrastructure 8's selectors, as TreasureGen
and CreatureGen did:

- Three feat row shapes and the skill row become internal `XDataSelection`s read through
  `ICollectionDataSelector<T>`.
- Feat requirements fold into those rows as nested selections, as in CreatureGen's
  `FeatDataSelection`. Each selection then parses completely.
- The 507 remaining name-to-number tables become empty-type `@N` rows read through
  `ICollectionTypeAndAmountSelector`, and `IAdjustmentsSelector` is deleted.

Other tables keep their files, names, and rows: only the entry format changes. The requirement
side tables (`RequiredFeats`, 68 per-feat tables, 4 feat groups) are deleted once folded. The work
also adds `CodeCoverage.runsettings` and removes eight dead table constants. It ships as one pull
request of reviewed commits, released in 17.0.0.

## Technical Context

**Language/Version**: C# on `net10.0`

**Primary Dependencies**: DnDGen.Infrastructure 8.0.1 (`DataSelection<T>`, the collection
selectors, `DataHelper`, `BindDataSelection`), DnDGen.RollGen 18.0.3 (rolls the constant amounts),
DnDGen.TreasureGen 13.0.2, Ninject 3.3.6

**Storage**: XML tables embedded in `DnDGen.CharacterGen.dll`. Of the 938, about 650 are
rewritten and 69 deleted.

**Testing**: NUnit, with Moq for test doubles and DnDGen.Stress. Five tiers: unit, IoC, tables,
integration, and stress. Coverage is measured with the new `CodeCoverage.runsettings`.

**Target Platform**: A NuGet library, loaded into the consumer's Ninject kernel

**Project Type**: Library

**Performance Goals**: Faster, or at worst unchanged.
- RollGen converts constant amounts directly and caches them (R3).
- Rows are parsed once, by Infrastructure.
- Feat rows need no follow-up lookups (R8).

The stress tests' iterations per second are compared against `main`'s to record the difference.

**Constraints**: No behaviour change a consumer can see (User Story 1). One commit per model, each
green and reviewed before the next. Coverage never drops.

**Scale/Scope**:
- Tables: 507 adjustment and 142 feat data tables rewritten, plus `AdditionalFeatData` and
  `SkillData`. `RequiredFeats` and 68 requirement tables deleted.
- Code: about 25 source files.
- Tests: the tables-test bases, 69 requirement table fixtures folded into the feat data tests, and
  40 or more unit fixtures.

No NEEDS CLARIFICATION remain. Research is in [research.md](research.md).

## Constitution Check

*Checked before Phase 0, and again after Phase 1 design. The result is the same both times.*

| Label | Check | Result |
|---|---|---|
| I.1 | Each selection, test, binding, and table format copies CreatureGen's (`BonusDataSelection`, `AdjustmentsTests`, `SizeModifiers` `@-8`, `SelectorsModuleTests`), confirmed against TreasureGen (R2). | Pass |
| I.2 | No new pattern. Empty-type adjustments, folded requirements, `#` nested items, and `\|` lists are all CreatureGen's. `RequiredClassDataSelection` has no CreatureGen counterpart, but uses the same nested shape. A readable but ignored type was rejected (R3). | Pass |
| I.2.c | After the last commit there is one way to read a table row of each kind. The adjustments commit swaps every reader at once, so no commit leaves two ways (R6). | Pass |
| I.3 | No comments added. The existing `//INFO:` in `FeatsSelector` goes with the index access it explains. | Pass |
| II (tests first) | Each commit changes the selection tests and tables-test bases first, sees them fail against the old entries, then rewrites tables and code. | Pass |
| II.1.c | Each new selection has its own defaults, section count, and `Map` cases. Moved requirement logic keeps every existing case. | Pass |
| II.3.a | Tables bases compare the whole parsed entry (`DataHelper.Parse`), not single indices. | Pass |
| II.2.c (CharacterGen) | Baseline measured after commit 1. Each commit re-runs all five tiers and compares (quickstart Q4). Dead constants, the 4 unread `Taken Multiple Times` entries, and the unread `Nature SenseSkillRankRequirements` are removed with evidence (spec Clarifications, R8). | Pass |
| III.1.a, III.1.b | A package update's follow-through, and replacing outdated patterns. | Pass |
| III.2 | `CodeCoverage.runsettings` and dead constants each get their own commit. | Pass |
| III.3 | The future CreatureGen consumption is out of scope. Anything found along the way becomes an issue. | Pass |
| Versioning | MAJOR, folded into the unreleased 17.0.0 (Infrastructure 7 → 8 and .NET 10 already make it MAJOR). The public `RequiredSkillSelection` is removed (see [contracts/public-api.md](contracts/public-api.md)). Release notes updated. | Pass |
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
4. **Class feats: `CharacterClassFeatDataSelection` and nested `RequiredFeatDataSelection`.**
   - Tables: every `{CLASS}FeatData` row gets its required feats as a section (18 rows have any),
     and the `CharacterClassFeatDataTests` base is rebased.
   - Code: `FeatsSelector.SelectClass`, `ClassFeatsGenerator`, and the matching unit tests.
5. **Racial feats: `RacialFeatDataSelection`.**
   - Tables: every `{RACE}FeatData` row, with required feats folded in (16 rows have any), and the
     `RacialFeatDataTests` base is rebased.
   - Code: `FeatsSelector.SelectRacial`, `RacialFeatsGenerator`, and the matching unit tests.
6. **Additional feats: `AdditionalFeatDataSelection`, with nested `RequiredSkillDataSelection` and
   `RequiredClassDataSelection`.**
   - Tables: `AdditionalFeatData` gains `Feat`, required feats, skills, the six abilities,
     classes, and taken-multiple-times. Delete `RequiredFeats`, the 68 requirement tables, and the
     4 feat groups with their tests and constants. The `AdditionalFeatDataTests` base absorbs the
     requirement tables' assertions.
   - `AdditionalFeatData` becomes one collection, `All`, in its final shape (R9).
   - Code: `FeatsSelector.SelectAdditional` reads that collection; `FeatsSelector` itself goes in
     6b. `AdditionalFeatsGenerator` and its unit tests (including the stale `Taken Multiple Times`
     mocks) are updated, and the public `RequiredSkillSelection` is removed.
6b. **Consolidate the feat data tables (R9).**
   - Tables: the 46 `{CLASS}FeatData` tables become one `ClassFeatData`, and the 95
     `{RACE}FeatData` tables one `RacialFeatData`, keyed by class or race. The tables-test
     fixtures assert each collection's entry count and each entry once.
   - Code: the three feat generators read through `ICollectionDataSelector<T>.SelectFrom`;
     `IFeatsSelector`, `FeatsSelector`, `FeatSelectorTests`, and the formatted table names are
     deleted.
7. **Adjustments, the 16 single tables: `ICollectionTypeAndAmountSelector` (R10).**
   - Tables: the 16 `Set.Adjustments` tables (all but `CohortLevels`) become `@N` by script; the
     `AdjustmentsTests` base asserts `TypeAndAmountDataSelection` for them, as CreatureGen's does.
   - Code: their readers (12 source files) and unit fixtures move over.
7b. **Consolidate the adjustment families into typed tables (R10).**
   - Tables: the 490 formattable tables become one table per family, keyed by the formattable
     part, with the old collection name as each entry's `Type`. `CohortLevels` becomes `@N`.
   - Code: `AbilityAdjustmentsSelector`, `SpellsGenerator`, `LeadershipSelector`, and
     `RaceGenerator`'s family reads move over; `IAdjustmentsSelector`, `AdjustmentsSelector`, and
     their tests are deleted.
8. **17.0.0 release notes.** `<PackageReleaseNotes>` adds the Infrastructure selectors and the
   removed `RequiredSkillSelection`.

Table rewrites are done by a throwaway script in the scratchpad, not committed. It joins each
collection's entries with `@` in their existing order, appends the folded requirement sections,
or prefixes `@` for adjustments. The tables tests are what prove each rewrite.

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
├── Selectors/Selections/                                  # new: *DataSelection and nested Required*DataSelection
├── Selectors/AdjustmentsSelector.cs, IAdjustmentsSelector.cs   # removed (commit 7)
├── Skills/Selectors/                                      # SkillSelector, ISkillSelector, *Selection removed
├── Feats/Selectors/                                       # *Selection removed; FeatsSelector kept only if it still composes
├── Tables/DataIndexConstants.cs, TableNameConstants.cs    # new and nested indices; dead and folded constants out
├── IoC/Modules/SelectorsModule.cs                         # BindDataSelection per selection
├── **/Tables/*.xml                                        # about 650 rewritten (entry format), 69 deleted (folded)
└── DnDGen.CharacterGen.csproj                             # release notes
DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/       # one XDataSelectionTests per selection
DnDGen.CharacterGen.Tests.Integration.Tables/              # AdjustmentsTests, DataTests, feat bases; requirement tests folded
DnDGen.CharacterGen.Tests.Integration.IoC/                 # data selector bindings
```

**Structure Decision**: Keep the existing single library with its five test tiers. New selections
go where CreatureGen and TreasureGen put theirs.

## Complexity Tracking

No violations.
