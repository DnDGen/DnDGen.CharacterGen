# Research: Read Tables Through Infrastructure's Data and Type-and-Amount Selectors

## R1: What Infrastructure 8.0.1 provides

- **Decision**: Use `DataSelection<T>`, `ICollectionDataSelector<T>`, `TypeAndAmountDataSelection`,
  `ICollectionTypeAndAmountSelector`, `DataHelper`, and `BindDataSelection<T>()` as they are.
- **Findings**:
  - `DataSelection<T>` needs `MapTo`, `MapFrom`, `SectionCount`, and a parameterless constructor.
    `Separator` defaults to `@`.
  - `ICollectionDataSelector<T>` offers `SelectFrom` (`IEnumerable<T>`), `SelectOneFrom`
    (`Single()`), `SelectAllFrom` (`Dictionary<string, IEnumerable<T>>`), `IsCollection`, and
    `SelectRandomFrom`. `ICollectionTypeAndAmountSelector` offers the same, typed to
    `TypeAndAmountDataSelection`, and rolls `Roll` into `AmountAsDouble` on every read.
  - `DataHelper.Parse` throws `ArgumentException` on a wrong section count. That's what makes a
    bare `2` unreadable as a type-and-amount entry.
  - Infrastructure's own `SelectorsModule` binds the type-and-amount selectors. A consumer calls
    `Kernel.BindDataSelection<X>()` once per custom selection.
- **Alternatives**: None. Issue #161 asks for exactly these types.

## R2: How TreasureGen and CreatureGen use them (I.1)

- **Decision**: Follow CreatureGen's shapes, because it is the closest relative: feats, skills, and
  adjustments.
- **Findings** (CreatureGen `db4585a`, TreasureGen `67eb7296`):
  - Selections are `internal class XDataSelection : DataSelection<XDataSelection>`, in
    `Selectors/Selections`. Each has a constructor that defaults strings to empty, two
    `public static Map` overloads, and section positions from `Tables/DataIndexConstants.cs`
    (`BonusDataSelection.cs`).
  - Requirement logic lives on the selection (`FeatDataSelection.ImmutableRequirementsMet`,
    `MutableRequirementsMet`, `RequiredFeatDataSelection.RequirementMet`).
  - Composite selectors stay where they still add something (CreatureGen's `FeatsSelector`,
    `AttackSelector`). Wrappers that only parsed rows are deleted.
  - Unit tests have one `XDataSelectionTests` per selection: defaults, `SectionCountIsN`, and
    `Map` both ways by `DataIndexConstants`. Generator tests return selections from Moq setups,
    such as `new TypeAndAmountDataSelection { AmountAsDouble = 42 }`.
  - Tables tests build expected entries with `DataHelper.Parse(new XDataSelection { ... })`.
    CreatureGen kept an `AdjustmentsTests` base whose `AssertAdjustment(name, value)` asserts
    `DataHelper.Parse(new TypeAndAmountDataSelection { Type = "", Roll = value })`.
  - The IoC tests call `AssertNotSingleton<ICollectionDataSelector<X>>()` per selection.
- **Alternatives**: TreasureGen's pattern is the same apart from its domain. Nothing differs that
  matters here.

## R3: Adjustments as empty-type type-and-amount rows

- **Decision**: Every `IAdjustmentsSelector` table becomes `<entry>@N</entry>`, read through
  `ICollectionTypeAndAmountSelector`. `IAdjustmentsSelector` and `AdjustmentsSelector` are
  deleted.
- **Rationale**: This is CreatureGen's `SizeModifiers` (`@-8`) and `AdjustmentsTests` exactly. It
  leaves one way to read a number from a table (I.2.c). A type that's readable but ignored was
  rejected: nothing would check it, so it could drift from the truth without any test failing.
- **Findings**:
  - All 575 adjustment tables hold exactly one integer per row: 3,984 entries, checked by script.
    After R8 folds the 68 feat requirement tables, 507 remain.
  - No table in the assembly contains `@`, so neither this rewrite nor the data rows can collide
    with existing content.
  - The 575 `AdjustmentsTests` fixtures all assert through the base's `Adjustment(name, int)`,
    some through a one-line `int`-keyed overload. Others assert only `CollectionNames` (the
    empty Paladin and Ranger spell tables). No fixture reads raw entries. Only the base changes.
