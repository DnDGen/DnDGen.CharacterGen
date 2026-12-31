# CharacterGen

Generates a random, equipped character for Dungeons and Dragons 3.5

[![Build Status](https://github.com/DnDGen/DnDGen.CharacterGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.CharacterGen/actions/workflows/release.yml?query=branch%3Amain) [![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)](https://suno.com/s/O6DdI9XM2aseiaaO)

## Installing CharacterGen

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.CharacterGen). It targets .NET 10.

    dotnet add package DnDGen.CharacterGen

## Getting the Generators

You can obtain generators via the Ninject module. Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build these generators manually. **Note**: This will also load the dependencies of CharacterGen, including TreasureGen, RollGen, and Infrastructure.

```C#
var kernel = new StandardKernel();
CharacterGenModuleLoader.LoadModules(kernel);

var characterGenerator = kernel.Get<ICharacterGenerator>();
var leadershipGenerator = kernel.Get<ILeadershipGenerator>();
var randomizerVerifier = kernel.Get<IRandomizerVerifier>();
```

Your particular syntax for how the Ninject injection should work will depend on your project (class library, web site, etc.)

## Use

### Generating a character

To generate a character, pass the randomizers that you wish to use to the `CharacterGenerator`. There is a randomizer for each choice that makes up a character: alignment, class, level, base race, metarace, and ability scores.

```C#
var character = characterGenerator.GenerateWith(
    kernel.Get<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
    kernel.Get<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyPlayer),
    kernel.Get<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta),
    kernel.Get<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default));

var summary = character.Summary;
var armorClass = character.Combat.ArmorClass.Full;
```

The `Summary` reads like "Chaotic Good Female High Elf Level 17 Rogue".

### Getting the randomizers

A general randomizer picks from a group of possibilities, such as any lawful alignment or any arcane spellcaster. Inject a named instance of the randomizer, using the name from the type constants class (`AlignmentRandomizerTypeConstants`, `ClassNameRandomizerTypeConstants`, `LevelRandomizerTypeConstants`, `RaceRandomizerTypeConstants.BaseRace`, `RaceRandomizerTypeConstants.Metarace`, and `AbilitiesRandomizerTypeConstants`):

```C#
var lawfulRandomizer = kernel.Get<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Lawful);
var wizardRandomizer = kernel.Get<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.ArcaneSpellcaster);
var aquaticRandomizer = kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AquaticBase);
```

### Setting a choice

If you want to set a choice yourself, instead of leaving it to chance, inject an instance of the set randomizer interface (such as `ISetClassNameRandomizer`) and give it your choice. The other randomizers can stay general.

```C#
var setClass = kernel.Get<ISetClassNameRandomizer>();
setClass.SetClassName = CharacterClassConstants.Fighter;

var setLevel = kernel.Get<ISetLevelRandomizer>();
setLevel.SetLevel = 5;

var setRace = kernel.Get<ISetBaseRaceRandomizer>();
setRace.SetBaseRace = RaceConstants.BaseRaces.HillDwarf;

var setAlignment = kernel.Get<ISetAlignmentRandomizer>();
setAlignment.SetAlignment = new Alignment(AlignmentConstants.LawfulGood);

var fighter = characterGenerator.GenerateWith(
    setAlignment,
    setClass,
    setLevel,
    setRace,
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta),
    kernel.Get<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Heroic));
```

Setting every choice doesn't make the character the same each time. Gender, skill ranks, additional feats, hit points, equipment, spells, an animal companion or familiar, a specialist's schools and prohibited schools, a cleric's domains, and the interesting trait are still rolled for every character.

A set choice that doesn't work with the others (a lawful paladin who is chaotic evil) is an incompatible combination, which is explained under Checking compatibility below.

### Ability scores

The ability randomizers decide how the six ability scores are rolled, from `Poor` and `Average` up to `Heroic`. The default is Best of four. To choose the scores yourself, set them on the `ISetAbilitiesRandomizer`. Racial and age adjustments are applied to the scores you set, unless you turn them off with `AllowAdjustments`.

```C#
var setAbilities = kernel.Get<ISetAbilitiesRandomizer>();
setAbilities.SetStrength = 18;
setAbilities.SetDexterity = 14;
setAbilities.SetConstitution = 16;
setAbilities.SetIntelligence = 8;
setAbilities.SetWisdom = 12;
setAbilities.SetCharisma = 10;
setAbilities.AllowAdjustments = false;

var strongCharacter = characterGenerator.GenerateWith(
    kernel.Get<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
    kernel.Get<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.PhysicalCombat),
    kernel.Get<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.StandardBase),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta),
    setAbilities);

var strength = strongCharacter.Abilities[AbilityConstants.Strength].Value;
```

Undead characters, and mummies, have no Constitution score, so their abilities don't include it.

### Metaraces

The metarace randomizers choose from a group of metaraces: `GeneticMeta`, `LycanthropeMeta`, `UndeadMeta`, or `AnyMeta`. Most characters have no metarace, so each of these randomizers will often pick none. To make sure that a character has one, set `ForceMetarace` on the randomizer, which is an `IForcableMetaraceRandomizer`. To pick the metarace yourself, use the `ISetMetaraceRandomizer`.

```C#
var vampireRandomizer = kernel.Get<ISetMetaraceRandomizer>();
vampireRandomizer.SetMetarace = RaceConstants.Metaraces.Vampire;

var undeadRandomizer = kernel.Get<IForcableMetaraceRandomizer>(RaceRandomizerTypeConstants.Metarace.UndeadMeta);
undeadRandomizer.ForceMetarace = true;
```

### Prototypes

The alignment, class, and race are chosen first, and everything else is built from them. If you only need these three, ask for a prototype instead of generating the whole character.

```C#
var prototype = characterGenerator.GeneratePrototypeWith(
    kernel.Get<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
    kernel.Get<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyPlayer),
    kernel.Get<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta));

var prototypeSummary = prototype.Race.Summary;
```

### Leadership

A character with the Leadership feat (`character.IsLeader`) can have a cohort and followers. Use the `LeadershipGenerator`, passing in the leader's level and Charisma bonus, and the leader's animal companion if there is one (an empty animal means none).

```C#
var leadership = leadershipGenerator.GenerateLeadership(6, 3, RaceConstants.BaseRaces.Animals.Pseudodragon);
var cohort = leadershipGenerator.GenerateCohort(leadership.CohortScore, character.Class.Level, character.Alignment.Full, character.Class.Name);
var follower = leadershipGenerator.GenerateFollower(1, character.Alignment.Full, character.Class.Name);
```

The leadership describes how many followers of each level the leader attracts, in `FollowerQuantities`.

### Checking compatibility

Not every combination of randomizers can make a character: a paladin can't be evil, for example. If you generate a character with randomizers that have no valid result, an `IncompatibleRandomizersException` is thrown. Ask the `RandomizerVerifier` first if you want to know whether a combination is valid. Class levels above 20 are not valid, since epic characters are not supported.

```C#
var evilRandomizer = kernel.Get<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Evil);
var paladinRandomizer = kernel.Get<ISetClassNameRandomizer>();
paladinRandomizer.SetClassName = CharacterClassConstants.Paladin;

var compatible = randomizerVerifier.VerifyCompatibility(
    evilRandomizer,
    paladinRandomizer,
    kernel.Get<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase),
    kernel.Get<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta));
```

The verifier can also narrow things down. For example, `FilterAlignments` returns only the alignments that can work with the other randomizers, and `FilterCharacterClasses` and `FilterRaces` do the same for classes and races.

## Reference

Members are written as signatures, with types, parameter names, and defaults. Properties with no setter are calculated from the others.

### Generating

#### ICharacterGenerator

Generates characters. Throws an `IncompatibleRandomizersException` when the randomizers can't produce a valid character.

| Method | Returns |
| --- | --- |
| `GenerateWith(IAlignmentRandomizer alignmentRandomizer, IClassNameRandomizer classNameRandomizer, ILevelRandomizer levelRandomizer, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer, IAbilitiesRandomizer statsRandomizer)` | A complete `Character`, with the choices made by the randomizers |
| `GeneratePrototypeWith(IAlignmentRandomizer alignmentRandomizer, IClassNameRandomizer classNameRandomizer, ILevelRandomizer levelRandomizer, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | Only the alignment, class, and race, as a `CharacterPrototype` |

#### ILeadershipGenerator

Generates the followers of a character with the Leadership feat.

| Method | Returns |
| --- | --- |
| `GenerateLeadership(int level, int charismaBonus, string leaderAnimal)` | The `Leadership` of a leader of that level and Charisma bonus. The leader animal is a base race from `RaceConstants.BaseRaces.Animals`, or empty for none |
| `GenerateCohort(int cohortScore, int leaderLevel, string leaderAlignment, string leaderClassName)` | A cohort, as a `Character`, of the leader's alignment and class, from the leader's `CohortScore` |
| `GenerateFollower(int level, string leaderAlignment, string leaderClassName)` | A follower, as a `Character`, of the leader's alignment and class, of the given level |

#### IRandomizerVerifier

Checks whether a combination of randomizers can make a valid character. The `Verify` methods answer with a yes or no, and the `Filter` methods return the choices that can still work.

| Method | Returns |
| --- | --- |
| `VerifyCompatibility(IAlignmentRandomizer alignmentRandomizer, IClassNameRandomizer classNameRandomizer, ILevelRandomizer levelRandomizer, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | Whether a character can be generated with these randomizers |
| `VerifyAlignmentCompatibility(Alignment alignment, IClassNameRandomizer classNameRandomizer, ILevelRandomizer levelRandomizer, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | Whether a character can be generated with this alignment and these randomizers |
| `FilterAlignments(IEnumerable<Alignment> alignments, IClassNameRandomizer classNameRandomizer, ILevelRandomizer levelRandomizer, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | The alignments that can be used with these randomizers |
| `VerifyCharacterClassCompatibility(Alignment alignment, CharacterClassPrototype characterClass, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | Whether a character can be generated with this alignment and class, and these race randomizers |
| `FilterCharacterClasses(IEnumerable<CharacterClassPrototype> characterClasses, Alignment alignment, RaceRandomizer baseRaceRandomizer, RaceRandomizer metaraceRandomizer)` | The classes that can be used with this alignment and these race randomizers |
| `VerifyRaceCompatibility(Alignment alignment, CharacterClassPrototype characterClass, RacePrototype race)` | Whether a character can have this race with this alignment and class |
| `FilterRaces(IEnumerable<RacePrototype> races, Alignment alignment, CharacterClassPrototype characterClass)` | The races that can be used with this alignment and class |

#### CharacterGenModuleLoader

Loads CharacterGen, and its dependencies, into a Ninject kernel.

| Constructor |
| --- |
| `CharacterGenModuleLoader()` |

| Method | Returns |
| --- | --- |
| `LoadModules(IKernel kernel)` | Nothing; the generators and randomizers can then be taken from the kernel |

#### IncompatibleRandomizersException

Thrown when the randomizers don't have a result that works together, such as an evil paladin.

| Constructor |
| --- |
| `IncompatibleRandomizersException()` |

### Randomizers

Every randomizer has a `Randomize` method that makes the choice, and a method that lists every choice it could make. The general randomizers are injected by name, as shown under Getting the randomizers. The set randomizers are injected by their interface.

#### IAlignmentRandomizer

| Method | Returns |
| --- | --- |
| `Randomize()` | An alignment |
| `GetAllPossibleResults()` | Every alignment that this randomizer could return |

#### ISetAlignmentRandomizer

An `IAlignmentRandomizer` that always returns the alignment you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetAlignment` | `Alignment` | The alignment to return |

#### IClassNameRandomizer

| Method | Returns |
| --- | --- |
| `Randomize(Alignment alignment)` | The name of a class that the alignment can have, from `CharacterClassConstants` |
| `GetAllPossibleResults(Alignment alignment)` | Every class name that this randomizer could return for the alignment |

#### ISetClassNameRandomizer

An `IClassNameRandomizer` that always returns the class you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetClassName` | `string` | The class name to return, from `CharacterClassConstants` |

#### ILevelRandomizer

| Method | Returns |
| --- | --- |
| `Randomize()` | A level |
| `GetAllPossibleResults()` | Every level that this randomizer could return |

#### ISetLevelRandomizer

An `ILevelRandomizer` that always returns the level you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetLevel` | `int` | The level to return |

#### RaceRandomizer

Chooses a base race or a metarace. The base race and metarace randomizers are both `RaceRandomizer`s, so make sure to pass them to the generator in the right order.

| Method | Returns |
| --- | --- |
| `Randomize(Alignment alignment, CharacterClassPrototype characterClass)` | The name of a race that the alignment and class can have, from `RaceConstants.BaseRaces` or `RaceConstants.Metaraces` |
| `GetAllPossible(Alignment alignment, CharacterClassPrototype characterClass)` | Every race name that this randomizer could return for the alignment and class |

#### ISetBaseRaceRandomizer

A `RaceRandomizer` that always returns the base race you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetBaseRace` | `string` | The base race to return, from `RaceConstants.BaseRaces` |

#### ISetMetaraceRandomizer

A `RaceRandomizer` that always returns the metarace you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetMetarace` | `string` | The metarace to return, from `RaceConstants.Metaraces` |

#### IForcableMetaraceRandomizer

A `RaceRandomizer` for the metarace randomizers that can choose no metarace, which is most of them.

| Property | Type | Description |
| --- | --- | --- |
| `ForceMetarace` | `bool` | Whether the randomizer must pick a metarace, and can't pick none |

#### IAbilitiesRandomizer

| Method | Returns |
| --- | --- |
| `Randomize()` | The six abilities, by name, from `AbilityConstants` |

#### ISetAbilitiesRandomizer

An `IAbilitiesRandomizer` that always returns the scores you set.

| Property | Type | Description |
| --- | --- | --- |
| `SetStrength` | `int` | The Strength score |
| `SetDexterity` | `int` | The Dexterity score |
| `SetConstitution` | `int` | The Constitution score |
| `SetIntelligence` | `int` | The Intelligence score |
| `SetWisdom` | `int` | The Wisdom score |
| `SetCharisma` | `int` | The Charisma score |
| `AllowAdjustments` | `bool` | Whether racial and age adjustments are applied to the scores you set. True by default |

### Characters

#### Character

A complete character.

| Constructor |
| --- |
| `Character()` |

| Property | Type | Description |
| --- | --- | --- |
| `Alignment` | `Alignment` | The character's alignment |
| `Class` | `CharacterClass` | The character's class |
| `Race` | `Race` | The character's race |
| `InterestingTrait` | `string` | A trait that makes the character memorable |
| `Combat` | `Combat` | Armor class, saving throws, hit points, attack bonuses, and initiative |
| `Skills` | `IEnumerable<Skill>` | The character's skills |
| `Languages` | `IEnumerable<string>` | The languages the character speaks, from `LanguageConstants` |
| `Feats` | `FeatCollections` | The character's feats |
| `Abilities` | `Dictionary<string, Ability>` | The ability scores, by ability name from `AbilityConstants` |
| `Equipment` | `Equipment` | What the character carries |
| `Magic` | `Magic` | The character's animal companion and spells |
| `IsLeader` | `bool` | Whether the character has the Leadership feat (read only) |
| `Summary` | `string` | The alignment, race, and class in a sentence, such as "Lawful Good Male Hill Dwarf Level 5 Fighter". Empty for a character of level 0 (read only) |
| `ChallengeRating` | `double` | The challenge rating of the race and class together, rounded down once it is above 1 (read only) |

#### CharacterPrototype

A character's alignment, class, and race, before anything else is made.

| Constructor |
| --- |
| `CharacterPrototype()` |

| Property | Type | Description |
| --- | --- | --- |
| `Alignment` | `Alignment` | The alignment |
| `CharacterClass` | `CharacterClassPrototype` | The class and level |
| `Race` | `RacePrototype` | The base race and metarace |

#### Alignment

| Constructor |
| --- |
| `Alignment()` |
| `Alignment(string alignment)` |

| Property | Type | Description |
| --- | --- | --- |
| `Lawfulness` | `string` | Lawful, Neutral, or Chaotic, from `AlignmentConstants` |
| `Goodness` | `string` | Good, Neutral, or Evil, from `AlignmentConstants` |
| `Full` | `string` | Both written out, such as "Lawful Good" or "True Neutral". Constructing an alignment from a full alignment sets the other two (read only) |

#### CharacterClass

| Constructor |
| --- |
| `CharacterClass()` |

| Property | Type | Description |
| --- | --- | --- |
| `Level` | `int` | The class level |
| `LevelAdjustment` | `int` | The levels that the race adds to the character's effective level |
| `IsNPC` | `bool` | Whether the class is an NPC class, such as Commoner or Expert |
| `EffectiveCharacterLevel` | `int` | The class level plus the level adjustment and the racial Hit Dice |
| `ExperiencePoints` | `int` | The experience points earned, somewhere from the start of the effective character level up to just short of the next |
| `NextLevelExperiencePoints` | `int` | The experience points at which the next level is gained (read only) |
| `Name` | `string` | The class, from `CharacterClassConstants` |
| `SpecialistFields` | `IEnumerable<string>` | The schools of a specialist wizard, or the domains of a cleric |
| `ProhibitedFields` | `IEnumerable<string>` | The schools a specialist wizard can't cast |
| `Summary` | `string` | The level and class, such as "Level 5 Fighter" (read only) |

| Method | Returns | Description |
| --- | --- | --- |
| `GetMinimumExperiencePoints(int effectiveCharacterLevel)` | `int` | The experience points at which that effective character level is gained (static) |

#### CharacterClassPrototype

| Constructor |
| --- |
| `CharacterClassPrototype()` |

| Property | Type | Description |
| --- | --- | --- |
| `Level` | `int` | The class level |
| `Name` | `string` | The class, from `CharacterClassConstants` |
| `IsNPC` | `bool` | Whether the class is an NPC class |
| `Summary` | `string` | The level and class, such as "Level 5 Fighter" (read only) |

#### Race

| Constructor |
| --- |
| `Race()` |

| Property | Type | Description |
| --- | --- | --- |
| `BaseRace` | `string` | From `RaceConstants.BaseRaces` |
| `Metarace` | `string` | From `RaceConstants.Metaraces`. Empty if there is none |
| `MetaraceSpecies` | `string` | The species of a half-dragon, from `RaceConstants.Metaraces.Species` |
| `IsMale` | `bool` | Whether the character is male |
| `HasWings` | `bool` | Whether the character has wings |
| `Size` | `string` | From `RaceConstants.Sizes` |
| `RacialHitDice` | `int` | The Hit Dice of a monster base race. 0 for other races |
| `ChallengeRating` | `int` | The challenge rating of the race alone |
| `PCChallengeRatingAdjustment` | `int` | What the race adds to the challenge rating of a player class |
| `NPCChallengeRatingAdjustment` | `int` | What the race adds to the challenge rating of an NPC class |
| `Age` | `Measurement` | In years |
| `MaximumAge` | `Measurement` | In years. `RaceConstants.Ages.Ageless` for a race that doesn't die of old age |
| `Height` | `Measurement` | In inches |
| `Weight` | `Measurement` | In pounds |
| `LandSpeed` | `Measurement` | In feet per round |
| `AerialSpeed` | `Measurement` | In feet per round. Zero if the race can't fly |
| `SwimSpeed` | `Measurement` | In feet per round. Zero if the race can't swim |
| `Gender` | `string` | Male or Female (read only) |
| `Summary` | `string` | The gender, metarace, and base race, such as "Female Vampire Human" (read only) |

#### RacePrototype

| Constructor |
| --- |
| `RacePrototype()` |

| Property | Type | Description |
| --- | --- | --- |
| `BaseRace` | `string` | From `RaceConstants.BaseRaces` |
| `Metarace` | `string` | From `RaceConstants.Metaraces`. Empty if there is none |
| `Summary` | `string` | The metarace and base race (read only) |

#### Measurement

| Constructor |
| --- |
| `Measurement(string unit)` |

| Property | Type | Description |
| --- | --- | --- |
| `Unit` | `string` | What is measured in, such as "Years". Set by the constructor |
| `Value` | `int` | The measurement |
| `Description` | `string` | A word for the measurement, such as the age category |

### Abilities and combat

#### Ability

| Constructor |
| --- |
| `Ability(string name)` |

| Property | Type | Description |
| --- | --- | --- |
| `Name` | `string` | From `AbilityConstants`. Set by the constructor |
| `Value` | `int` | The score |
| `Bonus` | `int` | The modifier that the score gives (read only) |

#### Combat

| Constructor |
| --- |
| `Combat()` |

| Property | Type | Description |
| --- | --- | --- |
| `ArmorClass` | `ArmorClass` | The armor class |
| `SavingThrows` | `SavingThrows` | The saving throws |
| `HitPoints` | `int` | The hit points |
| `BaseAttack` | `BaseAttack` | The attack bonuses |
| `AdjustedDexterityBonus` | `int` | The Dexterity bonus after any limit from the armor worn |
| `InitiativeBonus` | `int` | The bonus to initiative |

#### ArmorClass

| Constructor |
| --- |
| `ArmorClass()` |

| Property | Type | Description |
| --- | --- | --- |
| `BaseArmorClass` | `int` | The 10 that every armor class starts from |
| `CircumstantialBonus` | `bool` | Whether some bonus applies only in certain circumstances |
| `ArmorBonus` | `int` | From armor |
| `ShieldBonus` | `int` | From a shield |
| `SizeModifier` | `int` | From the size of the character |
| `DeflectionBonus` | `int` | From deflection effects |
| `NaturalArmorBonus` | `int` | From natural armor |
| `AdjustedDexterityBonus` | `int` | From Dexterity, after any limit from the armor worn |
| `DodgeBonus` | `int` | From dodging |
| `Full` | `int` | The armor class, never below 1 (read only) |
| `Touch` | `int` | The armor class against a touch attack: no armor, shield, or natural armor (read only) |
| `FlatFooted` | `int` | The armor class when flat-footed: no Dexterity or dodge bonus (read only) |

#### BaseAttack

| Constructor |
| --- |
| `BaseAttack()` |

| Property | Type | Description |
| --- | --- | --- |
| `BaseBonus` | `int` | The base attack bonus of the class |
| `StrengthBonus` | `int` | The Strength modifier, used for melee |
| `DexterityBonus` | `int` | The Dexterity modifier, used for ranged attacks |
| `SizeModifier` | `int` | From the size of the character |
| `RacialModifier` | `int` | From the character's race |
| `CircumstantialBonus` | `bool` | Whether some bonus applies only in certain circumstances |
| `RangedBonus` | `int` | The first ranged attack bonus (read only) |
| `MeleeBonus` | `int` | The first melee attack bonus (read only) |
| `AllRangedBonuses` | `IEnumerable<int>` | The bonus of each ranged attack in a round, up to four (read only) |
| `AllMeleeBonuses` | `IEnumerable<int>` | The bonus of each melee attack in a round, up to four (read only) |

#### SavingThrows

| Constructor |
| --- |
| `SavingThrows()` |

| Property | Type | Description |
| --- | --- | --- |
| `Reflex` | `int` | The Reflex save bonus |
| `Fortitude` | `int` | The Fortitude save bonus |
| `Will` | `int` | The Will save bonus |
| `CircumstantialBonus` | `bool` | Whether some bonus applies only in certain circumstances |
| `HasFortitudeSave` | `bool` | Whether the character makes Fortitude saves. True by default, but false for a character with no Constitution score, such as an undead one |

### Skills and feats

#### Skill

| Constructor |
| --- |
| `Skill(string name, Ability baseStat, int rankCap, string focus = "")` |

| Method | Returns |
| --- | --- |
| `IsEqualTo(Skill skill)` | Whether the skill has the same name and focus |
| `IsEqualTo(string skill)` | Whether the skill matches the text, written as the name, then a slash and the focus if it has one |

| Property | Type | Description |
| --- | --- | --- |
| `Name` | `string` | From `SkillConstants`. Set by the constructor |
| `BaseAbility` | `Ability` | The ability that the skill uses. Set by the constructor |
| `Focus` | `string` | What the skill applies to, from `SkillConstants.Foci`. Set by the constructor, and empty if there is none |
| `Bonus` | `int` | Bonuses that don't come from ranks, ability, or armor |
| `ClassSkill` | `bool` | Whether the skill is a class skill |
| `ArmorCheckPenalty` | `int` | The penalty from armor, if the skill has one |
| `CircumstantialBonus` | `bool` | Whether some bonus applies only in certain circumstances |
| `RankCap` | `int` | The most ranks the skill can have |
| `HasArmorCheckPenalty` | `bool` | Whether armor penalizes the skill |
| `EffectiveRanks` | `double` | The ranks, halved if it is not a class skill (read only) |
| `RanksMaxedOut` | `bool` | Whether the ranks are at the rank cap (read only) |
| `Ranks` | `int` | The ranks in the skill. Can't be more than the rank cap |
| `QualifiesForSkillSynergy` | `bool` | Whether there are enough ranks to give a synergy bonus to other skills (read only) |
| `TotalBonus` | `int` | The ranks, bonuses, ability modifier, and armor check penalty added up (read only) |

#### Feat

| Constructor |
| --- |
| `Feat()` |

| Method | Returns |
| --- | --- |
| `Clone()` | A copy of the feat |

| Property | Type | Description |
| --- | --- | --- |
| `Name` | `string` | From `FeatConstants` |
| `Foci` | `IEnumerable<string>` | What the feat applies to, such as a weapon or a school |
| `Power` | `int` | The strength of the feat, if it has one |
| `Frequency` | `Frequency` | How often the feat can be used |
| `CanBeTakenMultipleTimes` | `bool` | Whether the character can take the feat more than once |
| `Summary` | `string` | The name and foci, such as "Weapon Focus (Longsword)" (read only) |

#### FeatCollections

| Constructor |
| --- |
| `FeatCollections()` |

| Property | Type | Description |
| --- | --- | --- |
| `Racial` | `IEnumerable<Feat>` | The feats that come from the race |
| `Class` | `IEnumerable<Feat>` | The feats that come from the class |
| `Additional` | `IEnumerable<Feat>` | The feats the character has chosen |
| `All` | `IEnumerable<Feat>` | Every feat (read only) |

#### Frequency

| Constructor |
| --- |
| `Frequency()` |

| Property | Type | Description |
| --- | --- | --- |
| `Quantity` | `int` | How many times in the time period |
| `TimePeriod` | `string` | The time period, from `FeatConstants.Frequencies` |

### Equipment and magic

#### Equipment

| Constructor |
| --- |
| `Equipment()` |

| Property | Type | Description |
| --- | --- | --- |
| `PrimaryHand` | `Weapon` | The weapon in the main hand, from TreasureGen |
| `OffHand` | `Item` | The item in the off hand, from TreasureGen: a weapon or a shield |
| `Armor` | `Armor` | The armor worn, from TreasureGen |
| `Treasure` | `Treasure` | Everything else, from TreasureGen |

#### Magic

| Constructor |
| --- |
| `Magic()` |

| Property | Type | Description |
| --- | --- | --- |
| `Animal` | `string` | The kind of animal companion or familiar, from `RaceConstants.BaseRaces.Animals`. Empty if there is none |
| `SpellsPerDay` | `IEnumerable<SpellQuantity>` | How many spells of each level can be cast in a day |
| `KnownSpells` | `IEnumerable<Spell>` | The spells the character knows |
| `PreparedSpells` | `IEnumerable<Spell>` | The spells the character has prepared |
| `ArcaneSpellFailure` | `int` | The chance, as a percentage, that an arcane spell fails because of armor |
| `CasterLevel` | `int` | The level the character casts spells at: the class level, or half of it for a paladin or ranger from level 4. A rakshasa casts as a level 7 sorcerer on top of that. 0 for a character who can't cast |

#### Spell

| Constructor |
| --- |
| `Spell()` |

| Property | Type | Description |
| --- | --- | --- |
| `Sources` | `Dictionary<string, int>` | The spell's level for each class or domain that casts it |
| `Name` | `string` | From `SpellConstants` |
| `Metamagic` | `IEnumerable<string>` | The metamagic feats applied to the spell, from `FeatConstants` |
| `Summary` | `string` | The name and metamagic (read only) |

#### SpellQuantity

| Constructor |
| --- |
| `SpellQuantity()` |

| Property | Type | Description |
| --- | --- | --- |
| `Source` | `string` | Arcane or Divine, from `SpellConstants.Sources` |
| `Level` | `int` | The spell level |
| `Quantity` | `int` | How many spells of that level |
| `HasDomainSpell` | `bool` | Whether there is also a domain spell at that level |

#### Animal

The statistics of an animal companion or familiar. `Magic.Animal` is only the kind of animal.

| Constructor |
| --- |
| `Animal()` |

| Property | Type | Description |
| --- | --- | --- |
| `Race` | `Race` | The animal's race |
| `Skills` | `IEnumerable<Skill>` | The animal's skills |
| `Languages` | `IEnumerable<string>` | The languages the animal speaks |
| `Feats` | `IEnumerable<Feat>` | The animal's feats |
| `Abilities` | `Dictionary<string, Ability>` | The ability scores, by ability name |
| `Combat` | `Combat` | The animal's combat statistics |
| `Tricks` | `int` | How many tricks the animal knows |

### Leaders

#### Leadership

| Constructor |
| --- |
| `Leadership()` |

| Property | Type | Description |
| --- | --- | --- |
| `Score` | `int` | The leadership score |
| `LeadershipModifiers` | `IEnumerable<string>` | The reasons that changed the score |
| `CohortScore` | `int` | The score to pass to `GenerateCohort` |
| `FollowerQuantities` | `FollowerQuantities` | How many followers of each level |

#### FollowerQuantities

| Constructor |
| --- |
| `FollowerQuantities()` |

| Property | Type | Description |
| --- | --- | --- |
| `Level1` | `int` | The number of level 1 followers |
| `Level2` | `int` | The number of level 2 followers |
| `Level3` | `int` | The number of level 3 followers |
| `Level4` | `int` | The number of level 4 followers |
| `Level5` | `int` | The number of level 5 followers |
| `Level6` | `int` | The number of level 6 followers |

### Constants

Each constants class names the values for one kind of thing. The values are the strings the rest of CharacterGen uses, so always pass the constant rather than writing out its text. A constant is named for its value, with an underscore before a qualifier: `RaceConstants.Metaraces.Wereboar_Dire` is a "Dire Wereboar".

| Constants | What it names |
| --- | --- |
| `AbilityConstants` | The six abilities |
| `AbilitiesRandomizerTypeConstants` | The names of the general ability randomizers, such as `Poor`, `Average`, and `Heroic` |
| `AlignmentConstants` | The lawfulness and goodness that make up an alignment, and the full alignments |
| `AlignmentRandomizerTypeConstants` | The names of the general alignment randomizers, such as `Lawful` and `NonEvil` |
| `CharacterClassConstants` | The classes, such as `Fighter` and `Commoner` |
| `CharacterClassConstants.Domains` | The cleric domains |
| `CharacterClassConstants.Schools` | The schools of magic |
| `CharacterClassConstants.TrainingTypes` | The ways a class is learned, which set how old a character starts: Intuitive, Self-Taught, or Trained |
| `ClassNameRandomizerTypeConstants` | The names of the general class randomizers, such as `AnyNPC` and `Stealth` |
| `FeatConstants` | The feats |
| `FeatConstants.Foci` | What a feat can apply to, such as Acid and Archery |
| `FeatConstants.Frequencies` | The time periods for how often a feat can be used |
| `LanguageConstants` | The languages |
| `LanguageConstants.Special` | The languages of particular races, such as Druidic |
| `LevelRandomizerTypeConstants` | The names of the general level randomizers, such as `Low` and `VeryHigh` |
| `RaceConstants` | The races, grouped in the classes nested in it |
| `RaceConstants.Ages` | The age categories, and `Ageless` |
| `RaceConstants.BaseRaces` | Every base race, such as `HalfElf` and `Minotaur` |
| `RaceConstants.BaseRaces.Animals` | Every animal that can be a companion or familiar, such as `Wolf` and `Pseudodragon` |
| `RaceConstants.Metaraces` | Every metarace, such as `Vampire` and `HalfFiend`, and `None` |
| `RaceConstants.Metaraces.Species` | The species of half-dragon, such as `Red` and `Silver` |
| `RaceConstants.Sizes` | The sizes, from `Tiny` to `Colossal` |
| `RaceRandomizerTypeConstants` | The names of the general race randomizers, grouped below |
| `RaceRandomizerTypeConstants.BaseRace` | The names of the base race randomizers, such as `StandardBase` and `AquaticBase` |
| `RaceRandomizerTypeConstants.Metarace` | The names of the metarace randomizers, such as `NoMeta` and `UndeadMeta` |
| `SavingThrowConstants` | The three saves: Fortitude, Reflex, and Will |
| `SkillConstants` | The skills |
| `SkillConstants.Foci` | What a skill can apply to, in the groups below |
| `SkillConstants.Foci.Craft` | The crafts |
| `SkillConstants.Foci.Knowledge` | The areas of knowledge |
| `SkillConstants.Foci.Perform` | The kinds of performance |
| `SkillConstants.Foci.Profession` | The professions |
| `SpellConstants` | The spells |
| `SpellConstants.Sources` | Whether spells are Arcane or Divine |

`AlignmentConstants` and `RaceConstants` can be constructed, though there is no reason to. The rest are static.

#### AlignmentConstants

| Constructor |
| --- |
| `AlignmentConstants()` |

#### RaceConstants

| Constructor |
| --- |
| `RaceConstants()` |

## Upgrading from 17.x

Version 18.0.0 renamed `CharacterClass.EffectiveLevel`, a read-only `double`, to `EffectiveCharacterLevel`, an `int` that now includes racial Hit Dice. The `RandomizerVerifier` now rejects class levels above 20, and no longer counts the level adjustment. It targets .NET 10, as 17.x does.

## Upgrading from 16.x

Version 17.0.0 targets .NET 10. Version 16.x targeted .NET 8, which reaches end of support on November 10, 2026. It also moved to the .NET 10 versions of DnDGen.Infrastructure 8, DnDGen.RollGen 18, and DnDGen.TreasureGen 13, which load into the same kernel.

## Theme Song

DnDGen.CharacterGen has its own theme song: [The Ballad of Erchant Grace -DnDGen.CharacterGen Theme-](https://suno.com/s/O6DdI9XM2aseiaaO), a troubadour ballad sung by Erchant Grace, the trainer of heroes.
It follows this README, so a change here may need the song updated too.
See the song's [lyrics, notes, and update procedure](https://github.com/DnDGen/DnDGen.CharacterGen/blob/main/docs/theme-song/README.md).
