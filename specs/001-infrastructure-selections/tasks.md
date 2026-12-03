---

description: "Task list for moving CharacterGen to Infrastructure's data and type-and-amount selectors"
---

# Tasks: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors

**Input**: [plan.md](plan.md), [spec.md](spec.md), [data-model.md](data-model.md),
[research.md](research.md), [quickstart.md](quickstart.md),
[contracts/public-api.md](contracts/public-api.md)

**Tests**: Required. The DnDGen constitution's II makes tests the spec: in each phase, change the
tests first, see them fail for the expected reason, then change tables and code.

**Organisation**: One phase per commit (Clarifications Q2). Each phase ends with a **Commit and
stop** task: the maintainer reviews the commit before the next phase starts.
- **US2**: the conversion work (every row read one way).
- **US1**: proving consumers see no change.
- **US3**: per-commit green and coverage checks.

**Conventions for every phase**:
- Selections follow `BonusDataSelection` in DnDGen.CreatureGen: an internal class, a constructor
  defaulting strings to `""` and lists to `[]`, two `public static Map` overloads, and indices
  from `DnDGen.CharacterGen/Tables/DataIndexConstants.cs`.
- Selection tests follow `BonusDataSelectionTests`: initialized defaults, `SectionCountIsN`, and
  `Map` both ways (including empty and null optional sections).
- Table rewrites are done by a throwaway script in the scratchpad, never committed. Indentation is
  preserved, and the tables tests are the proof.
- "Verify" means quickstart Q1–Q4: build, all five test tiers, and merged coverage. Record each
  commit's line and branch rates in **Coverage log** at the bottom of this file. Neither rate may
  fall below the previous row's (II.2.c (CharacterGen)):
  - **At 100%**: any drop means a case is missing. Find the uncovered lines and add the cases.
  - **Below 100%**: a drop below the previous row means a gap. Deleting well-covered code can
    cause it even when no case is missing. Find the uncovered lines and add cases until the rate is
    back at or above the previous row, before committing.
  - Never commit below the previous row.

## Phase 1: Setup: coverage settings (commit 1)

- [X] T001 Add `CodeCoverage.runsettings` at the repository root: CreatureGen's file with
  `DnDGen\.CharacterGen\.dll` (already in the working tree)
- [X] T002 Run all five tiers with `--settings CodeCoverage.runsettings` (quickstart Q2–Q3) and
  confirm each report covers only `DnDGen.CharacterGen.dll`
- [X] T003 Merge the five cobertura reports and record the baseline line and branch rates as the first
  row of **Coverage log** at the bottom of this file
- [X] T004 Commit and stop. `CodeCoverage.runsettings` was already committed in `f13c2665`, so this
  commit records the baseline and the local short-stress run. Wait for the maintainer's review.

## Phase 2: Foundational: dead table constants (commit 2)

- [X] T005 Remove the cases for `FeatArmorAdjustments`, `FeatInitiativeBonuses`,
  `FighterFeatLevelRequirements`, `EquivalentFeats`, `Names`, `RacialFeatHitDieRequirements`,
  `CLASSFeatLevelRequirements`, and `LevelXAnimalTricks` from
  `DnDGen.CharacterGen.Tests.Unit/Tables/TableNameConstantsTests.cs`
- [X] T006 Remove those eight constants from `DnDGen.CharacterGen/Tables/TableNameConstants.cs`
- [X] T007 [US3] Verify. Coverage must be unchanged: constants are inlined.
- [X] T008 Commit and stop: "Remove table name constants with no table or reader". Wait for the
  maintainer's review.

## Phase 2b: Deterministic coverage for lines only the random tiers reach (commits 2b-1, 2b-2)

**Why**: Phase 2's merged branch coverage fell from 99.73% to 99.71%. The unit, IoC, and tables
tiers are deterministic. Integration and stress aren't. Across the Phase 1 and 2 runs, 97 lines
and 14 branches were reached only by the random tiers, so whether they count as covered depends on
the run. Each is a missing unit case (II.2.c, III), fixed here even though it's outside the
selector work. The list comes from comparing per-tier reports (scratchpad `gaps.py`). Line numbers
are as of `e53d4298`.

- **Independent test**: The per-tier comparison finds no line or branch that only Integration or
  Stress reaches.
- **Second wobble source**: `dotnet-coverage merge` itself can drop a line's branch data that the
  per-tier reports have. For example, `SetClassNameRandomizer.cs:25` is 2/2 in the unit report in
  both runs, but 0/0 in Phase 2's merged report. That isn't a missing case. It is recorded in the
  coverage log when it moves the total.

### Commit 2b-1: prototypes and verifier

- [X] T080 [P] [US3] `DnDGen.CharacterGen.Tests.Unit/Alignments/AlignmentGeneratorTests.cs`:
  `GeneratePrototypes` returns the randomizer's `GetAllPossibleResults`
  (`Alignments/AlignmentGenerator.cs:13-16`), with 0, 1, and many results.
- [X] T081 [P] [US3] `DnDGen.CharacterGen.Tests.Unit/CharacterClasses/CharacterClassGeneratorTests.cs`:
  `GeneratePrototypes` crosses every class name with every level, and sets `IsNPC` from the
  `NPCs` class name group (`CharacterClasses/CharacterClassGenerator.cs:119-145`). Cover 0, 1, and
  many names and levels, and both NPC and non-NPC names.
- [X] T082 [P] [US3] `DnDGen.CharacterGen.Tests.Unit/Races/RaceGeneratorTests.cs`:
  `GeneratePrototypes` crosses every base race with every metarace for the given alignment and
  class prototype (`Races/RaceGenerator.cs:358-377`). Cover 0, 1, and many.
- [X] T083 [US3] `DnDGen.CharacterGen.Tests.Unit/Verifiers/RandomizerVerifierTests.cs`: one case
  per uncovered outcome in `Verifiers/RandomizerVerifier.cs`, from lines 46–78 (set base race and
  set metarace that do or don't verify; all-NPC classes with a forced metarace, or with a monster
  base race randomizer) through the branches at 109, 136, 147, 176–229. Read each branch before
  writing its case. Each case is named for the outcome a consumer sees.
- [X] T084 [US3] Verify (as the convention above). Then rerun the per-tier comparison and confirm
  none of these four files appears.
- [X] T085 Commit and stop: "Cover prototypes and verifier branches deterministically". Wait for
  the maintainer's review.

### Commit 2b-2: single branches

- [X] T086 [P] [US3] `FeatFocusGeneratorTests.cs`: both `GenerateAllowingFocusOfAllFrom` overloads
  return `All` when the focus type is `All`, and otherwise defer to `GenerateFrom`
  (`Feats/FeatFocusGenerator.cs:167-179`).
- [X] T087 [P] [US3] `FeatCollectionsTests.cs`: a feat with fewer than two combinable entries is
  left as is (`Feats/FeatCollections.cs:43-44`).
- [X] T088 [P] [US3] `ArmorGeneratorTests.cs`: `GenerateShieldFrom` returns null with no shield
  proficiency (`Items/ArmorGenerator.cs:46-47`).
- [X] T089 [P] [US3] `WeaponGeneratorTests.cs`: Martial Weapon Proficiency adds the foci of
  Weapon Familiarity feats to the possible weapons (`Items/WeaponGenerator.cs:99-103`).
- [X] T090 [P] [US3] `MagicGeneratorTests.cs`: spells in both lists merge their sources, and are
  deduplicated only when asked (`Magics/MagicGenerator.cs:106-118`).
- [X] T091 [P] [US3] `SpellsGeneratorTests.cs`: a spell quantity without a domain spell adds none
  (`Magics/SpellsGenerator.cs:245-246`).
- [X] T092 [P] [US3] `SkillsGeneratorTests.cs`: a base race with 0 monster hit dice gets no
  monster skill points (`Skills/SkillsGenerator.cs:106-107`); and a skill-bonus feat for a skill the
  character doesn't have changes no skills (`Skills/SkillsGenerator.cs:323-324`, found by the 2b-1
  coverage run).
