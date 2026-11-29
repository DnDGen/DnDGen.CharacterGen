# Feature Specification: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors

**Feature Branch**: `dotnet-10` (released with the .NET 10 work as 17.0.0)

**Created**: 2026-11-30

**Status**: Draft

**Input**: User description: "Update Infrastructure: use the new TypeAndAmount selectors and Data
selectors" ([DnDGen/DnDGen.CharacterGen#161](https://github.com/DnDGen/DnDGen.CharacterGen/issues/161))

DnDGen.Infrastructure 8 reads structured table rows for its consumers. A `DataSelection<T>`
subclass maps one `@`-separated entry to a typed object, and `ICollectionDataSelector<T>` returns
those objects. `TypeAndAmountDataSelection` (`Type@Roll`, with the amount rolled into
`Amount`/`AmountAsDouble`) is returned by `ICollectionTypeAndAmountSelector` and
`IPercentileTypeAndAmountSelector`. TreasureGen (`67eb7296`, "Feat/infra update (#137)") and
CreatureGen (`db4585a`, "1.0.2") both moved to them and deleted their hand-rolled selectors,
helpers, and `*Selection` classes. CharacterGen already references Infrastructure 8.0.1 on
`dotnet-10`, but it still parses rows by hand: by index into multi-`<entry>` collections, with
`/`-split strings, and with an `IAdjustmentsSelector` that converts the first entry to an `int`.
Doing the same as TreasureGen and CreatureGen is I.1 (emulate what exists across DnDGen) and
III.1.b (replace outdated patterns with the agreed ones).

## Clarifications

### Session 2026-11-30

- Q: Table layout? → A: Keep it. CharacterGen will later consume CreatureGen, and many of its race
  and feat tables will go away, so they aren't restructured now. Each table keeps its file, name,
  and rows. Only the format of each entry changes, to the `@`-joined form the Infrastructure
  selectors parse. A row with one value per `<entry>` becomes one `<entry>` per row.
- Q: Delivery? → A: One pull request, with one commit per model. Work pauses after each commit for
  the maintainer's review.
- Q: Release? → A: Folded into 17.0.0 with the `dotnet-10` work. 17.0.0 is already MAJOR, so
  removing the public `RequiredSkillSelection` costs nothing more. The 17.0.0 release notes gain
  this change.
- Q: Coverage settings? → A: Add `CodeCoverage.runsettings` at the repository root, as in
  TreasureGen, CreatureGen, RollGen, Infrastructure, and Stress. Include only
  `DnDGen.CharacterGen.dll` and exclude `*.g.cs`. It is its own commit (III.2).
- Q: Unused tables? → A: All 938 embedded tables are reached through a `TableNameConstants` value.
  `AbilityAdjustments` and `FeatData` with no prefix are the no-metarace tables
  (`RaceConstants.Metaraces.None` is `""`). Eight constants have no table and no reader:
  `FeatArmorAdjustments`, `FeatInitiativeBonuses`, `FighterFeatLevelRequirements`,
  `EquivalentFeats`, `Names`, `RacialFeatHitDieRequirements`, `CLASSFeatLevelRequirements`, and
  `LevelXAnimalTricks`. Their last readers went in 2015, except `Names`, whose last reader went
  in 16.0.0. Each is referenced only by its own case in `TableNameConstantsTests`, and the class
  is internal, so removing them changes nothing a consumer can see (II.2.c). They're removed, with
  those cases, in their own commit.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consumers generate the same characters (Priority: P1)

As a consumer, I expect characters, leadership, cohorts, and followers to be generated exactly as
before: the same races, classes, feats, skills, spells, ability adjustments, and quantities from
the same randomizers.

**Why this priority**: The change is internal. Any difference a consumer can see is a defect.

**Independent Test**: The existing integration and stress tests pass unchanged, and every tables
test asserts the same values it did before, only read through the new selection types.

**Acceptance Scenarios**:

1. **Given** any set of randomizers, **When** a character is generated, **Then** it satisfies
   every assertion the integration and stress tests make today.
2. **Given** any table this change rewrites, **When** its tables test runs, **Then** every name
   still maps to the same values (feat requirements, frequencies, adjustments, skill data).

---

### User Story 2 - A maintainer reads every structured row one way (Priority: P1)

As the maintainer, I expect CharacterGen to read structured rows the way TreasureGen and
CreatureGen do. Each row shape is an internal `XDataSelection` in `Selectors/Selections`, read
through `ICollectionDataSelector<T>`. A name-to-number row is a `TypeAndAmountDataSelection`, read
through `ICollectionTypeAndAmountSelector`.

**Why this priority**: This is what issue #161 asks for. It is also what lets a change to one of
the three libraries be repeated in the others.

