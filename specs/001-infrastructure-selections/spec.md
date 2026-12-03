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
  Revised for the feat data tables on 2026-12-01 (below).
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
  `LevelXAnimalTricks`. Each is referenced only by its own case in `TableNameConstantsTests`, and
  the class is internal, so removing them changes nothing a consumer can see. They're removed,
  with those cases, in their own commit. The II.2.c evidence for each removal is under
  **Removals** below.
- Q: Should a selection's properties be filled after parsing? → A: No. Every property is mapped,
  so a selection stands on its own. Feat requirements therefore fold into the feat rows, as in
  CreatureGen's `FeatDataSelection`, and their side tables are deleted:
  - **Required feats** fold into all three feat rows, replacing `RequiredFeats`.
  - **Additional feats' other requirements** fold into `AdditionalFeatData`, replacing the 68
    `{FEAT}*Requirements` tables and the four feat groups that index them or flag
    taken-multiple-times feats:
    - skill ranks, a nested selection with its own `#` separator;
    - abilities;
    - classes;
    - taken-multiple-times.

  This is the one exception to keeping tables as they are.
- Q: Feat name in `AdditionalFeatData`? → A: Add a `Feat` section, so parsing supplies it rather
  than the collection name. The duplication is fine.
- Q: Performance of constant rolls? → A: RollGen converts non-roll values directly and caches
  every deterministic value it evaluates, so a constant amount is computed once. Together with
  parsing each row once and dropping the requirement lookups, generation is expected to get
  faster.

### Session 2026-12-01

- Q: Now that required feats are folded into the rows, do the per-class and per-race feat tables
  still earn their place? → A: No. Each existed so a collection could hold one row's entries, and
  so `RequiredFeats` could find a row by its key. Both reasons are gone. The 46 `{CLASS}FeatData`
  tables become one `ClassFeatData` table, and the 95 `{RACE}FeatData` tables become one
  `RacialFeatData` table, keyed by class, domain, school, or race, with one `@` entry per feat.
  This is CreatureGen's `SpecialQualityData` shape. Racial tables may go when CharacterGen
  consumes CreatureGen, but class and additional feats gain from it regardless (R9).
- Q: How is `AdditionalFeatData` keyed? → A: One collection, `All`, with one entry per feat. Every
  read loads all 109 feats and filters by name, so nothing looks up a single feat. CreatureGen's
  `FeatData` is keyed by feat because its `FeatFocusGenerator` reads one feat; CharacterGen's is
  handed what it needs.
- Q: Does `FeatsSelector` stay? → A: No. With one table per kind, each read is a single
  `SelectFrom(Config.Name, table, key)`, so the generators take the data selectors directly, and
  `IFeatsSelector`, `FeatsSelector`, and their tests are deleted (commit 6b).

### Session 2026-12-02

- Q: Should the formattable adjustment families be consolidated like the feat tables? → A: Yes.
  Each family's collection name is really a type, so each family becomes one typed table keyed by
  its formattable part (R10). It is its own commit, 7b, after commit 7 converts the 16 single
  tables to `@N`: split by table, so no table, reader, or fixture is rewritten twice.
  `CohortLevels` moves to 7b, because `LeadershipSelector` reads it and the follower tables through
  one method.

### Removals (II.2.c)

II.2.c lets something that can never run be removed only after showing three things: why it can't
run, what it was originally there for, and that removing it changes nothing a consumer can
observe. The maintainer must also agree. Traced through git history on 2026-11-30.

`TableNameConstants` and `GroupConstants` are `internal`. The tables are undocumented embedded
resources, outside the README contract. So none of these removals is visible to a consumer of
the public API. That rules out the third point everywhere below except where a row says
otherwise.