- [X] T093 [US3] Verify. Then rerun the per-tier comparison and confirm no line or branch remains
  that only the random tiers reach.
- [X] T094 Commit and stop: "Cover single branches deterministically". Wait for the maintainer's
  review.

## Phase 3: Skills: `SkillDataSelection` (commit 3) 🎯 sets the patterns

**Goal**: `SkillData` is read as `SkillDataSelection` through `ICollectionDataSelector<T>`, and
`ISkillSelector` is gone.

**Independent test**: `SkillDataTests` passes against the rewritten table. `SkillsGeneratorTests`
passes with `Mock<ICollectionDataSelector<SkillDataSelection>>`.

### Tests first

- [X] T009 [P] [US2] Create `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/SkillDataSelectionTests.cs`.
  - Defaults: `BaseStatName`, `SkillName`, `Focus` `""`; `RandomFociQuantity` 0.
  - `SectionCountIs4`, and `Map` both ways at indices 0–3 (data-model.md).
  - Move the `IsEqualTo` cases from `DnDGen.CharacterGen.Tests.Unit/Skills/Selectors/SkillSelectionTests.cs`,
    including "throws while `RandomFociQuantity` is positive".
- [X] T010 [P] [US2] Rebase `DnDGen.CharacterGen.Tests.Integration.Tables/Skills/SkillDataTests.cs`
  to assert each skill as the one entry `DataHelper.Parse(new SkillDataSelection { ... })`.
  Fixtures keep their values.
- [X] T011 [P] [US2] In `DnDGen.CharacterGen.Tests.Integration.IoC/Modules/SelectorsModuleTests.cs`,
  replace `AssertNotSingleton<ISkillSelector>()` with
  `AssertNotSingleton<ICollectionDataSelector<SkillDataSelection>>()`
- [X] T012 [US2] In `DnDGen.CharacterGen.Tests.Unit/Skills/SkillsGeneratorTests.cs`, replace
  `Mock<ISkillSelector>` with `Mock<ICollectionDataSelector<SkillDataSelection>>`, set up with
  `SelectOneFrom(Config.Name, TableNameConstants.Set.Collection.SkillData, skill)`
- [X] T013 [US2] Run T009–T012 and confirm they fail for the expected reason: the type is missing,
  or the entries are unjoined.

### Implementation

- [X] T014 [US2] Create `DnDGen.CharacterGen/Selectors/Selections/SkillDataSelection.cs`, moving
  `IsEqualTo` from `Skills/Selectors/SkillSelection.cs`
- [X] T015 [US2] Rewrite `DnDGen.CharacterGen/Skills/Tables/SkillData.xml`: join each collection's
  4 entries with `@`, in order
- [X] T016 [US2] In `DnDGen.CharacterGen/IoC/Modules/SelectorsModule.cs`, call
  `Kernel.BindDataSelection<SkillDataSelection>()` and remove the `ISkillSelector` binding
- [X] T017 [US2] Switch `DnDGen.CharacterGen/Skills/SkillsGenerator.cs` to
  `ICollectionDataSelector<SkillDataSelection>`
- [X] T018 [US2] Confirm `SkillsGenerator`, `SelectorsModule`, and their tests are the only users of
  `SkillSelection`/`ISkillSelector` (`git grep -w`). The plan found no others.
- [X] T019 [US2] Delete these, and the `SkillSelectionData` indices' old consumers:
  - `DnDGen.CharacterGen/Skills/Selectors/ISkillSelector.cs`
  - `DnDGen.CharacterGen/Skills/Selectors/SkillSelector.cs`
  - `DnDGen.CharacterGen/Skills/Selectors/SkillSelection.cs`
  - `DnDGen.CharacterGen.Tests.Unit/Skills/Selectors/SkillSelectorTests.cs`
  - `DnDGen.CharacterGen.Tests.Unit/Skills/Selectors/SkillSelectionTests.cs`

  Keep the indices in `DataIndexConstants`, and their cases in
  `DnDGen.CharacterGen.Tests.Unit/Tables/DataIndexConstantsTests.cs`.
- [X] T020 [US3] Verify
- [X] T021 Commit and stop: "Read skill data through ICollectionDataSelector". Wait for the
  maintainer's review.

## Phase 4: Class feats: `CharacterClassFeatDataSelection` and nested `RequiredFeatDataSelection` (commit 4)

**Goal**: `{CLASS}FeatData` rows parse completely, with required feats in section 10.

**Independent test**: The `CharacterClassFeatDataTests` fixtures (48 files under
`DnDGen.CharacterGen.Tests.Integration.Tables/Feats/Data/CharacterClasses/`) pass unchanged in
their values. The required feats the 18 affected rows had in `RequiredFeats` are now asserted on
those rows.

### Tests first

- [X] T022 [P] [US2] Create `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/RequiredFeatDataSelectionTests.cs`.
  - Defaults `""`, `SectionCountIs2`, `Separator` `'#'`, `Delimiter` `'|'`.
  - `Map` both ways, including `Feat#` with no focus.
  - Move every `RequirementMet` case from `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/RequiredFeatSelectionTests.cs`.
- [X] T023 [P] [US2] Create `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/CharacterClassFeatDataSelectionTests.cs`.
  - Defaults; `SectionCountIs11`.
  - `Map` both ways for indices 0–10 (data-model.md), with `RequiredFeats` as 0, 1, and many
    items (II.2.b.i).
  - Move every `RequirementsMet` case from `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/CharacterClassFeatSelectionTests.cs`.
- [X] T024 [US2] Rebase the `CharacterClassFeatData(...)` base in
  `DnDGen.CharacterGen.Tests.Integration.Tables/Feats/Data/CharacterClasses/CharacterClassFeatDataTests.cs`.
  It builds a `CharacterClassFeatDataSelection`, gains a required-feats parameter (default
  none), and asserts `DataHelper.Parse(selection)`. For each of the 18 class rows with required
  feats, add those feats (from `DnDGen.CharacterGen/Feats/Tables/RequiredFeats.xml`) to its
  fixture case.
- [X] T025 [US2] In `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/FeatSelectorTests.cs`, change
  the `SelectClass` cases to mock `ICollectionDataSelector<CharacterClassFeatDataSelection>`. Drop
  their `RequiredFeats` collection setups.
- [X] T026 [US2] Update `DnDGen.CharacterGen.Tests.Unit/Feats/ClassFeatsGeneratorTests.cs` and
  `DnDGen.CharacterGen.Tests.Unit/Feats/FeatFocusGeneratorTests.cs` to the new types
- [X] T027 [P] [US2] Add `AssertNotSingleton<ICollectionDataSelector<CharacterClassFeatDataSelection>>()`
  to `DnDGen.CharacterGen.Tests.Integration.IoC/Modules/SelectorsModuleTests.cs`
- [X] T028 [US2] Run T022–T027 and confirm they fail for the expected reason

### Implementation

- [X] T029 [US2] Add `RequiredFeatData` (`FeatIndex` 0, `FocusIndex` 1) and `CharacterClassFeatData.RequiredFeatsIndex`
  (10) to `DnDGen.CharacterGen/Tables/DataIndexConstants.cs`, with cases in
  `DnDGen.CharacterGen.Tests.Unit/Tables/DataIndexConstantsTests.cs`
- [X] T030 [US2] Create `DnDGen.CharacterGen/Selectors/Selections/RequiredFeatDataSelection.cs`
  (moving `RequirementMet`). Create `CharacterClassFeatDataSelection.cs` (moving
  `RequirementsMet`) in the same folder.