**Independent Test**: No hand-rolled selection, `DataIndexConstants` lookup into raw entries, or
`IAdjustmentsSelector` remains. Each new selection type has unit tests for its defaults, section
count, and `Map` in both directions.

**Acceptance Scenarios**:

1. **Given** the source, **When** it is searched, **Then** `IAdjustmentsSelector`,
   `AdjustmentsSelector`, `ISkillSelector`, `SkillSelector`, the `*FeatSelection` classes, and
   `RequiredSkillSelection` are gone. `IFeatsSelector` and `IAbilityAdjustmentsSelector` either are
   gone or compose the Infrastructure selectors, as CreatureGen's `FeatsSelector` does.
2. **Given** a new `XDataSelection`, **When** the kernel is loaded, **Then**
   `ICollectionDataSelector<XDataSelection>` resolves, bound with `Kernel.BindDataSelection<X>()`.

---

### User Story 3 - Each step lands green (Priority: P2)

As the maintainer, I expect the work to be split by model, so that each part (feats, skills,
adjustments) can be reviewed and reverted on its own. Coverage must not drop at any step (II.2.c
(CharacterGen)).

**Independent Test**: After each model's commits, the full test suite passes and merged coverage is
at least the baseline.

---

### Edge Cases

- **Empty sections**: Many feat rows have empty fields (`FocusType`, `SizeRequirement`). In an `@`
  row these become empty sections. A row must still have exactly `SectionCount` sections, or
  `DataHelper` throws `ArgumentException`.
- **Feat and focus pairs**: A required feat is `Feat` or `Feat/Focus` in `RequiredFeats`. Because
  the tables keep their layout, these stay rows of their own table rather than folding into a
  parent row as in CreatureGen. Each becomes a two-section entry (`Feat@Focus`, or `Feat@` with
  no focus), because a one-section `Feat` fails `SectionCount`. `{FEAT}SkillRankRequirements` keys
  are `Skill/Focus` names with ranks as the amount. They keep that shape, and the key is split
  where the requirement is built.
- **Amounts that aren't rolled**: Adjustments are fixed integers. As a `Roll` they are constant
  expressions (`2`, `-1`), which RollGen evaluates to themselves. Negative and zero values must
  keep working (`@-8`, `@0`). The type is empty (`@2`), as in CreatureGen's `SizeModifiers`
  (`@-8`), because the row's name already says what the amount is for.
- **Numeric names**: Leadership scores and spell levels are table *names* that the code converts
  with `Convert.ToInt32`. As types they stay strings, and the same conversion applies.
- **A missing name**: `IAdjustmentsSelector.SelectFrom` throws on a missing name (`First()`).
  `SelectOneFrom` throws too (`Single()`), so this behaviour holds.
- **Unused table names**: Eight constants have no table and no reader (see Clarifications). They
  are removed in their own commit.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Each multi-field row MUST be read through an internal `DataSelection<T>` subclass in
  `DnDGen.CharacterGen/Selectors/Selections`. Each subclass has a defaulting constructor, static
  `Map` overloads, and section positions in `DataIndexConstants`, as in TreasureGen and CreatureGen.
- **FR-002**: Each name-to-number table MUST be read through `ICollectionTypeAndAmountSelector`,
  and `IAdjustmentsSelector`/`AdjustmentsSelector` MUST be removed.
- **FR-003**: Every rewritten table MUST hold the same values as before, as its tables test asserts.
  The tables tests MUST build expected entries with `DataHelper.Parse(new XDataSelection{...})`,
  as CreatureGen's and TreasureGen's do.
- **FR-004**: Each new selection type MUST be bound in `SelectorsModule` with `BindDataSelection`,
  and the IoC tests MUST assert that it resolves.
- **FR-005**: Requirement logic now on the selections (`RequirementsMet`, `ImmutableRequirementsMet`,
  `MutableRequirementsMet`, `RequirementMet`, `IsEqualTo`) MUST keep its behaviour and unit tests,
  moved onto the new selection types.
- **FR-006**: Every table MUST keep its file, name, and rows. Only the format of each entry may
  change, to the `@` form.
- **FR-007**: The change MUST be one pull request with one commit per model, plus a commit for
  `CodeCoverage.runsettings` and one for the dead table constants. Work MUST pause after each
  commit for the maintainer's review.
- **FR-008**: The change MUST be released in 17.0.0, and `<PackageReleaseNotes>` MUST cover it.
- **FR-009**: `CodeCoverage.runsettings` MUST include only `DnDGen.CharacterGen.dll` and exclude
  `*.g.cs`, matching the other DnDGen libraries.
- **FR-010**: The eight table constants with no table and no reader MUST be removed, along with
  their `TableNameConstantsTests` cases.

### Key Entities: the hand-rolled models and their blast radius

Counts are from `DnDGen.CharacterGen.csproj` and the test projects on `dotnet-10`.