- **Alternatives**:
  - Keep `IAdjustmentsSelector` until the CreatureGen move. Rejected by the maintainer: it leaves
    two patterns.
  - Reimplement `AdjustmentsSelector` over the type-and-amount selector. Rejected: it's a wrapper
    that only parses.
- **Performance**: Each read rolls `Roll` through RollGen, but RollGen doesn't evaluate a number
  as a roll. It converts a non-roll value such as `2` or `-1` directly, and caches every
  deterministic value it evaluates. After the first read, a constant amount comes from memory.
  This is why TreasureGen and CreatureGen take this path, and the change is expected to make
  generation faster, not slower:
  - Rows are parsed once, by Infrastructure.
  - Feat rows no longer need follow-up lookups (R8).
  - The stress tests' iterations per second on the branch are compared against `main`'s to record the gain
    (quickstart Q5).

## R4: Data rows keep their tables (Clarifications Q1)

- **Decision**: Join each collection's existing `<entry>` elements, in their current order, with
  `@` into one `<entry>`. Section indices stay the current `DataIndexConstants` values, so the
  join order is the existing order.
- **Findings**:
  - `{RACE}FeatData` covers 71 base races, 15 metaraces, and the no-metarace `FeatData`.
    `{CLASS}FeatData` covers classes, domains, and schools: 48 test files. Each collection is one
    feat row keyed by an id.
  - `AdditionalFeatData` has one table, keyed by feat name. `SkillData` has one table, keyed by
    skill.
  - Each family's tables tests funnel through one base method (`RacialFeatData(...)`,
    `CharacterClassFeatData(...)`, `AdditionalFeatData(...)`, `Data(...)`), so only the bases
    change.
  - `RacialFeatData`'s required-stat section is a comma list. It stays one section with commas
    inside, as CreatureGen's nested lists do.
  - Feat requirements are the exception: they fold into the feat rows (R8).
- **Revised (2026-12-01)**: the feat data tables are consolidated after all (R9).

## R5: `RequiredSkillSelection`

- **Decision**: Replace it with an internal nested `RequiredSkillDataSelection`
  (`Skill#Focus#Ranks`), folded into `AdditionalFeatData` (R8), as in CreatureGen. Its
  `RequirementMet` moves with it.
- **Rationale**: It appears in no public signature or README, and 17.0.0 is already MAJOR
  (Clarifications Q3).

## R8: Feat requirements fold into the feat rows

