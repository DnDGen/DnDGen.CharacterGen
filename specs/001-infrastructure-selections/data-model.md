# Data Model: Selections

All new types are `internal`, in `DnDGen.CharacterGen/Selectors/Selections`, in the namespace
`DnDGen.CharacterGen.Selectors.Selections`, with section positions in
`Tables/DataIndexConstants.cs` (R2). Existing sections keep today's `<entry>` order. New sections
are appended (R4).

Every property below is mapped by `Map`, so a row parses completely with no lookup afterwards.
Feat requirements are folded into the feat rows, as in CreatureGen's `FeatDataSelection` (R8):

- **Lists**: joined with `|` (`Delimiter`).
- **Nested items**: separated with `#` (their `Separator`).

## SkillDataSelection (replaces `SkillSelection`)

Table: `SkillData`, keyed by skill. Read with `SelectOneFrom`.

| Index | Property | Type | Default |
|---|---|---|---|
| 0 | `BaseStatName` | string | `""` |
| 1 | `SkillName` | string | `""` |
| 2 | `RandomFociQuantity` | int | 0 |
| 3 | `Focus` | string | `""` |

Keeps `IsEqualTo(Skill)` and `IsEqualTo(SkillDataSelection)`. `ISkillSelector` and `SkillSelector`
are deleted.

## RequiredFeatDataSelection (nested, replaces `RequiredFeatSelection`)

Not a table of its own: one item in a feat row's required-feats section. `Separator` is `#`.

| Index | Property | Default |
|---|---|---|
| 0 | `Feat` | `""` |
| 1 | `Focus` | `""` |

`Feat#Focus`, or `Feat#` with no focus. Items are joined with `|`. Keeps
`RequirementMet(IEnumerable<Feat>)`. It keeps a single `Focus`, not CreatureGen's `Foci` list,
because changing what a requirement means is out of scope (III.3).

## RequiredSkillDataSelection (nested, replaces the public `RequiredSkillSelection`)

One item in `AdditionalFeatDataSelection`'s required-skills section. `Separator` is `#`.

| Index | Property | Type | Default |
|---|---|---|---|
| 0 | `Skill` | string | `""` |
| 1 | `Focus` | string | `""` |
| 2 | `Ranks` | int | 0 |

`Skill#Focus#Ranks`, as in CreatureGen. Items are joined with `|`. Keeps
`RequirementMet(IEnumerable<Skill>)`. The only skill requirement with a focus today is
`Knowledge/Nature` (Nature Sense).

## RequiredClassDataSelection (nested, new)

One item in `AdditionalFeatDataSelection`'s required-classes section. `Separator` is `#`.

| Index | Property | Type | Default |
|---|---|---|---|
| 0 | `CharacterClass` | string | `""` |
| 1 | `Level` | int | 0 |

`Class#Level`, joined with `|`. It is the same nested shape as the other two, because CreatureGen
has no class requirements to copy. `AdditionalFeatDataSelection.RequiredCharacterClasses` stays a
`Dictionary<string, int>`, built from these items in `Map`.

## CharacterClassFeatDataSelection (replaces `CharacterClassFeatSelection`)

Table: `ClassFeatData`, keyed by class, domain, or school, one entry per feat (R9). Until commit
6b, the `{CLASS}FeatData` tables, one row per feat, keyed by row id.

| Index | Property | Type |
|---|---|---|
| 0 | `Feat` | string |
| 1 | `MinimumLevel` | int |
| 2 | `FocusType` | string |
| 3 | `Power` | int |
| 4 | `Frequency.Quantity` | int |
| 5 | `Frequency.TimePeriod` | string |
| 6 | `MaximumLevel` | int |
| 7 | `FrequencyQuantityAbility` | string |
| 8 | `SizeRequirement` | string |
| 9 | `AllowFocusOfAll` | bool |
| 10 | `RequiredFeats` | `RequiredFeatDataSelection` list, `""` for none |

Keeps `RequirementsMet(CharacterClass, Race, IEnumerable<Feat>)`. 18 rows have required feats
today.

## RacialFeatDataSelection (replaces `RacialFeatSelection`)

Table: `RacialFeatData`, keyed by base race, metarace, or `""` for no metarace, one entry per feat
(R9). Until commit 6b, the `{RACE}FeatData` tables (base races, metaraces, and the no-metarace
`FeatData`), one row per feat.