- [X] T031 [US2] Rewrite every `{CLASS}FeatData.xml` under `DnDGen.CharacterGen/Feats/Tables/Data/CharacterClasses/`:
  join the 10 entries with `@`, and append section 10 from `RequiredFeats.xml` for the row's key.
  `Feat/Focus` becomes `Feat#Focus`, `Feat` becomes `Feat#`, and items are joined with `|`.
  Leave `RequiredFeats.xml` untouched until T053.
- [X] T032 [US2] Call `Kernel.BindDataSelection<CharacterClassFeatDataSelection>()` in
  `DnDGen.CharacterGen/IoC/Modules/SelectorsModule.cs`
- [X] T033 [US2] Make `FeatsSelector.SelectClass` in `DnDGen.CharacterGen/Feats/Selectors/FeatsSelector.cs`
  return the parsed rows. Update `IFeatsSelector`, `ClassFeatsGenerator`, `FeatFocusGenerator`,
  and `IFeatFocusGenerator` to `CharacterClassFeatDataSelection` and `RequiredFeatDataSelection`.
- [X] T034 [US2] Delete `DnDGen.CharacterGen/Feats/Selectors/CharacterClassFeatSelection.cs` and
  its tests. Keep `RequiredFeatSelection.cs` while racial and additional rows still use it (until
  T053).
  Deviation: `RequiredFeatSelection` was replaced everywhere in this phase (`d143ac22`), not kept
  until T053, because `FeatFocusGenerator` takes required feats for both class and additional
  feats. Racial and additional feats still fill it from `RequiredFeats.xml` until Phases 5 and 6.
- [X] T035 [US3] Verify
- [X] T036 Commit and stop: "Read class feat data through ICollectionDataSelector, with required
  feats folded in". Wait for the maintainer's review.

## Phase 5: Racial feats: `RacialFeatDataSelection` (commit 5)

**Goal**: `{RACE}FeatData` rows parse completely, with required feats in section 11.

**Independent test**: The `RacialFeatDataTests` fixtures (71 base race and 15 metarace files,
plus the no-metarace table) pass. The 16 rows with required feats assert them (9 `RequiredFeats`
keys: the 6 giants, Merrow, and Ogre share Medium Armor Proficiency).

### Tests first

- [X] T037 [P] [US2] Create `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/RacialFeatDataSelectionTests.cs`.
  - Defaults; `SectionCountIs12`.
  - `Map` both ways for indices 0–11. Sections 8–9 map to `MinimumAbilities` with 0, 1, and many
    abilities sharing one value. `""` means none.
  - Move every `RequirementsMet` case from `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/RacialFeatSelectionTests.cs`.
- [X] T038 [US2] Rebase the `RacialFeatData(...)` base in
  `DnDGen.CharacterGen.Tests.Integration.Tables/Feats/Data/Racial/RacialFeatDataTests.cs`: build a
  `RacialFeatDataSelection` with a required-feats parameter, and assert
  `DataHelper.Parse(selection)`. Add the required feats to the 16 affected rows' cases.
  Done in the per-fixture shape agreed in Phase 4 review: a non-virtual `AssertRacialFeatData`, and
  one `{RACE}FeatData` method per fixture taking only the optional parameters its cases use.
- [X] T039 [US2] Update the `SelectRacial` cases in `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/FeatSelectorTests.cs`,
  and `DnDGen.CharacterGen.Tests.Unit/Feats/RacialFeatsGeneratorTests.cs`, to the new type
- [X] T040 [P] [US2] Add `AssertNotSingleton<ICollectionDataSelector<RacialFeatDataSelection>>()`
  to `SelectorsModuleTests.cs`
- [X] T041 [US2] Run T037–T040 and confirm they fail for the expected reason

### Implementation

- [X] T042 [US2] Add `RacialFeatData.RequiredFeatsIndex` (11) to `DataIndexConstants.cs`, with its
  test case
- [X] T043 [US2] Create `DnDGen.CharacterGen/Selectors/Selections/RacialFeatDataSelection.cs`,
  moving `RequirementsMet` and `MinimumAbilityMet`
- [X] T044 [US2] Rewrite every `{RACE}FeatData.xml` and `FeatData.xml` under
  `DnDGen.CharacterGen/Feats/Tables/Data/Racial/`: join the 11 entries with `@` and append
  section 11, as in T031
- [X] T045 [US2] Bind it in `SelectorsModule.cs`. Make `FeatsSelector.SelectRacial` return the
  parsed rows, and update `IFeatsSelector` and `RacialFeatsGenerator`.
- [X] T046 [US2] Delete `DnDGen.CharacterGen/Feats/Selectors/RacialFeatSelection.cs` and its tests
- [X] T047 [US3] Verify
- [X] T048 Commit and stop: "Read racial feat data through ICollectionDataSelector, with required
  feats folded in". Wait for the maintainer's review.

## Phase 6: Additional feats: `AdditionalFeatDataSelection`, requirements folded in (commit 6)

**Goal**: `AdditionalFeatData` rows parse completely: 16 sections (data-model.md). The
requirement side tables and groups are gone.

**Independent test**: `AdditionalFeatDataTests` asserts, for all 109 feats, every value the
deleted requirement tables and groups asserted. `AdditionalFeatsGeneratorTests` passes.

### Tests first

- [X] T049 [P] [US2] Create the nested-selection tests in
  `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/`:
  - `RequiredSkillDataSelectionTests.cs`: `SectionCountIs3`, `Separator` `'#'`, `Map` both ways,
    and `RequirementMet` cases moved from `DnDGen.CharacterGen.Tests.Unit/Skills/Selectors/RequiredSkillSelectionTests.cs`.
  - `RequiredClassDataSelectionTests.cs`: `SectionCountIs2`, `Separator` `'#'`, `Map` both ways.
- [X] T050 [P] [US2] Create `DnDGen.CharacterGen.Tests.Unit/Selectors/Selections/AdditionalFeatDataSelectionTests.cs`.
  - Defaults; `SectionCountIs16`.
  - `Map` both ways for every index. Required feats, skills, and classes each as 0, 1, and many.
    Abilities as none, each of the six alone (so a swapped section fails), and two together.
    `CanBeTakenMultipleTimes` true and false.
  - Move every `ImmutableRequirementsMet` and `MutableRequirementsMet` case from
    `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/AdditionalFeatSelectionTests.cs`.
- [X] T051 [US2] Rebase the `AdditionalFeatData(...)` base in
  `DnDGen.CharacterGen.Tests.Integration.Tables/Feats/Data/Additional/AdditionalFeatDataTests.cs`
  to build an `AdditionalFeatDataSelection` and assert `DataHelper.Parse(selection)` appears
  exactly once in the `All` collection, which has 109 entries (R9). Each feat's `TestCase` keeps
  its 5 values; its requirements come from dictionaries in the fixture keyed by feat, carried over
  from the deleted tests, and a test checks every dictionary key is an additional feat. Fold in:
  - its required feats, from `RequiredFeatsTests.cs`;
  - its skills, from `Feats/Requirements/Skills/` (21 fixtures);
  - its abilities, from `Feats/Requirements/Abilities/` (20);
  - its classes, from `Feats/Requirements/Classes/` (27);
  - whether it is in `Taken Multiple Times`, from `FeatGroupsTests.cs`.
- [X] T052 [US2] Update `DnDGen.CharacterGen.Tests.Unit/Feats/Selectors/FeatSelectorTests.cs`
  `SelectAdditional` cases. Update `DnDGen.CharacterGen.Tests.Unit/Feats/AdditionalFeatsGeneratorTests.cs`
  to the new types, and drop its stale `Taken Multiple Times` collection mocks.
- [X] T053 [US2] Delete the tests of the folded tables and groups:
  - `DnDGen.CharacterGen.Tests.Integration.Tables/Feats/RequiredFeatsTests.cs`;
  - `DnDGen.CharacterGen.Tests.Integration.Tables/Feats/Requirements/` (68 fixtures);
  - the `Has Class Requirements`, `Has Skill Requirements`, `Has Ability Requirements`, and
    `Taken Multiple Times` cases in `FeatGroupsTests.cs`;
  - their constant cases in `DnDGen.CharacterGen.Tests.Unit/Tables/GroupConstantsTests.cs` and
    `TableNameConstantsTests.cs` (`RequiredFeats`, `FEATClassRequirements`,
    `FEATAbilityRequirements`, `FEATSkillRankRequirements`).