- **Decision**: Every feat requirement becomes a section of the row it constrains, mapped by `Map`,
  as in CreatureGen's `FeatDataSelection`:
  - required feats on all three feat rows;
  - required skills, abilities, classes, and taken-multiple-times on `AdditionalFeatData`.

  Nested items use `#` and lists use `|`. The requirement side tables and the feat groups that
  index them are deleted. `AdditionalFeatData` gains a `Feat` section, so the name comes from
  parsing, not from the collection name (the maintainer's call, 2026-11-30).
- **Rationale**:
  - A selection that parses completely needs no follow-up lookups. Today `FeatsSelector` reads
    `RequiredFeats` for every feat row, and for each additional feat it reads four feat groups and
    up to three tables.
  - This is CreatureGen's shape (I.1), which also eases the later move to consume CreatureGen.
  - It is less work than rewriting the 68 requirement tables to `@N`, and those tables and their
    tests would otherwise survive.
  - This is the one exception to keeping tables as they are (Clarifications Q1), and the
    maintainer asked for it.
- **Findings**:
  - `RequiredFeats` has 66 keys: 18 class feat keys, 9 racial feat keys, and 45 additional feats (some
    keys appear in more than one). 20 entries have a focus, and 6 feats need more than one feat.
  - The 68 per-feat tables are indexed by `FeatGroups` groups of matching size: `Has Class
    Requirements` 27, `Has Skill Requirements` 21, `Has Ability Requirements` 20. `FeatsSelector`
    is the only source reader of these, of `Taken Multiple Times`, and of `RequiredFeats`.
  - Ability requirements use only Strength, Dexterity, Intelligence, and Wisdom. They become
    CreatureGen's six fixed sections.
  - Class requirements (class → minimum level) have no CreatureGen precedent. They use the same
    nested shape as skills: `Class#Level`.
  - Two leftovers are unread today:
    - `Taken Multiple Times` includes `Attack Bonus`, `Dodge Bonus`, `Save Bonus`, and `Skill
      Bonus`. None is an additional feat, and the group is read only for additional feats.
    - `Nature SenseSkillRankRequirements` belongs to a feat that isn't in `AdditionalFeatData`.

    Both are dropped with the groups and tables they live in, with this evidence (II.2.c).
  - Racial ability minimums stay as they are: a comma list and one value meaning "any one of",
    which is not CreatureGen's "all of".
- **Alternatives**:
  - Keep the side tables, reformatted. Rejected by the maintainer: properties filled after parsing
    mean the selection doesn't stand on its own.
  - Give `RequiredFeatDataSelection` CreatureGen's `Foci` list. Rejected: it changes what a
    requirement means (III.3).

## R9: Feat data tables are consolidated (Clarifications, 2026-12-01)

- **Decision**: One `ClassFeatData` table keyed by class, domain, or school, and one
  `RacialFeatData` table keyed by race, each collection holding one `@` entry per feat.
  `AdditionalFeatData` is one collection, `All`. Each generator reads with
  `SelectFrom(Config.Name, table, key)`, and `FeatsSelector` is deleted.
- **Findings**:
  - Row keys existed only so `RequiredFeats` could look up a row's requirements. Commits 4–6 fold
    those in, so nothing reads a row key.
  - CreatureGen's `SpecialQualityData` uses this shape: keyed by creature, one entry per feat.
    Its `FeatData` is keyed by feat, because its `FeatFocusGenerator` reads one feat at a time.
    CharacterGen never reads one additional feat: both reads in `AdditionalFeatsGenerator` load
    all 109 and filter by name.
  - Racial rows: 1,092 rows, 493 distinct (Darkvision 60' alone appears 46 times). Class rows: 328
    rows, 261 distinct. Consolidation doesn't deduplicate rows, but it removes 139 table files,
    their `EmbeddedResource` entries, and the formatted table names.
  - The no-metarace table is `FeatData`, because `RaceConstants.Metaraces.None` is `""`. Its
    collection in `RacialFeatData` has an empty name, which commit 6b confirms Infrastructure
    reads, or keys differently if it doesn't.
  - Tables tests can no longer assert one row per key. One fixture per table
    (`ClassFeatDataTests`, `RacialFeatDataTests`) holds every row's `TestCase`, with the collection
    as its first argument: a new class or race is new cases, not a new fixture class.
  - Revised in review, as CreatureGen's `AdvancementsTests` and `SpecialQualityDataTests` do: a
    `[OneTimeSetUp]` builds a dictionary of each collection's expected selections, each `TestCase`
    is a key, and the test asserts the whole collection with `AssertCollection`. A count and
    per-row cases could drift apart (a row added and the count raised, with no case for the row);
    the dictionary can't. `CollectionNames` asserts the table's keys are the dictionary's. The
    cross tests fold in: the group-based checks (all classes, base races, and metaraces) stay,
    and the hard-coded domain, school, and species lists are covered by `CollectionNames`.
    Order-dependency tests (Ghost, Ranger) assert entry order.
  - Merging found five rows whose values no fixture ever asserted: each was listed in its
    fixture's `CollectionNames` but had no data case. Monk's Shuriken proficiency, Dire Wereboar's
    Listen and Spot skill bonuses and Scent, and Vampire's Spot skill bonus. The merged fixtures
    assert them, with the tables' current values.
- **Alternative rejected**: a `FeatCollection` table listing each class's or race's feats, with
  deduplicated rows in shared data tables. It adds a lookup layer and a row id scheme, and its
  main gain, racial deduplication, is in the tables most likely to go when CharacterGen consumes
  CreatureGen.

## R10: Adjustment families become typed tables (Clarifications, 2026-12-02)

- **Decision**: Commit 7 converts the 16 single `Set.Adjustments` tables to `@N`. Commit 7b turns
  each of the 7 formattable families (490 tables) into one table keyed by the formattable part,
  with the old collection name as `TypeAndAmountDataSelection.Type`, and converts `CohortLevels`.
- **Findings** (one integer per entry throughout):

  | Family | Tables | Formattable part | Collections | Entry |
  |---|---|---|---|---|
  | `{0}AbilityAdjustments` (race and age share the format) | 89 | 85 races (`""` for no metarace), 4 ages | the 6 abilities | −6 to 28 |
  | `{0}Heights` | 2 | Male, Female | 71 base races | inches |
  | `{0}Weights` | 2 | Male, Female | 71 base races | pounds |
  | `Level{0}{1}SpellsPerDay` | 160 | level 1–20, 8 casting classes | spell levels `"0"`–`"9"` (6 tables empty) | 0–6 |
  | `Level{0}{1}KnownSpells` | 160 | as above | as above (6 empty) | 0–9 |
  | `Level{0}FollowerQuantities` | 6 | follower level 1–6 | leadership scores `"1"`–`"25"` | 0–135 |
  | `{0}Ages` | 71 | base race | the 4 age categories | years |

  - Heights and weights are keyed by gender today; the natural key is the race, typed by gender.
  - The spell tables have two formattable parts (level and class); 7b settles the key.
- **7b shapes (decided 2026-12-02, T107)**: the key replaces the formattable part, and the old
  collection name becomes `Type`.

  | Table | Key | Entries | Replaces |
  |---|---|---|---|
  | `AbilityAdjustments` | race (85, `""` for no metarace) and age category (4) | `Strength@2` … | 89 `{RACE}`/`{AGE}AbilityAdjustments` |
  | `Heights`, `Weights` | base race (71) | `Male@n`, `Female@n` | the 4 gendered tables (CreatureGen's shape) |
  | `SpellsPerDay`, `KnownSpells` | `"{Class}:{Level}"` (CreatureGen's key) | spell level `0@3` … | 320 `Level{X}{CLASS}…` tables |
  | `Followers` | leadership score `"1"`–`"25"` | `Cohort@n`, follower levels `1@n`–`6@n` | 6 `Level{X}FollowerQuantities` and `CohortLevels` |
  | `Ages` | base race (71) | `Adulthood@15` … | 71 `{RACE}Ages` |

  - Race and age ability adjustments share one table, as their files share one name format
    today; their keys never collide.
  - `Followers` is keyed by score, so `LeadershipSelector` reads one collection per score instead
    of six tables, and `CohortLevels` (the same 25 scores, the same banding) joins as `Cohort`.
  - CreatureGen also folds height and weight rolls into `Heights` and `Weights`;
    CharacterGen keeps `HeightRolls` and `WeightRolls` separate for now (T106).
- **Why split by table, not by step**: converting all 507 to `@N` and then merging the 490 would
  rewrite those tables, their readers, and their fixtures twice.

## R6: Commit order (Clarifications Q2)

- **Decision**: Smallest first, adjustments last. Each commit is green and is reviewed before the
  next. See plan.md for the list.
- **Rationale**:
  - `SkillData` sets the patterns: the folder, `BindDataSelection`, the IoC test, the
    `DataHelper` tables base. The feat commits reuse them.
  - `RequiredFeats` stays readable until commit 6. Class and racial rows stop reading it in
    commits 4 and 5, and commit 6 deletes it once additional feats are folded too.
  - The 68 requirement tables leave with commit 6. The adjustments commit then swaps every
    remaining reader at once, so no table is ever read two ways.

## R7: Coverage baseline

- **Decision**: Measure merged line and branch coverage of `DnDGen.CharacterGen.dll` with the new
  `CodeCoverage.runsettings` after commit 1, and record it in tasks.md. Every later commit is
  checked against that figure (II.2.c (CharacterGen)).