| Index | Property | Type |
|---|---|---|
| 0 | `Feat` | string |
| 1 | `SizeRequirement` | string |
| 2 | `MinimumHitDieRequirement` | int |
| 3 | `Power` | int |
| 4 | `FocusType` | string |
| 5 | `Frequency.Quantity` | int |
| 6 | `Frequency.TimePeriod` | string |
| 7 | `MaximumHitDieRequirement` | int |
| 8 | `MinimumAbilities` keys | comma list, `""` for none |
| 9 | `MinimumAbilities` value | int, shared by every key |
| 10 | `RandomFociQuantity` | string |
| 11 | `RequiredFeats` | `RequiredFeatDataSelection` list |

Sections 8 and 9 stay as they are, because they mean "any one of these abilities, at this value"
(`MinimumAbilityMet`), not CreatureGen's "all of these". Keeps `RequirementsMet(...)`. 16 rows have
required feats today (9 `RequiredFeats` keys; the 6 giants, Merrow, and Ogre share Medium Armor Proficiency).

## AdditionalFeatDataSelection (replaces `AdditionalFeatSelection`)

Table: `AdditionalFeatData`, one collection, `All`, with one entry per feat. 109 feats (R9).

| Index | Property | Type | Replaces |
|---|---|---|---|
| 0 | `RequiredBaseAttack` | int | |
| 1 | `FocusType` | string | |
| 2 | `Power` | int | |
| 3 | `Frequency.Quantity` | int | |
| 4 | `Frequency.TimePeriod` | string | |
| 5 | `Feat` | string | reading the collection name |
| 6 | `RequiredFeats` | `RequiredFeatDataSelection` list | `RequiredFeats` (45 feats) |
| 7 | `RequiredSkills` | `RequiredSkillDataSelection` list | 21 `{FEAT}SkillRankRequirements`, and `Has Skill Requirements` |
| 8–13 | `RequiredAbilities` | Strength, Constitution, Dexterity, Intelligence, Wisdom, Charisma: one int each, 0 for none | 20 `{FEAT}AbilityRequirements`, and `Has Ability Requirements` |
| 14 | `RequiredCharacterClasses` | `RequiredClassDataSelection` list | 27 `{FEAT}ClassRequirements`, and `Has Class Requirements` |
| 15 | `CanBeTakenMultipleTimes` | bool | `Taken Multiple Times` (8 feats) |

The abilities are six fixed sections, as in CreatureGen. Keeps `ImmutableRequirementsMet` and
`MutableRequirementsMet` unchanged.

## Adjustments (TypeAndAmountDataSelection)

The 507 remaining name-to-number tables keep their names and rows. That is 575, less the 68 feat
requirement tables folded above. Each `<entry>N</entry>` becomes `<entry>@N</entry>`. Readers
use `SelectOneFrom(...).Amount` in place of `SelectFrom(table, name)`, and `SelectAllFrom(...)`
projected to `kvp.Value.Single().Amount` in place of `SelectAllFrom(table)`.

## Removed

- **Selectors**: `IAdjustmentsSelector`, `AdjustmentsSelector`, `ISkillSelector`, `SkillSelector`,
  `IFeatsSelector`, `FeatsSelector`.
- **Selections**: the four `*FeatSelection` classes and `RequiredSkillSelection`.
- **Tables**: `RequiredFeats`, and the 68 `{FEAT}ClassRequirements`, `{FEAT}AbilityRequirements`,
  and `{FEAT}SkillRankRequirements` tables. The 46 `{CLASS}FeatData` and 95 `{RACE}FeatData`
  tables, merged into `ClassFeatData` and `RacialFeatData`.
- **Feat groups**: `Has Class Requirements`, `Has Skill Requirements`, `Has Ability Requirements`,
  and `Taken Multiple Times`, with their `GroupConstants`.
- **Table name constants**: their `TableNameConstants`, and the eight dead ones.

`IFeatsSelector` and `FeatsSelector` are deleted at commit 6b. With one table per kind, each read
is a single `SelectFrom(Config.Name, table, key)`, so the three feat generators take the data
selectors directly (R9).
`IAbilityAdjustmentsSelector` stays, because it combines three tables.