- [X] T054 [P] [US2] Add `AssertNotSingleton<ICollectionDataSelector<AdditionalFeatDataSelection>>()`
  to `SelectorsModuleTests.cs`
- [X] T055 [US2] Run T049–T054 and confirm they fail for the expected reason

### Implementation

- [X] T056 [US2] Add the `AdditionalFeatData` indices 5–15, plus `RequiredSkillData` (0–2) and
  `RequiredClassData` (0–1), to `DataIndexConstants.cs`, with test cases
- [X] T057 [US2] Create in `DnDGen.CharacterGen/Selectors/Selections/`:
  - `RequiredSkillDataSelection.cs`, moving `RequirementMet` from
    `Skills/Selectors/RequiredSkillSelection.cs`;
  - `RequiredClassDataSelection.cs`;
  - `AdditionalFeatDataSelection.cs`, moving `ImmutableRequirementsMet`,
    `MutableRequirementsMet`, and the private focus helpers.
- [X] T058 [US2] Rewrite `DnDGen.CharacterGen/Feats/Tables/Data/Additional/AdditionalFeatData.xml`
  as one collection, `All` (R9), with one 16-section entry per feat. Join the 5 entries, then
  append:
  - `Feat` (the collection name);
  - required feats (`#` items joined with `|`);
  - required skills (`Skill#Focus#Ranks`, `|`);
  - Strength, Constitution, Dexterity, Intelligence, Wisdom, Charisma (0 when absent);
  - required classes (`Class#Level`, `|`);
  - `True`/`False` for taken multiple times.
- [X] T059 [US2] Delete these from the tables and the csproj:
  - `DnDGen.CharacterGen/Feats/Tables/RequiredFeats.xml`;
  - `DnDGen.CharacterGen/Feats/Tables/Requirements/` (68 tables, including the unread
    `Nature SenseSkillRankRequirements`);
  - the four groups in `FeatGroups.xml`.

  Remove their `EmbeddedResource` entries from `DnDGen.CharacterGen/DnDGen.CharacterGen.csproj`.
- [X] T060 [US2] Remove these constants: `TableNameConstants.Set.Collection.RequiredFeats`,
  `Formattable.Adjustments.FEATClassRequirements`, `FEATAbilityRequirements`, and
  `FEATSkillRankRequirements`; and the four group constants in `GroupConstants`.
- [X] T061 [US2] Bind it in `SelectorsModule.cs`. Make `FeatsSelector.SelectAdditional` return the
  parsed rows; its group lookups, `GetRequiredFeats`, and `GetRequiredSkills` are deleted. Update
  `AdditionalFeatsGenerator`.
- [X] T062 [US2] `FeatsSelector` stays until Phase 6b, which deletes it (decided 2026-12-01, R9).
  Its constructor drops `ICollectionSelector` and `IAdjustmentsSelector`, which nothing in it reads
  any more.
  `SelectAdditional` reads `SelectFrom(Config.Name, AdditionalFeatData, GroupConstants.All)`, with
  `SelectAdditional` cases for 0, 1, and 2 rows in `FeatSelectorTests.cs`.
- [X] T063 [US2] Delete these, and their tests:
  - `DnDGen.CharacterGen/Feats/Selectors/AdditionalFeatSelection.cs`;
  - `RequiredFeatSelection.cs` (already gone: replaced in Phase 4, `d143ac22`);
  - `DnDGen.CharacterGen/Skills/Selectors/RequiredSkillSelection.cs`.
- [X] T064 [US3] Verify
- [X] T065 Commit and stop: "Read additional feat data through ICollectionDataSelector, with every
  requirement folded in". Wait for the maintainer's review.

## Phase 6b: Consolidate the feat data tables (commit 6b)

**Goal**: One `ClassFeatData` and one `RacialFeatData` table, keyed by class or race, with one
entry per feat (R9). The generators read them directly, and `FeatsSelector` is gone.

**Independent test**: Each class and race fixture asserts its collection's entry count and each
entry exactly once, with the same values as before. The generator tests pass against the data
selectors.

### Tests first

- [X] T095 [US2] Confirm Infrastructure reads a collection with an empty name (the no-metarace
  `FeatData`, since `RaceConstants.Metaraces.None` is `""`). If it can't, choose its key and
  record it in R9.
- [X] T096 [US2] Merge the 46 class fixtures into one `ClassFeatDataTests`, and the 95 racial
  fixtures into one `RacialFeatDataTests` (decided in review: a new collection should mean new
  cases, not a new test class). A `[OneTimeSetUp]` dictionary holds each collection's expected
  selections; each `TestCase` is a collection, asserted whole with `AssertCollection`, and
  `CollectionNames` asserts the table's keys are the dictionary's (revised in review, R9).
  `FeatGroupOrderDependency` (Ghost, Ranger) asserts entry order. Add the 5 rows no fixture
  asserted (R9).
- [X] T097 [US2] `ClassFeatsGeneratorTests`, `RacialFeatsGeneratorTests`, and
  `AdditionalFeatsGeneratorTests` mock `ICollectionDataSelector<T>.SelectFrom` with the table and
  key, in place of `IFeatsSelector`.
- [X] T098 [P] [US2] Remove the `IFeatsSelector` case from `SelectorsModuleTests.cs`. Update
  `TableNameConstantsTests.cs`: add `ClassFeatData` and `RacialFeatData`, remove
  `CLASSFeatData` and `RACEFeatData`.
- [X] T099 [US2] Run T096–T098 and confirm they fail for the expected reason

### Implementation

- [X] T100 [US2] Merge the tables by script: each `{CLASS}FeatData.xml` collection's entry, in
  order, into `ClassFeatData.xml` under the class's name, and each `{RACE}FeatData.xml` into
  `RacialFeatData.xml`. Delete the 141 old files and their `EmbeddedResource` entries.
- [X] T101 [US2] Replace `Formattable.Collection.CLASSFeatData` and `RACEFeatData` with
  `Set.Collection.ClassFeatData` and `RacialFeatData` in `TableNameConstants.cs`.
- [X] T102 [US2] Make `ClassFeatsGenerator`, `RacialFeatsGenerator`, and `AdditionalFeatsGenerator`
  take `ICollectionDataSelector<T>` and read with `SelectFrom`. Delete `IFeatsSelector`,
  `FeatsSelector`, `FeatSelectorTests.cs`, and the `SelectorsModule` binding.
- [X] T103 [US2] Fold `CrossClassFeatDataTests` and `CrossRaceFeatDataTests` into the two fixtures:
  every class, base race, and metarace in its group has a collection (domains, schools, and
  species are covered by `CollectionNames`).
- [X] T104 [US3] Verify
- [X] T105 Commit and stop: "Consolidate the feat data tables, and read them without
  FeatsSelector". Wait for the maintainer's review.

## Phase 7: Adjustments, the 16 single tables: `ICollectionTypeAndAmountSelector` (commit 7)

**Goal**: The 16 single adjustment tables (`TableNameConstants.Set.Adjustments`, less
`CohortLevels`) are `@N` rows read through `ICollectionTypeAndAmountSelector` (split decided
2026-12-02, R10). The 7 formattable families and `CohortLevels` are Phase 7b.

**Independent test**: The 16 tables' `AdjustmentsTests` fixtures pass, untouched, through the
rebased base. Every unit fixture that reads them passes with `Mock<ICollectionTypeAndAmountSelector>`.

### Tests first