| Removed | Why it can't run | Originally for | Maintainer |
|---|---|---|---|
| `FeatArmorAdjustments` | No reader since `94451452` (2015-08-15, "Refactor alignment generator"). No table has existed under that name. | `ArmorClassGenerator`'s natural-armor and dodge bonuses from feats. The `ArmorClassModifiers` groups and feat power replaced it. | Agreed 2026-11-30 |
| `FeatInitiativeBonuses` | No reader since `186e1c8e` (2015-08-30, "Fixed initiative adjustments"). No table. | `CombatGenerator`'s initiative bonus from feats. It was replaced by the `FeatGroups` `Initiative` group and feat power. | Agreed 2026-11-30 |
| `FighterFeatLevelRequirements` | Only ever read by test mocks; the last went in `f8fa56e6` (2015-02-20). No table. | Fighter bonus-feat level gating in the old `FeatsGenerator`. Class feat data's minimum level does it now. | Agreed 2026-11-30 |
| `EquivalentFeats` | Added with no reader and no table, in `ad53f915` (2015-07-08, "More data tables"). | A planned table that was never built. | Agreed 2026-11-30 |
| `Names` | No reader since `c223df7f` (2015-07-17, "Remove names"). That commit also deleted `Names.xml`. | Looking up a feat's display name by id. | Agreed 2026-11-30 |
| `RacialFeatHitDieRequirements` | No reader since `6e37900d` (2015-05-06). No table. | Racial feat hit-die minimums. Sections 2 and 7 of the racial feat data hold them now. | Agreed 2026-11-30 |
| `CLASSFeatLevelRequirements` | No reader since `f3ed06e9` (2015-05-06). No table. | Per-class feat level requirements. The class feat data's minimum and maximum level hold them now. | Agreed 2026-11-30 |
| `LevelXAnimalTricks` | Its only reader was commented-out code, deleted in `b9acfec6` (2015-11-13). No table. | Animal companion tricks, which were never implemented. | Agreed 2026-11-30 |
| `Nature SenseSkillRankRequirements` table | Skill-rank requirement tables are read only for feats in `AdditionalFeatData`. Nature Sense has never been one: it is a druid class feat, in `DruidFeatData` since `002fea35` (2015-08-19). So the table has never been read since it was added. | Added with the additional skill-bonus feats' requirements in `913a71f1` (2015-12-04, "[GH36] Require skill for skill bonuses"). It was presumably meant to require the skill for Nature Sense too, but class feats are granted without that check. | Agreed 2026-11-30 |
| `Taken Multiple Times` entries `Attack Bonus`, `Dodge Bonus`, `Save Bonus`, `Skill Bonus` | Since `cd4a8a1b` (2017-06-08, "Feature #97 - Splitting Feats"), the group sets `Feat.CanBeTakenMultipleTimes` only for additional feats, and these four are racial and class feats. | Before #97, `FeatsGenerator` read the group for every feat when combining feats (`93b32e72`, 2015-07-19). That kept duplicate same-focus bonus feats as separate feats rather than collapsing them to the highest power. #97 replaced that read with the per-feat flag, so these entries stopped having any effect. | Agreed 2026-11-30 |
| `MagicGenerator`'s Rakshasa prepared-spell merge, and `CombineSpellLists`'s `deduplicate` flag | The Rakshasa's extra spells come from a level-7 Sorcerer, and Sorcerer isn't in the "Prepares Spells" group (Cleric, Druid, Paladin, Ranger, Wizard, Adept). So the Rakshasa's prepared list is always empty, and merging it changes nothing. | Prepared-spell merging arrived with the Rakshasa in `0cff6b48` (2017-01-24, "Feature #95 - New Base Races"). The `deduplicate` flag, and copying merged sources back to the second spell, came with `d3ac9c9b` (2024-12-19, "Bug/magic schools (#153)") and served only the non-deduplicated case. | Agreed 2026-11-30 |
| `ArmorGeneratorFactory`, `CollectionsMapperFactory`, `LeadershipGeneratorFactory`, `PercentileMapperFactory`, and `WeaponGeneratorFactory` | Their source files are explicitly excluded from compilation in the IoC test project and have no call sites. | Test-time Ninject factories for creating generators and cached collection/percentile mappers. | Agreed 2026-12-02 |
| `SkillsGeneratorTests.Setup` catch-all `SelectAllFrom` mock | `SkillsGenerator` contains no `SelectAllFrom` call, and the mock setup was the only matching use in the fixture. | Empty fallback result for selector calls; no test consumed it. Removing it changes no production or test behavior. | Agreed 2026-12-02 |
| `GroupConstants.NeedsAmmunition` | No production-code reference or corresponding data entry exists; repository history contains this declaration only, beginning in the initial snapshot. | No active original purpose can be established from the available history. | Agreed 2026-12-02 |