| # | Model today | Replacement | Tables | Source touched | Tests touched |
|---|---|---|---|---|---|
| 1 | `IAdjustmentsSelector` (name → `int`): 20 set tables (speeds, hit dice, CRs, level adjustments, size modifiers, skill points, cohort levels, …) and the formattable families `{RACE}AbilityAdjustments` (89 incl. ages), `{RACE}Ages` (71), `Level{X}{CLASS}SpellsPerDay`/`KnownSpells` (160 + 160), `{FEAT}ClassRequirements` (27), `{FEAT}AbilityRequirements` (20), `{FEAT}SkillRankRequirements` (21), `Level{X}FollowerQuantities` (6), `{GENDER}Heights`/`Weights` (2 + 2) | `TypeAndAmountDataSelection` via `ICollectionTypeAndAmountSelector` | ~580 XML | 19 files: all generators that inject it, plus `AbilityAdjustmentsSelector`, `LeadershipSelector`, `FeatsSelector`, `RandomizerVerifier`, `SelectorsModule` | 575 `AdjustmentsTests` fixtures; `AdjustmentsTests` base; 32 `Mock<IAdjustmentsSelector>` unit fixtures; `AdjustmentsSelectorTests` (deleted); `LeadershipSelectorTests` |
| 2 | `RacialFeatSelection` (11 indexed `<entry>`s) + required feats + comma-split stats | `RacialFeatDataSelection` | `{RACE}FeatData` (part of 142 `FeatData`) | `FeatsSelector`, `RacialFeatsGenerator` | `RacialFeatDataTests` (all races), `FeatSelectorTests`, `RacialFeatSelectionTests`, `RacialFeatsGeneratorTests` |
| 3 | `CharacterClassFeatSelection` (10 indexed entries) | `CharacterClassFeatDataSelection` | `{CLASS}FeatData` (rest of the 142) | `FeatsSelector`, `ClassFeatsGenerator` | `CharacterClassFeatDataTests`, `CharacterClassFeatSelectionTests`, generator tests |
| 4 | `AdditionalFeatSelection` (5 entries + 4 group lookups + 3 adjustment families) | `AdditionalFeatDataSelection`, with requirements still composed from their own tables | `AdditionalFeatData`, `FeatGroups`, and the 68 `{FEAT}*Requirements` tables in row 1 | `FeatsSelector`, `AdditionalFeatsGenerator` | `AdditionalFeatDataTests`, `AdditionalFeatSelectionTests`, requirement table tests, generator tests |
| 5 | `RequiredFeatSelection` (`Feat/Focus` strings in `RequiredFeats`) | `RequiredFeatDataSelection` (`Feat@Focus`) | `RequiredFeats` | `FeatsSelector` | `RequiredFeatsTests`, `RequiredFeatSelectionTests` |
| 6 | `RequiredSkillSelection`, **public** (`Skill/Focus` keys + ranks) | made internal, built from the type-and-amount rows of its table | the 21 `{FEAT}SkillRankRequirements` | `FeatsSelector` | selection and requirement tests. Making a public type internal is MAJOR, which 17.0.0 already is. |
| 7 | `SkillSelection` / `ISkillSelector` (4 indexed entries) | `SkillDataSelection` via `ICollectionDataSelector<T>` | `SkillData` | `SkillsGenerator`, `SelectorsModule` | `SkillDataTests`, `SkillSelectorTests` (deleted), `SkillsGeneratorTests` |

Not in scope: plain collections (groups, languages, names, `*Rolls` collections), percentile and
true-or-false tables, `TreasureLevelSelector` and `LanguageCollectionsSelector` (these already use
Infrastructure directly), and `ILeadershipSelector`'s score-banding logic, which keeps its
behaviour and only changes the selector it reads through.

## Success Criteria *(mandatory)*

- **SC-001**: No hand-rolled row parsing remains. A search for `DataIndexConstants` outside
  `Selectors/Selections`, and for `IAdjustmentsSelector`, finds nothing.
- **SC-002**: Every existing integration and stress test passes unchanged (User Story 1).
- **SC-003**: Every tables test asserts the same name-to-value pairs it asserted before the change.
- **SC-004**: Merged line and branch coverage of `DnDGen.CharacterGen.dll` is at least its value
  before the change (II.2.c (CharacterGen)).

## Assumptions

- Infrastructure 8.0.1 (on `dotnet-10`) is the target, and it has everything this change needs.
  This change builds on the `dotnet-10` work (net10.0, GitHub Actions, icon), committed as
  `44253e96`.
- The SC-004 coverage baseline is measured with the new `CodeCoverage.runsettings`, before the
  first model's commit.
- Constant rolls cost little: RollGen evaluates constant expressions cheaply. CreatureGen already
  reads its adjustments this way, so no performance change past I.2.b's ±10% is expected. The
  stress tests confirm it.