- [X] T066 [US2] Add `AssertTypeAndAmount(name, int)`-style support to
  `DnDGen.CharacterGen.Tests.Integration.Tables/AdjustmentsTests.cs` for converted tables: the
  collection is exactly `DataHelper.Parse(new TypeAndAmountDataSelection { Type = string.Empty, Roll = amount })`,
  as CreatureGen's `AdjustmentsTests` does. The 16 fixtures assert through it; the family
  fixtures keep the old assertion until 7b. Drop the unused `TrueString` and `FalseString`.
- [X] T067 [US2] In each unit fixture that reads the 16 tables, mock
  `ICollectionTypeAndAmountSelector`: `SelectFrom(table, name)` setups become
  `SelectOneFrom(Config.Name, table, name)` returning `{ Type = "", AmountAsDouble = n }`, and
  `SelectAllFrom(table)` setups return one-item lists, converted at call time so later changes to a
  test's dictionary still count. A fixture that relied on an unmatched read returning 0 gets an
  explicit catch-all in `Setup`. One shared helper in the unit project builds the selections.
  Fixtures: `CharacterClassGeneratorTests`, `ArmorClassGeneratorTests`, `CombatGeneratorTests`,
  `HitPointsGeneratorTests`, `AdditionalFeatsGeneratorTests`, `RacialFeatsGeneratorTests`,
  `LeadershipGeneratorTests`, `AnimalGeneratorTests`, `MagicGeneratorTests`, `RaceGeneratorTests`,
  `SkillsGeneratorTests`, `RandomizerVerifierTests`.
- [X] T068 [US2] Update `DnDGen.CharacterGen.Tests.Integration.IoC/Factories/LeadershipGeneratorFactory.cs`
  for `LeadershipGenerator`'s new dependency. Not needed: every file in `Factories/` is excluded
  from the build (`Compile Remove`) and unchanged since the first commit (T106).
- Also: the stale `SelectAllFrom(MonsterHitDice)` mocks in `HitPointsGeneratorTests` and
  `RacialFeatsGeneratorTests` never matched the code's single reads, so those tests ran with 0
  monster hit dice. They now mock `SelectOneFrom` with the hit dice they meant. The
  `AerialManeuverabilityTests` reads of `AerialSpeeds` parse the entry, so the 0-speed test isn't
  vacuous.
- [X] T069 [US2] Run T066–T068 and confirm they fail for the expected reason

### Implementation

- [X] T070 [US2] Rewrite the 16 tables: each `<entry>N</entry>` becomes `<entry>@N</entry>`. The
  script asserts each had exactly one integer per row (R3).
- [X] T071 [US2] Switch their readers to `ICollectionTypeAndAmountSelector`:
  `SelectOneFrom(Config.Name, table, name).Amount`, or `SelectAllFrom(Config.Name, table)` with
  `.Single().Amount`. Files: `CharacterClassGenerator`, `ArmorClassGenerator`, `CombatGenerator`,
  `HitPointsGenerator`, `AdditionalFeatsGenerator`, `RacialFeatsGenerator`, `LeadershipGenerator`,
  `AnimalGenerator`, `MagicGenerator`, `RaceGenerator` (its single-table reads only),
  `SkillsGenerator`, `RandomizerVerifier`.
- [X] T072 [US3] Verify
- [X] T073 Commit and stop: "Read the single adjustment tables through
  ICollectionTypeAndAmountSelector". Wait for the maintainer's review.

## Phase 7b: Consolidate the adjustment families into typed tables (commit 7b)

**Goal**: The 490 formattable adjustment tables become one typed table per family, keyed by
the formattable part, with the old collection name as each entry's `Type` (R10). `CohortLevels`
converts with `LeadershipSelector`. `IAdjustmentsSelector` and `AdjustmentsSelector` are deleted.

Families (R10): ability adjustments (by race or age), heights and weights (by race, typed by
gender), spells per day and known spells (by class and level), follower quantities (by follower
level), and ages (by race).

- [X] T107 [US2] Settle each family's key and type (R10): 7 tables, `AbilityAdjustments`,
  `Heights`, `Weights`, `SpellsPerDay`, `KnownSpells` (`"{Class}:{Level}"`), `Followers` (by
  leadership score, with `Cohort` folded in), and `Ages`.
- [X] T108 [US2] Tests first: one fixture per new table with a `[OneTimeSetUp]` dictionary, as
  Phase 6b; unit fixtures for `AbilityAdjustmentsSelector`, `SpellsGenerator`, `RaceGenerator`
  (heights, weights, ages), `LeadershipSelector`; remove the `IAdjustmentsSelector` IoC case.
- [X] T109 [US2] Merge the tables by script, switch the readers, delete the formattable names,
  `IAdjustmentsSelector`, `AdjustmentsSelector`, `AdjustmentsSelectorTests`, and the binding.
- Also: the tables tests build on the maintainer's `TypeAndAmountTests` base (renamed in
  `ddac5365`), which gains `AssertTypesAndAmounts`. The cross tests for spells, ability
  adjustments, and ages fold into their fixtures as superset checks of the table's keys, as in
  Phase 6b. `LeadershipSelector` reads one `Followers` collection per call (revised in review):
  the score if it is a collection, nothing below `MinimumScore` (1), `MaximumScore` (25) above it.
  `FollowersTests` pins the table's scores to exactly that range.
- [X] T110 [US3] Verify
- [X] T111 Commit and stop: "Consolidate the adjustment families into typed tables". Wait for the
  maintainer's review.

## Phase 8: Polish: release notes and final checks (commit 8)

- [X] T075 [US1] Run quickstart Q5. There are no `IAdjustmentsSelector` or `ISkillSelector`
  references, no hand-rolled `*FeatSelection` type declarations, and no `DataIndexConstants` use
  outside `Selectors/Selections` and `DataIndexConstants.cs` (SC-001). The broad `FeatSelection`
  text search also matches ordinary local variable names, so type declarations were checked directly.
