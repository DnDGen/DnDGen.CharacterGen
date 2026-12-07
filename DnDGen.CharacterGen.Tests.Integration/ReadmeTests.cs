using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Abilities.Randomizers;
using DnDGen.CharacterGen.Alignments;
using DnDGen.CharacterGen.Alignments.Randomizers;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.ClassNames;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.Levels;
using DnDGen.CharacterGen.Characters;
using DnDGen.CharacterGen.IoC;
using DnDGen.CharacterGen.Leaders;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Races.Randomizers;
using DnDGen.CharacterGen.Races.Randomizers.BaseRaces;
using DnDGen.CharacterGen.Races.Randomizers.Metaraces;
using DnDGen.CharacterGen.Verifiers;
using DnDGen.CharacterGen.Verifiers.Exceptions;
using Ninject;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace DnDGen.CharacterGen.Tests.Integration
{
    [TestFixture]
    public partial class ReadmeTests : IntegrationTests
    {
        private const int Generations = 100;
        private const string ThemeSongBadge = "[![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)]";
        private const string RecordUrl = "https://github.com/DnDGen/DnDGen.CharacterGen/blob/main/docs/theme-song/README.md";
        private const BindingFlags DeclaredPublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private static readonly Type[] PublicTypes = typeof(Character).Assembly.GetExportedTypes();
        private static readonly Dictionary<Type, string> TypeKeywords = new()
        {
            [typeof(bool)] = "bool",
            [typeof(char)] = "char",
            [typeof(double)] = "double",
            [typeof(int)] = "int",
            [typeof(long)] = "long",
            [typeof(object)] = "object",
            [typeof(string)] = "string",
            [typeof(void)] = "void",
        };

        private string[] _readme;

        [OneTimeSetUp]
        public void ReadReadme()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "README.md");
            _readme = File.ReadAllLines(path);
        }

        [Test]
        public void GettingTheGenerators()
        {
            var newKernel = new StandardKernel();
            CharacterGenModuleLoader.LoadModules(newKernel);

            Assert.That(newKernel.Get<ICharacterGenerator>(), Is.Not.Null);
            Assert.That(newKernel.Get<ILeadershipGenerator>(), Is.Not.Null);
            Assert.That(newKernel.Get<IRandomizerVerifier>(), Is.Not.Null);
        }

        [Test]
        public void GeneratingACharacter()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var character = characterGenerator.GenerateWith(
                GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
                GetNewInstanceOf<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyPlayer),
                GetNewInstanceOf<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta),
                GetNewInstanceOf<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default));

            Assert.That(character.Summary, Is.Not.Empty);
            Assert.That(character.Summary, Is.EqualTo($"{character.Alignment.Full} {character.Race.Summary} {character.Class.Summary}"));
            Assert.That(character.Combat.ArmorClass.Full, Is.Positive);
        }

        [Test]
        public void GettingTheRandomizers()
        {
            var lawfulRandomizer = GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Lawful);
            var wizardRandomizer = GetNewInstanceOf<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.ArcaneSpellcaster);
            var aquaticRandomizer = GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AquaticBase);

            Assert.That(lawfulRandomizer.GetAllPossibleResults().Select(a => a.Lawfulness), Has.All.EqualTo(AlignmentConstants.Lawful));
            Assert.That(wizardRandomizer.GetAllPossibleResults(new Alignment(AlignmentConstants.TrueNeutral)), Does.Contain(CharacterClassConstants.Wizard));
            Assert.That(aquaticRandomizer.GetAllPossible(new Alignment(AlignmentConstants.TrueNeutral), new CharacterClassPrototype { Name = CharacterClassConstants.Fighter, Level = 1 }), Is.Not.Empty);
        }

        [Test]
        public void SettingAChoice()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var setClass = GetNewInstanceOf<ISetClassNameRandomizer>();
            setClass.SetClassName = CharacterClassConstants.Fighter;

            var setLevel = GetNewInstanceOf<ISetLevelRandomizer>();
            setLevel.SetLevel = 5;

            var setRace = GetNewInstanceOf<ISetBaseRaceRandomizer>();
            setRace.SetBaseRace = RaceConstants.BaseRaces.HillDwarf;

            var setAlignment = GetNewInstanceOf<ISetAlignmentRandomizer>();
            setAlignment.SetAlignment = new Alignment(AlignmentConstants.LawfulGood);

            var fighter = characterGenerator.GenerateWith(
                setAlignment,
                setClass,
                setLevel,
                setRace,
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta),
                GetNewInstanceOf<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Heroic));

            Assert.That(fighter.Alignment.Full, Is.EqualTo(AlignmentConstants.LawfulGood));
            Assert.That(fighter.Class.Name, Is.EqualTo(CharacterClassConstants.Fighter));
            Assert.That(fighter.Class.Level, Is.EqualTo(5));
            Assert.That(fighter.Race.BaseRace, Is.EqualTo(RaceConstants.BaseRaces.HillDwarf));
            Assert.That(fighter.Race.Metarace, Is.Empty);
            Assert.That(fighter.Summary, Does.EndWith("Hill Dwarf Level 5 Fighter"));
        }

        [Test]
        public void SettingEveryChoice_StillRollsTheRest()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var setClass = GetNewInstanceOf<ISetClassNameRandomizer>();
            setClass.SetClassName = CharacterClassConstants.Cleric;

            var setLevel = GetNewInstanceOf<ISetLevelRandomizer>();
            setLevel.SetLevel = 10;

            var setRace = GetNewInstanceOf<ISetBaseRaceRandomizer>();
            setRace.SetBaseRace = RaceConstants.BaseRaces.HillDwarf;

            var setAlignment = GetNewInstanceOf<ISetAlignmentRandomizer>();
            setAlignment.SetAlignment = new Alignment(AlignmentConstants.LawfulGood);

            var setAbilities = GetNewInstanceOf<ISetAbilitiesRandomizer>();
            setAbilities.SetStrength = 16;
            setAbilities.SetDexterity = 14;
            setAbilities.SetConstitution = 15;
            setAbilities.SetIntelligence = 10;
            setAbilities.SetWisdom = 12;
            setAbilities.SetCharisma = 8;
            setAbilities.AllowAdjustments = false;

            var noMetarace = GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta);

            var characters = new List<Character>();

            while (characters.Count < Generations)
            {
                var character = characterGenerator.GenerateWith(setAlignment, setClass, setLevel, setRace, noMetarace, setAbilities);
                characters.Add(character);
            }

            var setChoices = characters.Select(c => $"{c.Alignment.Full} {c.Race.BaseRace} {c.Class.Summary}");
            var abilities = characters.Select(c => string.Join(",", c.Abilities.Select(a => $"{a.Key}={a.Value.Value}")));
            Assert.That(setChoices, Has.All.EqualTo("Lawful Good Hill Dwarf Level 10 Cleric"));
            Assert.That(abilities, Has.All.EqualTo(abilities.First()));

            AssertVaries("Gender", characters.Select(c => c.Race.Gender));
            AssertVaries("Hit points", characters.Select(c => c.Combat.HitPoints));
            AssertVaries("Skill ranks", characters.Select(c => string.Join(",", c.Skills.Where(s => s.Ranks > 0).Select(s => $"{s.Name}/{s.Focus}={s.Ranks}"))));
            AssertVaries("Additional feats", characters.Select(c => string.Join(",", c.Feats.Additional.Select(f => f.Summary))));
            AssertVaries("Equipment", characters.Select(c => $"{c.Equipment.PrimaryHand?.Name}|{c.Equipment.Armor?.Name}|{c.Equipment.OffHand?.Name}"));
            AssertVaries("Interesting trait", characters.Select(c => c.InterestingTrait));
            AssertVaries("Domains", characters.Select(c => string.Join(",", c.Class.SpecialistFields)));
            AssertVaries("Known spells", characters.Select(c => string.Join(",", c.Magic.KnownSpells.Select(spell => spell.Summary))));
            AssertVaries("Prepared spells", characters.Select(c => string.Join(",", c.Magic.PreparedSpells.Select(spell => spell.Summary))));
        }

        [Test]
        public void SettingEveryChoice_StillRollsTheWizardsFamiliarAndSpecialty()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var setClass = GetNewInstanceOf<ISetClassNameRandomizer>();
            setClass.SetClassName = CharacterClassConstants.Wizard;

            var setLevel = GetNewInstanceOf<ISetLevelRandomizer>();
            setLevel.SetLevel = 10;

            var setRace = GetNewInstanceOf<ISetBaseRaceRandomizer>();
            setRace.SetBaseRace = RaceConstants.BaseRaces.Human;

            var setAlignment = GetNewInstanceOf<ISetAlignmentRandomizer>();
            setAlignment.SetAlignment = new Alignment(AlignmentConstants.LawfulGood);

            var noMetarace = GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta);
            var abilities = GetNewInstanceOf<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default);

            var wizards = new List<Character>();

            while (wizards.Count < Generations)
            {
                var wizard = characterGenerator.GenerateWith(setAlignment, setClass, setLevel, setRace, noMetarace, abilities);
                wizards.Add(wizard);
            }

            var specialists = wizards.Where(w => w.Class.SpecialistFields.Any()).ToArray();

            Assert.That(wizards.Select(w => w.Magic.Animal), Has.None.Empty);
            AssertVaries("Familiar", wizards.Select(w => w.Magic.Animal));
            Assert.That(specialists, Has.Length.AtLeast(2), $"Only about 1 in 10 wizards is a specialist, so some of the {Generations} should be");
            AssertVaries("Specialist schools", specialists.Select(w => string.Join(",", w.Class.SpecialistFields)));
            AssertVaries("Prohibited schools", specialists.Select(w => string.Join(",", w.Class.ProhibitedFields)));
        }

        private static void AssertVaries<T>(string what, IEnumerable<T> values)
        {
            T[] all = [.. values];
            Assert.That(all, Is.Not.All.EqualTo(all[0]), $"{what} was the same for every generated character");
        }

        [Test]
        public void AbilityScores()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var setAbilities = GetNewInstanceOf<ISetAbilitiesRandomizer>();
            setAbilities.SetStrength = 18;
            setAbilities.SetDexterity = 14;
            setAbilities.SetConstitution = 16;
            setAbilities.SetIntelligence = 8;
            setAbilities.SetWisdom = 12;
            setAbilities.SetCharisma = 10;
            setAbilities.AllowAdjustments = false;

            var strongCharacter = characterGenerator.GenerateWith(
                GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
                GetNewInstanceOf<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.PhysicalCombat),
                GetNewInstanceOf<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.StandardBase),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta),
                setAbilities);

            Assert.That(strongCharacter.Abilities[AbilityConstants.Strength].Value, Is.EqualTo(18));
            Assert.That(strongCharacter.Abilities[AbilityConstants.Strength].Bonus, Is.EqualTo(4));
            Assert.That(strongCharacter.Abilities[AbilityConstants.Intelligence].Value, Is.EqualTo(8));
        }

        [Test]
        public void Metaraces()
        {
            var vampireRandomizer = GetNewInstanceOf<ISetMetaraceRandomizer>();
            vampireRandomizer.SetMetarace = RaceConstants.Metaraces.Vampire;

            var undeadRandomizer = GetNewInstanceOf<IForcableMetaraceRandomizer>(RaceRandomizerTypeConstants.Metarace.UndeadMeta);
            undeadRandomizer.ForceMetarace = true;

            var alignment = new Alignment(AlignmentConstants.LawfulEvil);
            var characterClass = new CharacterClassPrototype { Name = CharacterClassConstants.Fighter, Level = 5 };

            Assert.That(vampireRandomizer.Randomize(alignment, characterClass), Is.EqualTo(RaceConstants.Metaraces.Vampire));
            Assert.That(undeadRandomizer.GetAllPossible(alignment, characterClass), Is.Not.Empty.And.Not.Contain(RaceConstants.Metaraces.None));
        }

        [Test]
        public void Prototypes()
        {
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var prototype = characterGenerator.GeneratePrototypeWith(
                GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
                GetNewInstanceOf<IClassNameRandomizer>(ClassNameRandomizerTypeConstants.AnyPlayer),
                GetNewInstanceOf<ILevelRandomizer>(LevelRandomizerTypeConstants.Any),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta));

            Assert.That(prototype.Race.Summary, Is.Not.Empty);
            Assert.That(prototype.Alignment.Full, Is.Not.Empty);
            Assert.That(prototype.CharacterClass.Summary, Is.Not.Empty);
        }

        [Test]
        public void Leadership()
        {
            var leadershipGenerator = GetNewInstanceOf<ILeadershipGenerator>();
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var setClass = GetNewInstanceOf<ISetClassNameRandomizer>();
            setClass.SetClassName = CharacterClassConstants.Fighter;

            var setLevel = GetNewInstanceOf<ISetLevelRandomizer>();
            setLevel.SetLevel = 6;

            var character = characterGenerator.GenerateWith(
                GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any),
                setClass,
                setLevel,
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.StandardBase),
                GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.NoMeta),
                GetNewInstanceOf<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default));

            var leadership = leadershipGenerator.GenerateLeadership(6, 3, RaceConstants.BaseRaces.Animals.Pseudodragon);
            var cohort = leadershipGenerator.GenerateCohort(leadership.CohortScore, character.Class.Level, character.Alignment.Full, character.Class.Name);
            var follower = leadershipGenerator.GenerateFollower(1, character.Alignment.Full, character.Class.Name);

            Assert.That(leadership.Score, Is.Positive);
            Assert.That(leadership.FollowerQuantities, Is.Not.Null);
            Assert.That(cohort.Class.Level, Is.Positive);
            Assert.That(follower.Class.Level, Is.Positive);
        }

        [Test]
        public void CheckingCompatibility()
        {
            var randomizerVerifier = GetNewInstanceOf<IRandomizerVerifier>();
            var characterGenerator = GetNewInstanceOf<ICharacterGenerator>();

            var evilRandomizer = GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Evil);
            var paladinRandomizer = GetNewInstanceOf<ISetClassNameRandomizer>();
            paladinRandomizer.SetClassName = CharacterClassConstants.Paladin;

            var levelRandomizer = GetNewInstanceOf<ILevelRandomizer>(LevelRandomizerTypeConstants.Any);
            var baseRaceRandomizer = GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.BaseRace.AnyBase);
            var metaraceRandomizer = GetNewInstanceOf<RaceRandomizer>(RaceRandomizerTypeConstants.Metarace.AnyMeta);

            var compatible = randomizerVerifier.VerifyCompatibility(evilRandomizer, paladinRandomizer, levelRandomizer, baseRaceRandomizer, metaraceRandomizer);
            var alignments = randomizerVerifier.FilterAlignments(
                GetNewInstanceOf<IAlignmentRandomizer>(AlignmentRandomizerTypeConstants.Any).GetAllPossibleResults(),
                paladinRandomizer,
                levelRandomizer,
                baseRaceRandomizer,
                metaraceRandomizer);

            Assert.That(compatible, Is.False);
            Assert.That(alignments.Select(a => a.Full), Is.EqualTo([AlignmentConstants.LawfulGood]));
            Assert.That(() => characterGenerator.GenerateWith(
                evilRandomizer,
                paladinRandomizer,
                levelRandomizer,
                baseRaceRandomizer,
                metaraceRandomizer,
                GetNewInstanceOf<IAbilitiesRandomizer>(AbilitiesRandomizerTypeConstants.Default)),
                Throws.InstanceOf<IncompatibleRandomizersException>());
        }

        [Test]
        public void ThemeSong_HasBadgeBesideTheBuildBadge()
        {
            var buildBadgeLine = _readme.FirstOrDefault(line => line.StartsWith("[![Build Status]")) ?? string.Empty;
            Assert.That(buildBadgeLine, Does.Contain($" {ThemeSongBadge}(https://suno.com/s/"));
        }

        [Test]
        public void ThemeSong_HasSectionAtTheEnd()
        {
            var headings = GetLinesOutsideCodeBlocks(_readme).Where(line => line.StartsWith("## "));
            Assert.That(headings.LastOrDefault(), Is.EqualTo("## Theme Song"));
        }

        [Test]
        public void ThemeSong_LinksToTheRecord()
        {
            var links = GetLinks(_readme);
            Assert.That(links, Does.Contain(RecordUrl));

            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            Assert.That(recordPath, Does.Exist);
        }

        [Test]
        public void ThemeSong_LinksToTheSameSongAsTheRecord()
        {
            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            var record = File.ReadAllLines(recordPath);
            string[] recordSongs = [.. GetLinks(record).Where(IsSunoLink).Distinct()];
            string[] readmeSongs = [.. GetLinks(_readme).Where(IsSunoLink).Distinct()];

            Assert.That(recordSongs, Has.Exactly(1).Items, "The record needs to link to one song");
            Assert.That(readmeSongs, Is.EqualTo(recordSongs));
        }

        [Test]
        public void DocumentLinks_AreAbsolute()
        {
            var relativeLinks = GetLinks(_readme).Where(link => !link.StartsWith("http://") && !link.StartsWith("https://"));
            Assert.That(relativeLinks, Is.Empty, "Relative links don't work on NuGet");
        }

        [Test]
        public void Constructors_AreAllDocumented()
        {
            var constructors = PublicTypes
                .SelectMany(type => type.GetConstructors().Select(constructor => $"{WriteTypeName(type)}.{WriteMember(constructor)}"));

            Assert.That(GetDocumented("Constructor"), Is.EquivalentTo(constructors));
        }

        [Test]
        public void Methods_AreAllDocumented()
        {
            var methods = PublicTypes
                .SelectMany(type => type.GetMethods(DeclaredPublicMembers)
                    .Where(method => !method.IsSpecialName && !OverridesObject(method))
                    .Select(method => $"{WriteTypeName(type)}.{WriteMember(method)}"));

            Assert.That(GetDocumented("Method"), Is.EquivalentTo(methods));
        }

        [Test]
        public void Properties_AreAllDocumented()
        {
            var members = PublicTypes.SelectMany(type =>
            {
                var fields = IsConstantsClass(type) ? [] : type.GetFields(DeclaredPublicMembers).Select(field => field.Name);
                var properties = type.GetProperties(DeclaredPublicMembers).Select(property => property.Name);

                return fields.Concat(properties).Select(member => $"{WriteTypeName(type)}.{member}");
            });

            Assert.That(GetDocumented("Property"), Is.EquivalentTo(members));
        }

        [Test]
        public void ConstantsClasses_AreAllDocumented()
        {
            var constantsClasses = PublicTypes.Where(IsConstantsClass).Select(WriteTypeName);
            Assert.That(GetTableRows("Constants").SelectMany(GetCodeSpans), Is.EquivalentTo(constantsClasses));
        }

        private static bool IsConstantsClass(Type type) => type.Name.EndsWith("Constants")
            || (type.DeclaringType != null && IsConstantsClass(type.DeclaringType));

        private static bool OverridesObject(MethodInfo method) => method.GetBaseDefinition().DeclaringType == typeof(object);

        private static string WriteTypeName(Type type) => type.DeclaringType == null ? type.Name : $"{WriteTypeName(type.DeclaringType)}.{type.Name}";

        private string[] GetDocumented(string kind) => [.. GetTableRows(kind)
            .SelectMany(row => CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => $"{row.Heading}.{match.Groups[1].Value}"))];

        private static string[] GetCodeSpans(TableRow row) => [.. CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => match.Groups[1].Value)];

        private IEnumerable<TableRow> GetTableRows(string kind)
        {
            var heading = string.Empty;
            string[] header = [];

            foreach (var line in GetLinesOutsideCodeBlocks(_readme))
            {
                if (line.StartsWith('#'))
                    heading = line.TrimStart('#').Trim().Trim('`');

                if (!line.StartsWith('|'))
                {
                    header = [];
                    continue;
                }

                string[] cells = [.. line.Trim().Trim('|').Split('|').Select(cell => cell.Trim())];

                if (header.Length == 0)
                    header = cells;
                else if (header[0] == kind && !cells[0].StartsWith("---"))
                    yield return new TableRow(heading, cells);
            }
        }

        private static string WriteMember(MethodBase member)
        {
            var name = member is ConstructorInfo ? member.DeclaringType.Name : member.Name;

            if (member.IsGenericMethod)
                name += $"<{string.Join(", ", member.GetGenericArguments().Select(WriteType))}>";

            var parameters = member.GetParameters().Select(WriteParameter);

            return $"{name}({string.Join(", ", parameters)})";
        }

        private static string WriteParameter(ParameterInfo parameter)
        {
            var written = $"{WriteType(parameter.ParameterType)} {parameter.Name}";

            if (parameter.IsDefined(typeof(ParamArrayAttribute)))
                written = $"params {written}";

            if (parameter.HasDefaultValue)
                written += $" = {WriteValue(parameter.DefaultValue)}";

            return written;
        }

        private static string WriteType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) is Type underlyingType)
                return $"{WriteType(underlyingType)}?";

            if (type.IsArray)
                return $"{WriteType(type.GetElementType())}[]";

            if (type.IsGenericType && type.FullName.StartsWith("System.ValueTuple"))
                return $"({string.Join(", ", type.GetGenericArguments().Select(WriteType))})";

            if (type.IsGenericType)
                return $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(", ", type.GetGenericArguments().Select(WriteType))}>";

            return TypeKeywords.GetValueOrDefault(type, type.Name);
        }

        private static string WriteValue(object value) => value switch
        {
            null => "null",
            bool boolean => boolean ? "true" : "false",
            char character => $"'{character.ToString().Replace("\\", "\\\\")}'",
            string text => $"\"{text}\"",
            _ => Convert.ToString(value, CultureInfo.InvariantCulture),
        };

        private static bool IsSunoLink(string link) => link.StartsWith("https://suno.com/");

        private static string[] GetLinks(IEnumerable<string> lines)
        {
            var links = GetLinesOutsideCodeBlocks(lines)
                .SelectMany(line => MarkdownLinkPartialRegex().Matches(line).Concat(HtmlLinkPartialRegex().Matches(line)))
                .Select(match => match.Groups[1].Value);

            return [.. links];
        }

        private static IEnumerable<string> GetLinesOutsideCodeBlocks(IEnumerable<string> lines)
        {
            var inCodeBlock = false;

            foreach (var line in lines)
            {
                if (line.StartsWith("```"))
                    inCodeBlock = !inCodeBlock;
                else if (!inCodeBlock)
                    yield return line;
            }
        }

        private record TableRow(string Heading, string[] Cells);

        [GeneratedRegex("`([^`]+)`")]
        private static partial Regex CodeSpanPartialRegex();

        [GeneratedRegex(@"\]\(([^)\s]+)\)")]
        private static partial Regex MarkdownLinkPartialRegex();

        [GeneratedRegex(@"(?:href|src)=""([^""]+)""")]
        private static partial Regex HtmlLinkPartialRegex();
    }
}