**The last row (agreed 2026-11-30)**: Removing the four entries keeps today's
behaviour exactly. But today's behaviour may be a regression from #97. A character with two
same-focus bonus feats from different sources keeps only the higher one. Under the 3.5 rules,
same-type bonuses don't stack, so collapsing may be correct. Either way, restoring the
pre-#97 behaviour would change what consumers see, so it is out of scope here (III.3) and would
become its own issue.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consumers generate the same characters (Priority: P1)

As a consumer, I expect characters, leadership, cohorts, and followers to be generated exactly as
before: the same races, classes, feats, skills, spells, ability adjustments, and quantities from
the same randomizers.

**Why this priority**: The change is internal. Any difference a consumer can see is a defect.

**Independent Test**: The existing integration and stress tests pass unchanged. Every value the
code read before the change is still asserted by a tables test, read through the new selection
types. Only the unread values listed under Removals are dropped.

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
- **Nested requirements**: A required feat (`Feat/Focus` today) becomes `Feat#Focus`, or `Feat#`
  with no focus, because a one-section item fails `SectionCount`. A required skill becomes
  `Skill#Focus#Ranks`, and a required class becomes `Class#Level`. Items in one section are
  joined with `|`. No table contains `@`, `#`, or `|` today.
- **Unread requirement data**: Four `Taken Multiple Times` entries (`Attack Bonus`, `Dodge
  Bonus`, `Save Bonus`, `Skill Bonus`) aren't additional feats. `Nature SenseSkillRankRequirements`
  belongs to a feat that isn't in `AdditionalFeatData`. Nothing reads either today. They go with
  the tables they live in, with the maintainer's agreement (see Removals).
- **Amounts that aren't rolled**: Adjustments are fixed integers. As a `Roll` they are non-roll
  values (`2`, `-1`), which RollGen converts directly and caches. Negative and zero values must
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
- **FR-006**: Every table MUST keep its file, name, and rows, and only the format of each entry
  may change, to the `@` form. The exception is the feat requirement side tables and groups,
  which MUST fold into the feat rows and be deleted. Every selection property MUST be mapped by
  `Map`, with none filled after parsing.
- **FR-007**: The change MUST be one pull request with one commit per model. It also has a
  commit each for `CodeCoverage.runsettings`, the dead table constants, and the 17.0.0 release
  notes. Work MUST pause after each commit for the maintainer's review.
- **FR-008**: The change MUST be released in 17.0.0, and `<PackageReleaseNotes>` MUST cover it.
- **FR-009**: `CodeCoverage.runsettings` MUST include only `DnDGen.CharacterGen.dll` and exclude
  `*.g.cs`, matching the other DnDGen libraries.
- **FR-010**: The eight table constants with no table and no reader MUST be removed, along with
  their `TableNameConstantsTests` cases.

### Key Entities: the hand-rolled models and their blast radius

Counts are from `DnDGen.CharacterGen.csproj` and the test projects on `dotnet-10`.