- [X] T076 [US1] Run this branch's stress tests with the same command used for `main`'s figures:
  the default configuration (the short run), no coverage, and
  `--logger "console;verbosity=detailed"`. All 66 runnable cases passed; one existing test was
  skipped by its time-limit guard. Record each test's "Iterations Per Second" under **Performance**
  below, next to `main`'s. Three short runs were used because of run-to-run variance.

  This measure is independent of the time limit. Duration isn't, because the stressor runs to a
  fixed time budget. `main` is the "before": the current branch already carries the newer RollGen
  and Infrastructure. The original three-run branch sample had a median per-test generator geometric
  mean of 114.09 versus 133.54 in the recorded `main` sample (-14.6%), outside the plan's ±10%
  unchanged range. A follow-up ran the same short command three times on each exact baseline commit
  (`966e5e80`) and this branch; each run had 66 passes and one existing time-limit skip. Fresh median
  generator geometric means were 83.84 for baseline and 129.76 for this branch (+54.8%), so the
  apparent regression did not reproduce. However, the fresh baseline differs from its earlier
  recorded figure by -37.2%, and individual generator tests varied by 2.56x–4.34x on baseline and
  2.68x–5.36x on this branch. The short benchmark is too noisy to attribute these differences or
  draw a reliable performance conclusion; the original regression concern is unresolved pending a
  longer or otherwise controlled benchmark.

  For PR review, use [Azure Pipelines main build 2600's stress output](https://dev.azure.com/dndgen/DnDGen/_build/results?buildId=2600&view=logs&j=12f1170f-54f2-53f3-20dd-22fc7dff55f9&t=f2cb40b3-d96b-536c-354f-6c9964cb5eb2)
  ([direct log](https://dev.azure.com/dndgen/DnDGen/_apis/build/builds/2600/logs/11?api-version=7.1)).
  The build succeeded on `966e5e80`; its Stress-configuration run collected code coverage and had
  66 passes, one skip, and 50.66 minutes of test execution. Compare it with the PR's GitHub Actions
  full-length stress run as an additional reference, accounting for instrumentation and environment
  differences. A controlled same-environment comparison is needed to isolate a regression.
- [X] T077 [US1] Confirmed against `0346d8eb`: the only integration/stress test-source change is
  the documented `LeadershipGeneratorTests.cs` exception below. The full diff contains exactly
  those three documented files; the other two changes are package metadata, not test-source changes.
  - **Intentional test exception** (`219e817c`):
    `DnDGen.CharacterGen.Tests.Integration/Leaders/LeadershipGeneratorTests.cs` adds
    `[Repeat(100)]` to the three follower-generation cases to make random flakiness easier to expose.
    `SomeFollowersHappen` now calls `GenerateLeadership(14, 2, ...)` and requires level 3 followers;
    `FollowersHappen` asserts levels 3-6 are zero, while `SomeFollowersHappen` requires levels 1-3
    and excludes level 6. These expectations distinguish the outcomes represented in `Followers.xml`;
    they are not a production behavior change.
  - **Package-update exceptions** (`4244eb10`):
    `DnDGen.CharacterGen.Tests.Integration/DnDGen.CharacterGen.Tests.Integration.csproj` and
    `DnDGen.CharacterGen.Tests.Integration.Stress/DnDGen.CharacterGen.Tests.Integration.Stress.csproj`
    update `NUnit3TestAdapter` from 6.3.1 to 6.4.0. These are dependency updates, not test changes.
  Verify that no other integration or stress test sources changed, so SC-002 holds apart from the
  intentional test-maintenance exception above.
- [X] T078 Updated `<PackageReleaseNotes>` in `DnDGen.CharacterGen/DnDGen.CharacterGen.csproj`
  for 17.0.0: tables use DnDGen.Infrastructure data and type-and-amount selectors, and the public
  `RequiredSkillSelection` was removed ([contracts/public-api.md](contracts/public-api.md)).
- [X] T106 Cleanup scan completed after Phase 7b and before release notes. The maintainer approved
  the spell-level consolidation, excluded-factory deletion, stale setup cleanup, and a final trace of
  the three GroupConstants. Each approved action is handled in its own commit.
  - **Spell-level consolidation (completed):** the 38 XML tables under `Magics/Tables/Spells/Known`
    (8 spellcasting classes, 22 domains, and 8 schools) are one `SpellLevels.xml` TypeAndAmount
    collection table keyed by source (class, domain, or school), with each row storing the spell as
    `Type` and its level as `Amount`. It preserves all 2,047 spell entries. One table-test fixture
    asserts all 38 source collections and their complete expected rows. `SpellsGenerator` reads
    source rows once and groups by level for class, specialist, and prohibited-field spell lookups.
  - **Excluded IoC factories (completed):** deleted `ArmorGeneratorFactory.cs`,
    `CollectionsMapperFactory.cs`, `LeadershipGeneratorFactory.cs`, `PercentileMapperFactory.cs`,
    and `WeaponGeneratorFactory.cs`, along with their five `Compile Remove` entries. The source files
    had no call sites and were excluded from compilation; rationale is recorded under Removals in
    [spec.md](spec.md).
  - **Stale setup (completed):** removed the catch-all `SelectAllFrom(It.IsAny<string>())` mock from
    `SkillsGeneratorTests.Setup`; `SkillsGenerator` has no such call site. The evidence is recorded
    under Removals in [spec.md](spec.md).
  - **GroupConstants trace (completed):** `Favored Enemies` is a runtime focus key in `FeatFoci.xml`
    and `ClassFeatData.xml`, consumed through `FeatFocusGenerator`; keep it. `Manual Crossbows` is a
    `FocusType` in `AdditionalFeatData.xml`; `FeatFocusGenerator` returns literal focus types that
    are not FeatFoci collection keys, so keep it. `Needs Ammunition` has no production-code or table
    data reference beyond its declaration and test, and no active original purpose could be found
    in repository history; removed the constant and its test case. All 68 `TableNameConstants` and
    50 `DataIndexConstants` declarations were checked and have production references.
  - **Other per-name tables:** the remaining candidates from the scan (`HasSpecialistFields`,
    `KnowsAdditionalSpells`, `LevelNPower`, formattable base-race/metarace and character-class
    tables, and age-roll tables) use Percentile/BooleanPercentile selectors. Per the maintainer's
    clarification, these cannot be consolidated through the Collection selector and are not
    consolidation candidates.
  - **Dead tables/entries:** all 246 XML files are explicitly embedded and the tables-test project
    has 260 C# sources. A basename/fixture cross-check found no confirmed unreferenced resource;
    it does not prove individual rows are consumed, and no specific unreferenced entry was
    established. `Self-TaughtAgeRolls.xml` is a basename-search exception because its fixture is named
    `SelfTaughtAgeRollsTests`, but the matching fixture exists. No row-level removals are proposed
    without a reader/test trace.
  - **Pass-through selectors:** reviewed `AbilityAdjustmentsSelector`, `LanguageCollectionsSelector`,
    `LeadershipSelector`, and `TreasureLevelSelector`; each composes, transforms, or applies domain
    rules in addition to selecting, so no selector that only wraps one `Select*From` was identified.

  Any agreed removal goes in its own commit, with II.2.c evidence in spec.md's Removals.
- [X] T079 Committed as "17.0.0 release notes: Infrastructure selectors"; stop for the
  maintainer's review before opening the pull request.

## Dependencies

- Phases run strictly in order, because each is one reviewed commit (Q2).
- Phase 2b runs before Phase 3. Each later phase's Verify has no random-only lines left to wobble.
- Phase 3 sets the patterns the later phases reuse.
- Phases 4 and 5 leave `RequiredFeats.xml` and `RequiredFeatSelection` in place for the rows not
  yet folded. Phase 6 removes them.
- Phase 6 deletes the 68 requirement tables before Phase 7 rewrites the rest, so no table is
  rewritten and then deleted.
- Phase 7 depends on T062's decision (whether `FeatsSelector` still exists).

## Parallel opportunities

Within a phase, tasks marked [P] touch different files and can run together, for example T009,
T010, and T011, or T022, T023, and T027. The phases themselves don't overlap.

## Implementation strategy

- **MVP**: Phases 1–3. Coverage settings, cruft removal, and one complete conversion that proves
  every pattern (selection, binding, IoC test, tables base) before the large phases.
- **Then**: Phases 4–7, each reviewed on its own. Phase 7 is the largest diff by file count, but
  the most mechanical.

## Coverage log

*The first row is recorded by T003, and each later row by that phase's Verify task. Each row's
rates must be at least the previous row's.*

*Rates come from merging the five tiers' cobertura reports with `dotnet-coverage merge`, exactly
as CI does (quickstart Q4), so they match what CI will see. A drop is investigated with the
per-tier comparison (`gaps.py`):*
- *a line or branch only the random tiers reach is a missing deterministic case, and gets one
  (Phase 2b);*
- *a line the deterministic tiers do cover, but the merge reports as 0/0, is a merge artefact,
  and is noted in the row.*

| After | Line coverage | Branch coverage |
|---|---|---|
| Phase 1 (baseline) | 99.68% (4,009 / 4,022) | 99.73% (1,103 / 1,106) |
| Phase 2 | 99.68% (4,009 / 4,022) | 99.71% (1,019 / 1,022): lower. 97 lines and 14 branches are reached only by the random tiers (Phase 2b), and the merge dropped `SetClassNameRandomizer.cs:25`'s 2/2 branches |
| Phase 2b-1 | 99.70% (4,010 / 4,022) | 99.73% (1,105 / 1,108): back at the baseline; random-only lines now 22 in 7 files, all in 2b-2 |
| Phase 2b-2 | 99.70% (4,010 / 4,022) | 99.73% (1,107 / 1,110): no line or branch is reached only by the random tiers; 12 lines are reached by no tier (decision pending) |
| Phase 2b follow-up | 99.75% (4,008 / 4,018) | 99.71% (1,021 / 1,024): lower, but the same 3 branches are uncovered (`Spell.cs:23`, `RandomizerVerifier.cs:42`); only the merged total fell from 1,110 to 1,024, the merge artefact. Line by line across the tiers: 99.73% (1,105 / 1,108), unchanged |
| Phase 2b uncovered lines | 100.00% (4,018 / 4,018) | 99.90% (1,023 / 1,024): one real partial branch left, `FeatFocusGenerator.cs:150` (no unit test passes a skill that has a focus); case awaiting approval |
| Phase 2b complete | 100.00% (4,018 / 4,018) | 100.00% (1,012 / 1,012): every line and branch covered, none only by the random tiers |
| Phase 3 | 100.00% (4,025 / 4,025) | 100.00% (1,018 / 1,018): none only by the random tiers |
| Phase 4 | 100.00% (4,076 / 4,076) | 100.00% (1,132 / 1,132): none only by the random tiers |
| Phase 5 | 100.00% (4,114 / 4,114) | 100.00% (1,142 / 1,142): none only by the random tiers |
| Phase 6 | 100.00% (4,145 / 4,145) | 100.00% (1,160 / 1,160): none only by the random tiers |
| Phase 6b | 100.00% (4,120 / 4,120) | 100.00% (1,062 / 1,062): none only by the random tiers. Totals fell with FeatsSelector and the per-table name formatting removed |
| Phase 7 | 100.00% (4,126 / 4,126) | 100.00% (1,172 / 1,172): none only by the random tiers |
| Phase 7b | 100.00% (4,108 / 4,108) | 100.00% (1,192 / 1,192): none only by the random tiers. Fewer lines with AdjustmentsSelector removed |
| Phase 8 (cleanup and 17.0.0 release notes) | 100.00% (4,114 / 4,114) | 100.00% (1,090 / 1,090): all five tiers passed; all 115 covered source files are in DnDGen.CharacterGen.dll |
| Phase 8 SpellLevels follow-up | 100.00% (4,126 / 4,126) | 100.00% (1,208 / 1,208): all five tiers passed; all 115 covered source files are in DnDGen.CharacterGen.dll |

## Performance

*Iterations per second from the stress tests' detailed console output. The two local columns use
short runs, the default configuration, and no coverage on the same machine. Local `main` is
`966e5e80` (16.0.4: .NET 8, RollGen 16.0.6, Stress 4.1.4), measured from a separate worktree;
the branch values are per-test medians from three runs (T076). Azure `main` is build 2600 of the
same commit, using the Stress configuration and code coverage on an Azure Pipelines hosted agent.
Its single-run figures are an additional reference, not a controlled comparison with local results.*

*Tests are grouped by what they stress, because the groups differ by orders of magnitude. Generators build whole characters or leadership, and are far slower. The verifier checks randomizer compatibility. Randomizers pick a single value. Each group has its own geometric mean, and there is one across all tests.*

| Category | Stress test | Local `main` | Local branch (median) | Azure `main` (build 2600) |
|---|---|---|---|---|
| Generator | `StressAquatic` | 57.64 | 27.60 | 27.67 |
| Generator | `StressCharacter` | 85.26 | 61.64 | 35.75 |
| Generator | `StressCohort` | 93.38 | 66.84 | 37.07 |
| Generator | `StressFollower` | 139.25 | 93.95 | 54.30 |
| Generator | `StressLeadership` | 3,778.37 | 9,706.15 | 1,293.50 |
| Generator | `StressMonster` | 54.74 | 45.64 | 21.55 |
| Generator | `StressNPC` | 122.98 | 111.48 | 44.34 |
| Generator | `StressNPCCohort` | 91.51 | 84.23 | 43.64 |
| Generator | `StressNPCFollower` | 183.74 | 142.60 | 65.65 |
| Generator | `StressSpellcaster` | 65.98 | 58.99 | 21.70 |
| **Generator** | **Geometric mean (10 tests)** | **133.54** | **114.09** | **52.30** |
| Verifier | `StressAlignmentVerification` | 3,399.72 | 6,169.85 | 981.38 |
| Verifier | `StressClassVerification` | 5,671.55 | 10,313.03 | 2,066.00 |
| Verifier | `StressRaceVerification` | 19,223.59 | 91,910.38 | 5,737.28 |
| Verifier | `StressRandomizerVerification` | 2,385.72 | 4,360.67 | 1,046.02 |
| **Verifier** | **Geometric mean (4 tests)** | **5,453.18** | **12,637.02** | **1,867.68** |
| Randomizer | `StressAnyAlignment` | 26,121.86 | 37,768.74 | 8,896.72 |
| Randomizer | `StressAnyBaseRace` | 1,391.85 | 540.56 | 439.90 |
| Randomizer | `StressAnyLevel` | 74,580.11 | 516,709.48 | 33,131.70 |
| Randomizer | `StressAnyMetarace` | 1,217.24 | 496.72 | 617.60 |
| Randomizer | `StressAnyNPCClassName` | 2,503.87 | 811.90 | 839.75 |
| Randomizer | `StressAnyPlayerClassName` | 1,371.18 | 561.79 | 586.39 |
| Randomizer | `StressArcaneSpellcasterClassName` | 2,080.75 | 811.64 | 706.05 |
| Randomizer | `StressAverageAbilities` | 2,483.35 | 9,259.88 | 2,300.27 |
| Randomizer | `StressBestOfFourAbilities` | 5,060.74 | 43,950.81 | 3,558.10 |
| Randomizer | `StressChaoticAlignment` | 18,146.60 | 24,676.65 | 8,161.02 |
| Randomizer | `StressDivineSpellcasterClassName` | 2,255.74 | 986.87 | 722.57 |
| Randomizer | `StressEvilAlignment` | 20,496.37 | 21,855.90 | 6,169.49 |
| Randomizer | `StressForcedAnyMetarace` | 650.87 | 269.73 | 206.86 |
| Randomizer | `StressForcedGeneticMetarace` | 577.09 | 274.85 | 207.56 |
| Randomizer | `StressForcedUndeadMetarace` | 645.65 | 270.48 | 246.00 |
| Randomizer | `StressGeneticMetarace` | 1,416.42 | 582.43 | 463.76 |
| Randomizer | `StressGoodAbilities` | 4,631.66 | 12,142.02 | 2,499.91 |
| Randomizer | `StressGoodAlignment` | 21,246.58 | 27,781.19 | 7,385.70 |
| Randomizer | `StressHeroicAbilities` | 6,514.56 | 9,337.90 | 2,170.28 |
| Randomizer | `StressHighLevel` | 82,480.69 | 675,137.34 | 24,055.78 |
| Randomizer | `StressLawfulAlignment` | 21,851.45 | 26,981.10 | 6,211.82 |
| Randomizer | `StressLowLevel` | 83,317.56 | 647,574.11 | 36,968.38 |
| Randomizer | `StressLycanthropeMetarace` | 1,383.57 | 493.02 | 390.71 |
| Randomizer | `StressMediumLevel` | 78,502.30 | 755,500.61 | 23,471.71 |
| Randomizer | `StressMonsterBaseRace` | 590.78 | 253.78 | 289.90 |
| Randomizer | `StressNPCSetBaseRace` | 2,537.08 | 1,072.44 | 1,033.71 |
| Randomizer | `StressNeutralAlignment` | 21,351.93 | 30,630.56 | 9,634.53 |
| Randomizer | `StressNoMetarace` | 1,486.17 | 580.95 | 680.61 |
| Randomizer | `StressNonChaoticAlignment` | 19,143.50 | 37,023.43 | 7,807.06 |
| Randomizer | `StressNonEvilAlignment` | 24,767.65 | 34,966.40 | 10,828.19 |
| Randomizer | `StressNonGoodAlignment` | 25,914.69 | 33,103.43 | 8,798.12 |
| Randomizer | `StressNonLawfulAlignment` | 26,808.54 | 37,159.23 | 9,697.04 |
| Randomizer | `StressNonMonsterBaseRace` | 1,124.19 | 532.63 | 552.80 |
| Randomizer | `StressNonNeutralAlignment` | 24,329.67 | 30,844.66 | 7,924.55 |
| Randomizer | `StressNonSpellcasterClassName` | 2,025.48 | 832.75 | 890.57 |
| Randomizer | `StressNonStandardBaseRace` | 1,062.21 | 447.35 | 344.80 |
| Randomizer | `StressOnesAsSixesAbilities` | 11,818.85 | 34,621.65 | 4,071.93 |
| Randomizer | `StressPhysicalCombatClassName` | 2,156.97 | 898.17 | 575.49 |
| Randomizer | `StressPoorAbilities` | 11,172.51 | 43,252.44 | 4,976.84 |
| Randomizer | `StressSetAbilities` | 190,083.97 | 84,004.92 | 63,180.47 |
| Randomizer | `StressSetAlignment` | 2,288,115.89 | 1,201,581.95 | 1,828,282.58 |
| Randomizer | `StressSetBaseRace` | 1,364.60 | 495.50 | 479.27 |
| Randomizer | `StressSetClassName` | 1,450.33 | 523.14 | 626.97 |
| Randomizer | `StressSetLevel` | 15,229,091.22 | 4,487,571.00 | 7,559,310.35 |
| Randomizer | `StressSetMetarace` | 696.75 | 262.22 | 219.41 |
| Randomizer | `StressSetNPCClassName` | 2,657.56 | 1,061.90 | 743.45 |
| Randomizer | `StressSpellcasterClassName` | 1,577.79 | 728.59 | 738.42 |
| Randomizer | `StressStandardBaseRace` | 1,249.77 | 453.91 | 479.21 |
| Randomizer | `StressStealthClassName` | 1,900.14 | 881.16 | 655.74 |
| Randomizer | `StressTwoTenSidedDiceAbilities` | 10,878.23 | 43,369.26 | 4,975.34 |
| Randomizer | `StressUndeadMetarace` | 1,551.13 | 535.83 | 585.07 |
| Randomizer | `StressVeryHighLevel` | 82,096.38 | 687,407.23 | 36,500.29 |
| **Randomizer** | **Geometric mean (52 tests)** | **6,854.40** | **6,370.52** | **2,682.79** |
| **All** | **Geometric mean (66 tests)** | **3,722.24** | **3,610.11** | **1,445.26** |

### Local branch: ten-run follow-up

Ten sequential short runs of commit `3735bcac` used the default Debug configuration without coverage
on the local machine. Every run passed 66 tests and skipped the same time-limited test. Values are
iterations per second, with each median calculated as the average of the fifth and sixth sorted
results; geometric means are calculated across the per-test medians. These runs were not paired
with fresh `main` runs, so differences from the earlier samples are not a controlled comparison.
For example, `StressAquatic` ranged from 52.61 to 147.36 iterations per second across the ten runs.

| Category | Stress test | Local branch (median of 10) |
|---|---|---|
| Generator | `StressAquatic` | 127.14 |
| Generator | `StressCharacter` | 163.47 |
| Generator | `StressCohort` | 194.44 |
| Generator | `StressFollower` | 248.48 |
| Generator | `StressLeadership` | 27,707.69 |
| Generator | `StressMonster` | 145.87 |
| Generator | `StressNPC` | 298.23 |
| Generator | `StressNPCCohort` | 220.95 |
| Generator | `StressNPCFollower` | 391.34 |
| Generator | `StressSpellcaster` | 163.66 |
| **Generator** | **Geometric mean (10 tests)** | **333.71** |
| Verifier | `StressAlignmentVerification` | 17,003.17 |
| Verifier | `StressClassVerification` | 28,490.32 |
| Verifier | `StressRaceVerification` | 265,508.21 |
| Verifier | `StressRandomizerVerification` | 12,664.15 |
| **Verifier** | **Geometric mean (4 tests)** | **35,724.84** |
| Randomizer | `StressAnyAlignment` | 138,233.95 |
| Randomizer | `StressAnyBaseRace` | 1,626.75 |
| Randomizer | `StressAnyLevel` | 1,513,459.79 |
| Randomizer | `StressAnyMetarace` | 1,547.99 |
| Randomizer | `StressAnyNPCClassName` | 2,644.77 |
| Randomizer | `StressAnyPlayerClassName` | 1,348.32 |
| Randomizer | `StressArcaneSpellcasterClassName` | 2,334.52 |
| Randomizer | `StressAverageAbilities` | 11,844.58 |
| Randomizer | `StressBestOfFourAbilities` | 46,041.88 |
| Randomizer | `StressChaoticAlignment` | 75,879.84 |
| Randomizer | `StressDivineSpellcasterClassName` | 2,452.86 |
| Randomizer | `StressEvilAlignment` | 65,641.79 |
| Randomizer | `StressForcedAnyMetarace` | 762.12 |
| Randomizer | `StressForcedGeneticMetarace` | 679.59 |
| Randomizer | `StressForcedUndeadMetarace` | 779.88 |
| Randomizer | `StressGeneticMetarace` | 1,822.35 |
| Randomizer | `StressGoodAbilities` | 26,195.73 |
| Randomizer | `StressGoodAlignment` | 84,438.60 |
| Randomizer | `StressHeroicAbilities` | 39,169.83 |
| Randomizer | `StressHighLevel` | 1,358,454.70 |
| Randomizer | `StressLawfulAlignment` | 88,052.92 |
| Randomizer | `StressLowLevel` | 1,672,475.44 |
| Randomizer | `StressLycanthropeMetarace` | 1,623.55 |
| Randomizer | `StressMediumLevel` | 1,362,726.25 |
| Randomizer | `StressMonsterBaseRace` | 741.46 |
| Randomizer | `StressNPCSetBaseRace` | 2,951.16 |
| Randomizer | `StressNeutralAlignment` | 95,188.54 |
| Randomizer | `StressNoMetarace` | 1,774.75 |
| Randomizer | `StressNonChaoticAlignment` | 110,533.06 |
| Randomizer | `StressNonEvilAlignment` | 108,472.52 |
| Randomizer | `StressNonGoodAlignment` | 89,769.38 |
| Randomizer | `StressNonLawfulAlignment` | 108,824.55 |
| Randomizer | `StressNonMonsterBaseRace` | 1,558.15 |
| Randomizer | `StressNonNeutralAlignment` | 81,971.17 |
| Randomizer | `StressNonSpellcasterClassName` | 2,139.05 |
| Randomizer | `StressNonStandardBaseRace` | 1,229.35 |
| Randomizer | `StressOnesAsSixesAbilities` | 95,024.03 |
| Randomizer | `StressPhysicalCombatClassName` | 2,396.47 |
| Randomizer | `StressPoorAbilities` | 113,734.02 |
| Randomizer | `StressSetAbilities` | 212,702.70 |
| Randomizer | `StressSetAlignment` | 2,447,020.80 |
| Randomizer | `StressSetBaseRace` | 1,503.50 |
| Randomizer | `StressSetClassName` | 1,436.07 |
| Randomizer | `StressSetLevel` | 13,265,909.23 |
| Randomizer | `StressSetMetarace` | 801.33 |
| Randomizer | `StressSetNPCClassName` | 2,356.87 |
| Randomizer | `StressSpellcasterClassName` | 1,847.69 |
| Randomizer | `StressStandardBaseRace` | 1,385.86 |
| Randomizer | `StressStealthClassName` | 2,231.79 |
| Randomizer | `StressTwoTenSidedDiceAbilities` | 131,587.36 |
| Randomizer | `StressUndeadMetarace` | 1,576.76 |
| Randomizer | `StressVeryHighLevel` | 1,394,594.65 |
| **Randomizer** | **Geometric mean (52 tests)** | **17,133.75** |
| **All** | **Geometric mean (66 tests)** | **9,863.44** |
