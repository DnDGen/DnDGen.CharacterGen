using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Combats;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.TreasureGen.Items;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class AdditionalFeatDataSelectionTests
    {
        private AdditionalFeatDataSelection selection;
        private List<Feat> feats;
        private Dictionary<string, Ability> stats;
        private List<Skill> skills;
        private CharacterClass characterClass;
        private BaseAttack baseAttack;

        [SetUp]
        public void Setup()
        {
            selection = new AdditionalFeatDataSelection();
            feats = [];
            stats = [];
            skills = [];
            characterClass = new CharacterClass();
            baseAttack = new BaseAttack();

            stats["stat"] = new Ability("stat");
        }

        [Test]
        public void SelectionIsInitialized()
        {
            Assert.That(selection.Feat, Is.Empty);
            Assert.That(selection.RequiredBaseAttack, Is.EqualTo(0));
            Assert.That(selection.RequiredFeats, Is.Empty);
            Assert.That(selection.RequiredSkills, Is.Empty);
            Assert.That(selection.RequiredAbilities, Is.Empty);
            Assert.That(selection.RequiredCharacterClasses, Is.Empty);
            Assert.That(selection.FocusType, Is.Empty);
            Assert.That(selection.Power, Is.EqualTo(0));
            Assert.That(selection.Frequency, Is.Not.Null);
            Assert.That(selection.CanBeTakenMultipleTimes, Is.False);
        }

        [Test]
        public void SectionCountIs16()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(16));
        }

        private static readonly Dictionary<string, int> abilityIndices = new()
        {
            [AbilityConstants.Strength] = DataIndexConstants.AdditionalFeatData.StrengthIndex,
            [AbilityConstants.Constitution] = DataIndexConstants.AdditionalFeatData.ConstitutionIndex,
            [AbilityConstants.Dexterity] = DataIndexConstants.AdditionalFeatData.DexterityIndex,
            [AbilityConstants.Intelligence] = DataIndexConstants.AdditionalFeatData.IntelligenceIndex,
            [AbilityConstants.Wisdom] = DataIndexConstants.AdditionalFeatData.WisdomIndex,
            [AbilityConstants.Charisma] = DataIndexConstants.AdditionalFeatData.CharismaIndex,
        };

        private static string[] BuildData()
        {
            var data = new string[16];
            data[DataIndexConstants.AdditionalFeatData.BaseAttackRequirementIndex] = "1";
            data[DataIndexConstants.AdditionalFeatData.FocusTypeIndex] = "focus type 1";
            data[DataIndexConstants.AdditionalFeatData.PowerIndex] = "2";
            data[DataIndexConstants.AdditionalFeatData.FrequencyQuantityIndex] = "3";
            data[DataIndexConstants.AdditionalFeatData.FrequencyTimePeriodIndex] = "time period 1";
            data[DataIndexConstants.AdditionalFeatData.FeatIndex] = "feat 1";
            data[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = string.Empty;
            data[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = string.Empty;
            data[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = string.Empty;
            data[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = "False";

            foreach (var index in abilityIndices.Values)
                data[index] = "0";

            return data;
        }

        private static AdditionalFeatDataSelection BuildSelection()
        {
            return new AdditionalFeatDataSelection
            {
                RequiredBaseAttack = 1,
                FocusType = "focus type 1",
                Power = 2,
                Frequency = new Frequency { Quantity = 3, TimePeriod = "time period 1" },
                Feat = "feat 1",
            };
        }

        private static void AssertSelection(AdditionalFeatDataSelection actual, AdditionalFeatDataSelection expected)
        {
            Assert.That(actual.RequiredBaseAttack, Is.EqualTo(expected.RequiredBaseAttack));
            Assert.That(actual.FocusType, Is.EqualTo(expected.FocusType));
            Assert.That(actual.Power, Is.EqualTo(expected.Power));
            Assert.That(actual.Frequency.Quantity, Is.EqualTo(expected.Frequency.Quantity));
            Assert.That(actual.Frequency.TimePeriod, Is.EqualTo(expected.Frequency.TimePeriod));
            Assert.That(actual.Feat, Is.EqualTo(expected.Feat));
            Assert.That(actual.RequiredFeats.Select(f => (f.Feat, f.Focus)), Is.EqualTo(expected.RequiredFeats.Select(f => (f.Feat, f.Focus))));
            Assert.That(actual.RequiredSkills.Select(s => (s.Skill, s.Focus, s.Ranks)), Is.EqualTo(expected.RequiredSkills.Select(s => (s.Skill, s.Focus, s.Ranks))));
            Assert.That(actual.RequiredAbilities, Is.EqualTo(expected.RequiredAbilities));
            Assert.That(actual.RequiredCharacterClasses, Is.EqualTo(expected.RequiredCharacterClasses));
            Assert.That(actual.CanBeTakenMultipleTimes, Is.EqualTo(expected.CanBeTakenMultipleTimes));
        }

        private static RequiredFeatDataSelection[] BuildRequiredFeats(string[] featsAndFoci)
        {
            return featsAndFoci
                .Chunk(2)
                .Select(p => new RequiredFeatDataSelection { Feat = p[0], Focus = p[1] })
                .ToArray();
        }

        private static RequiredSkillDataSelection[] BuildRequiredSkills(string[] skillsAndRanks)
        {
            return skillsAndRanks
                .Chunk(2)
                .Select(p => new RequiredSkillDataSelection { Skill = p[0], Ranks = int.Parse(p[1]) })
                .ToArray();
        }

        private static Dictionary<string, int> BuildRequiredClasses(string[] classesAndLevels)
        {
            return classesAndLevels
                .Chunk(2)
                .ToDictionary(p => p[0], p => int.Parse(p[1]));
        }

        [TestCase("")]
        [TestCase("feat 2#focus 2", "feat 2", "focus 2")]
        [TestCase("feat 2#|feat 3#focus 3", "feat 2", "", "feat 3", "focus 3")]
        public void Map_FromString_ReturnsSelection_RequiredFeats(string requiredFeats, params string[] featsAndFoci)
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = requiredFeats;

            var expected = BuildSelection();
            expected.RequiredFeats = BuildRequiredFeats(featsAndFoci);

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [TestCase("")]
        [TestCase("feat 2#focus 2", "feat 2", "focus 2")]
        [TestCase("feat 2#|feat 3#focus 3", "feat 2", "", "feat 3", "focus 3")]
        public void Map_FromSelection_ReturnsString_RequiredFeats(string requiredFeats, params string[] featsAndFoci)
        {
            var newSelection = BuildSelection();
            newSelection.RequiredFeats = BuildRequiredFeats(featsAndFoci);

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = requiredFeats;

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("skill 2##4", "skill 2", "4")]
        [TestCase("skill 2##4|skill 3##0", "skill 2", "4", "skill 3", "0")]
        public void Map_FromString_ReturnsSelection_RequiredSkills(string requiredSkills, params string[] skillsAndRanks)
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = requiredSkills;

            var expected = BuildSelection();
            expected.RequiredSkills = BuildRequiredSkills(skillsAndRanks);

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [TestCase("")]
        [TestCase("skill 2##4", "skill 2", "4")]
        [TestCase("skill 2##4|skill 3##0", "skill 2", "4", "skill 3", "0")]
        public void Map_FromSelection_ReturnsString_RequiredSkills(string requiredSkills, params string[] skillsAndRanks)
        {
            var newSelection = BuildSelection();
            newSelection.RequiredSkills = BuildRequiredSkills(skillsAndRanks);

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = requiredSkills;

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("class 2#4", "class 2", "4")]
        [TestCase("class 2#4|class 3#1", "class 2", "4", "class 3", "1")]
        public void Map_FromString_ReturnsSelection_RequiredClasses(string requiredClasses, params string[] classesAndLevels)
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = requiredClasses;

            var expected = BuildSelection();
            expected.RequiredCharacterClasses = BuildRequiredClasses(classesAndLevels);

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [TestCase("")]
        [TestCase("class 2#4", "class 2", "4")]
        [TestCase("class 2#4|class 3#1", "class 2", "4", "class 3", "1")]
        public void Map_FromSelection_ReturnsString_RequiredClasses(string requiredClasses, params string[] classesAndLevels)
        {
            var newSelection = BuildSelection();
            newSelection.RequiredCharacterClasses = BuildRequiredClasses(classesAndLevels);

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = requiredClasses;

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [Test]
        public void Map_FromString_ReturnsSelection_NoAbilities()
        {
            var newSelection = AdditionalFeatDataSelection.Map(BuildData());
            AssertSelection(newSelection, BuildSelection());
        }

        [Test]
        public void Map_FromSelection_ReturnsString_NoAbilities()
        {
            var data = AdditionalFeatDataSelection.Map(BuildSelection());
            Assert.That(data, Is.EqualTo(BuildData()));
        }

        [TestCase(AbilityConstants.Strength)]
        [TestCase(AbilityConstants.Constitution)]
        [TestCase(AbilityConstants.Dexterity)]
        [TestCase(AbilityConstants.Intelligence)]
        [TestCase(AbilityConstants.Wisdom)]
        [TestCase(AbilityConstants.Charisma)]
        public void Map_FromString_ReturnsSelection_OneAbility(string ability)
        {
            var data = BuildData();
            data[abilityIndices[ability]] = "13";

            var expected = BuildSelection();
            expected.RequiredAbilities[ability] = 13;

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [TestCase(AbilityConstants.Strength)]
        [TestCase(AbilityConstants.Constitution)]
        [TestCase(AbilityConstants.Dexterity)]
        [TestCase(AbilityConstants.Intelligence)]
        [TestCase(AbilityConstants.Wisdom)]
        [TestCase(AbilityConstants.Charisma)]
        public void Map_FromSelection_ReturnsString_OneAbility(string ability)
        {
            var newSelection = BuildSelection();
            newSelection.RequiredAbilities[ability] = 13;

            var expected = BuildData();
            expected[abilityIndices[ability]] = "13";

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [Test]
        public void Map_FromString_ReturnsSelection_TwoAbilities()
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.DexterityIndex] = "13";
            data[DataIndexConstants.AdditionalFeatData.WisdomIndex] = "15";

            var expected = BuildSelection();
            expected.RequiredAbilities[AbilityConstants.Dexterity] = 13;
            expected.RequiredAbilities[AbilityConstants.Wisdom] = 15;

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [Test]
        public void Map_FromSelection_ReturnsString_TwoAbilities()
        {
            var newSelection = BuildSelection();
            newSelection.RequiredAbilities[AbilityConstants.Dexterity] = 13;
            newSelection.RequiredAbilities[AbilityConstants.Wisdom] = 15;

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.DexterityIndex] = "13";
            expected[DataIndexConstants.AdditionalFeatData.WisdomIndex] = "15";

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromString_ReturnsSelection_CanBeTakenMultipleTimes(bool canBeTakenMultipleTimes)
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = canBeTakenMultipleTimes.ToString();

            var expected = BuildSelection();
            expected.CanBeTakenMultipleTimes = canBeTakenMultipleTimes;

            var newSelection = AdditionalFeatDataSelection.Map(data);
            AssertSelection(newSelection, expected);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromSelection_ReturnsString_CanBeTakenMultipleTimes(bool canBeTakenMultipleTimes)
        {
            var newSelection = BuildSelection();
            newSelection.CanBeTakenMultipleTimes = canBeTakenMultipleTimes;

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = canBeTakenMultipleTimes.ToString();

            var data = AdditionalFeatDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = BuildData();
            data[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = "feat 2#focus 2";
            data[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = "skill 2##4";
            data[DataIndexConstants.AdditionalFeatData.WisdomIndex] = "13";
            data[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = "class 2#4";
            data[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = "True";

            var expected = BuildSelection();
            expected.RequiredFeats = BuildRequiredFeats(["feat 2", "focus 2"]);
            expected.RequiredSkills = BuildRequiredSkills(["skill 2", "4"]);
            expected.RequiredAbilities[AbilityConstants.Wisdom] = 13;
            expected.RequiredCharacterClasses = BuildRequiredClasses(["class 2", "4"]);
            expected.CanBeTakenMultipleTimes = true;

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, expected);
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = BuildSelection();
            newSelection.RequiredFeats = BuildRequiredFeats(["feat 2", "focus 2"]);
            newSelection.RequiredSkills = BuildRequiredSkills(["skill 2", "4"]);
            newSelection.RequiredAbilities[AbilityConstants.Wisdom] = 13;
            newSelection.RequiredCharacterClasses = BuildRequiredClasses(["class 2", "4"]);
            newSelection.CanBeTakenMultipleTimes = true;

            var expected = BuildData();
            expected[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = "feat 2#focus 2";
            expected[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = "skill 2##4";
            expected[DataIndexConstants.AdditionalFeatData.WisdomIndex] = "13";
            expected[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = "class 2#4";
            expected[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = "True";

            var data = selection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(expected));
        }

        [Test]
        public void ImmutableRequirementsMetIfNoRequirements()
        {
            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MutableRequirementsMetIfFeatNotAlreadySelected()
        {
            feats.Add(new Feat());
            feats[0].Name = "other feat";
            selection.Feat = "feat";

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MutableRequirementsNotMetIfFeatAlreadySelected()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            selection.Feat = "feat";

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void MutableRequirementsMetIfFeatAlreadySelectedWithFocus()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            feats[0].Foci = new[] { "focus" };
            selection.Feat = "feat";
            selection.FocusType = "focus type";

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MutableRequirementsNotMetIfFeatAlreadySelectedWithFocusOfAll()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            feats[0].Foci = new[] { FeatConstants.Foci.All };
            selection.Feat = "feat";
            selection.FocusType = "focus type";

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void MutableRequirementsMetIfFeatAlreadySelectedAndCanBeTakenMultipleTimes()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            feats[0].CanBeTakenMultipleTimes = true;
            selection.Feat = "feat";
            selection.CanBeTakenMultipleTimes = true;

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MutableRequirementsMetIfNoRequirements()
        {
            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void BaseAttackRequirementNotMet()
        {
            selection.RequiredBaseAttack = 2;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.False);
        }

        [Test]
        public void StatRequirementsNotMet()
        {
            selection.RequiredAbilities["stat"] = 16;
            stats["stat"].Value = 15;
            stats["other stat"] = new Ability("other stat")
            {
                Value = 157
            };
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.False);
        }

        [Test]
        public void SkillRequirementsNotMet()
        {
            selection.RequiredSkills = [new RequiredSkillDataSelection { Skill = "skill", Ranks = 5 }];
            skills.Add(new Skill("skill", stats["stat"], 10));
            skills.Add(new Skill("other skill", stats["stat"], 10));
            skills[0].Ranks = 9;
            skills[0].ClassSkill = false;
            skills[1].Ranks = 10;
            skills[1].ClassSkill = false;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.False);
        }

        [Test]
        public void AnyRequiredSkillWithSufficientRanksMeetRequirement()
        {
            selection.RequiredSkills =
            [
                new RequiredSkillDataSelection { Skill = "skill", Ranks = 5 },
                new RequiredSkillDataSelection { Skill = "other skill", Ranks = 1 }
            ];

            skills.Add(new Skill("skill", stats["stat"], 10));
            skills.Add(new Skill("other skill", stats["stat"], 10));
            skills[0].Ranks = 4;
            skills[0].ClassSkill = true;
            skills[1].Ranks = 1;
            skills[1].ClassSkill = true;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MeetSkillRequirementOf0Ranks()
        {
            selection.RequiredSkills = new[] { new RequiredSkillDataSelection { Skill = "skill", Ranks = 0 } };
            skills.Add(new Skill("skill", stats["stat"], 10));
            skills[0].ClassSkill = false;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.True);
        }

        [Test]
        public void ClassNameRequirementsNotMet()
        {
            selection.RequiredCharacterClasses["class name"] = 1;
            selection.RequiredCharacterClasses["other class name"] = 2;
            characterClass.Name = "different class name";
            characterClass.Level = 3;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.False);
        }

        [Test]
        public void ClassLevelRequirementsNotMet()
        {
            selection.RequiredCharacterClasses["class name"] = 1;
            selection.RequiredCharacterClasses["other class name"] = 2;
            characterClass.Name = "other class name";
            characterClass.Level = 1;
            baseAttack.BaseBonus = 1;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.False);
        }

        [Test]
        public void AllImmutableRequirementsMet()
        {
            selection.RequiredBaseAttack = 2;

            selection.RequiredAbilities["stat"] = 16;
            stats["stat"] = new Ability("stat");
            stats["stat"].Value = 16;
            stats["other stat"] = new Ability("other stat");
            stats["other stat"].Value = 15;

            selection.RequiredSkills = new[]
            {
                new RequiredSkillDataSelection { Skill = "class skill", Ranks = 5 },
                new RequiredSkillDataSelection { Skill = "cross-class skill", Ranks = 5 }
            };

            skills.Add(new Skill("class skill", stats["stat"], 10));
            skills.Add(new Skill("other class skill", stats["stat"], 10));
            skills.Add(new Skill("cross-class skill", stats["stat"], 10));
            skills.Add(new Skill("other cross-class skill", stats["stat"], 10));

            skills[0].Ranks = 10;
            skills[0].ClassSkill = false;
            skills[1].Ranks = 9;
            skills[1].ClassSkill = false;
            skills[2].Ranks = 5;
            skills[2].ClassSkill = true;
            skills[3].Ranks = 4;
            skills[3].ClassSkill = true;

            selection.RequiredCharacterClasses["class name"] = 1;
            characterClass.Name = "class name";
            characterClass.Level = 1;
            baseAttack.BaseBonus = 2;

            var met = selection.ImmutableRequirementsMet(baseAttack, stats, skills, characterClass);
            Assert.That(met, Is.True);
        }

        [Test]
        public void FeatRequirementsNotMet()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat" },
                new RequiredFeatDataSelection { Feat = "other required feat" }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void AllMutableRequirementsMet()
        {
            feats.Add(new Feat());
            feats.Add(new Feat());
            feats[0].Name = "feat";
            feats[1].Name = "other required feat";
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat" },
                new RequiredFeatDataSelection { Feat = "other required feat" }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void ExtraFeatDoNotMatter()
        {
            feats.Add(new Feat());
            feats.Add(new Feat());
            feats.Add(new Feat());
            feats[0].Name = "feat";
            feats[1].Name = "other required feat";
            feats[2].Name = "yet another feat";

            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat" },
                new RequiredFeatDataSelection { Feat = "other required feat" }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void WeaponProficiencyRequirementDoesNotAffectMutableRequirements()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void WithWeaponProficiencyRequirement_OtherRequirementsNotIgnored()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency },
                new RequiredFeatDataSelection { Feat = "feat" }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void WithWeaponProficiencyRequirement_OtherRequirementsAreHonored()
        {
            feats.Add(new Feat());
            feats[0].Name = "feat";
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency },
                new RequiredFeatDataSelection { Feat = "feat" }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void ShieldProficiencyIsNotIngoredForMutableRequirements()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = FeatConstants.ShieldProficiency }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void ShieldProficiencyIsHonoredForMutableRequirements()
        {
            feats.Add(new Feat());
            feats[0].Name = FeatConstants.ShieldProficiency;
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = FeatConstants.ShieldProficiency }
            };

            var met = selection.MutableRequirementsMet(feats);
            Assert.That(met, Is.True);
        }
    }
}