| # | Model today | Replacement | Tables | Source touched | Tests touched |
|---|---|---|---|---|---|
| 1 | `IAdjustmentsSelector` (name → `int`): 20 set tables (speeds, hit dice, CRs, level adjustments, size modifiers, skill points, cohort levels, …) and the formattable families `{RACE}AbilityAdjustments` (89 incl. ages), `{RACE}Ages` (71), `Level{X}{CLASS}SpellsPerDay`/`KnownSpells` (160 + 160), `Level{X}FollowerQuantities` (6), `{GENDER}Heights`/`Weights` (2 + 2). The 68 `{FEAT}*Requirements` tables fold into row 4. | `TypeAndAmountDataSelection` via `ICollectionTypeAndAmountSelector` | 507 XML | 18 files: all generators that inject it, plus `AbilityAdjustmentsSelector`, `LeadershipSelector`, `RandomizerVerifier`, `SelectorsModule` | 507 `AdjustmentsTests` fixtures; `AdjustmentsTests` base; 32 `Mock<IAdjustmentsSelector>` mocks across 16 unit test files; `AdjustmentsSelectorTests` (deleted); `LeadershipSelectorTests` |
| 2 | `RacialFeatSelection` (11 indexed `<entry>`s) + required feats + comma-split stats | `RacialFeatDataSelection` | `{RACE}FeatData` (part of 142 `FeatData`) | `FeatsSelector`, `RacialFeatsGenerator` | `RacialFeatDataTests` (all races), `FeatSelectorTests`, `RacialFeatSelectionTests`, `RacialFeatsGeneratorTests` |
| 3 | `CharacterClassFeatSelection` (10 indexed entries) | `CharacterClassFeatDataSelection` | `{CLASS}FeatData` (rest of the 142) | `FeatsSelector`, `ClassFeatsGenerator` | `CharacterClassFeatDataTests`, `CharacterClassFeatSelectionTests`, generator tests |
| 4 | `AdditionalFeatSelection` (5 entries + 4 group lookups + 3 adjustment families) | `AdditionalFeatDataSelection`, 16 sections with every requirement folded in, plus nested `RequiredClassDataSelection` | `AdditionalFeatData` rewritten. 68 `{FEAT}*Requirements` tables and 4 `FeatGroups` groups deleted | `FeatsSelector`, `AdditionalFeatsGenerator`, `TableNameConstants`, `GroupConstants` | `AdditionalFeatDataTests`, `AdditionalFeatSelectionTests`, 68 requirement table fixtures (folded into `AdditionalFeatDataTests`), `FeatGroupsTests`, `GroupConstantsTests`, generator tests |
| 5 | `RequiredFeatSelection` (`Feat/Focus` strings in `RequiredFeats`) | nested `RequiredFeatDataSelection` (`Feat#Focus`), a section of rows 2–4 | `RequiredFeats` deleted (66 keys fold into their rows) | `FeatsSelector` | `RequiredFeatsTests` (folded), `RequiredFeatSelectionTests` |
| 6 | `RequiredSkillSelection`, **public** (`Skill/Focus` keys + ranks) | removed; nested internal `RequiredSkillDataSelection` (`Skill#Focus#Ranks`), a section of row 4 | the 21 `{FEAT}SkillRankRequirements`, folded into row 4 | `FeatsSelector` | selection and requirement tests. Removing a public type is MAJOR, which 17.0.0 already is. |
| 7 | `SkillSelection` / `ISkillSelector` (4 indexed entries) | `SkillDataSelection` via `ICollectionDataSelector<T>` | `SkillData` | `SkillsGenerator`, `SelectorsModule` | `SkillDataTests`, `SkillSelectorTests` (deleted), `SkillsGeneratorTests` |

Not in scope: plain collections (groups, languages, names, `*Rolls` collections), percentile and
true-or-false tables, `TreasureLevelSelector` and `LanguageCollectionsSelector` (these already use
Infrastructure directly), and `ILeadershipSelector`'s score-banding logic, which keeps its
behaviour and only changes the selector it reads through.

## Success Criteria *(mandatory)*

- **SC-001**: No hand-rolled row parsing remains. A search for `DataIndexConstants` outside
  `Selectors/Selections`, and for `IAdjustmentsSelector`, finds nothing.
- **SC-002**: Every existing integration and stress test passes unchanged (User Story 1).
- **SC-003**: Every value the code read before the change is still asserted by a tables test
  afterwards, including the requirement values folded into the feat data tests. The only values
  dropped are the unread ones listed under Removals.
- **SC-004**: Merged line and branch coverage of `DnDGen.CharacterGen.dll` is at least its value
  before the change (II.2.c (CharacterGen)).

## Assumptions

- Infrastructure 8.0.1 (on `dotnet-10`) is the target, and it has everything this change needs.
  This change builds on the `dotnet-10` work (net10.0, GitHub Actions, icon), committed as
  `44253e96`.
- The SC-004 coverage baseline is measured with the new `CodeCoverage.runsettings`, before the
  first model's commit.
- Constant rolls cost almost nothing. RollGen converts non-roll values directly and caches
  deterministic results. CreatureGen and TreasureGen read their amounts this way. The stress
  tests' run time against `main` records the expected speed-up. It isn't a success criterion,
  because the change is made for consistency, and any speed gain is a bonus (I.2.b).
