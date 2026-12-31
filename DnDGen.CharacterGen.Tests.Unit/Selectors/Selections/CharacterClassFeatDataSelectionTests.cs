using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class CharacterClassFeatDataSelectionTests
    {
        private CharacterClassFeatDataSelection selection;
        private CharacterClass characterClass;
        private Race race;
        private List<Feat> feats;

        [SetUp]
        public void Setup()
        {
            selection = new CharacterClassFeatDataSelection();
            characterClass = new CharacterClass();
            race = new Race();
            feats = [];
        }

        [Test]
        public void SelectionIsInitialized()
        {
            Assert.That(selection.Feat, Is.Empty);
            Assert.That(selection.FocusType, Is.Empty);
            Assert.That(selection.Frequency, Is.Not.Null);
            Assert.That(selection.MinimumLevel, Is.EqualTo(0));
            Assert.That(selection.RequiredFeats, Is.Empty);
            Assert.That(selection.Power, Is.EqualTo(0));
            Assert.That(selection.MaximumLevel, Is.EqualTo(0));
            Assert.That(selection.FrequencyQuantityAbility, Is.Empty);
            Assert.That(selection.SizeRequirement, Is.Empty);
            Assert.That(selection.AllowFocusOfAll, Is.False);
        }

        [Test]
        public void SectionCountIs11()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(11));
        }

        private static string[] BuildData(string requiredFeats, bool allowFocusOfAll = true)
        {
            var data = new string[11];
            data[DataIndexConstants.CharacterClassFeatData.FeatNameIndex] = "feat 1";
            data[DataIndexConstants.CharacterClassFeatData.MinimumLevelRequirementIndex] = "2";
            data[DataIndexConstants.CharacterClassFeatData.FocusTypeIndex] = "focus type 1";
            data[DataIndexConstants.CharacterClassFeatData.PowerIndex] = "3";
            data[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityIndex] = "4";
            data[DataIndexConstants.CharacterClassFeatData.FrequencyTimePeriodIndex] = "time period 1";
            data[DataIndexConstants.CharacterClassFeatData.MaximumLevelRequirementIndex] = "5";
            data[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityStatIndex] = "ability 1";
            data[DataIndexConstants.CharacterClassFeatData.SizeRequirementIndex] = "size 1";
            data[DataIndexConstants.CharacterClassFeatData.AllowFocusOfAllIndex] = allowFocusOfAll.ToString();
            data[DataIndexConstants.CharacterClassFeatData.RequiredFeatsIndex] = requiredFeats;
            return data;
        }

        private static CharacterClassFeatDataSelection BuildSelection(bool allowFocusOfAll, params RequiredFeatDataSelection[] requiredFeats)
        {
            return new CharacterClassFeatDataSelection
            {
                Feat = "feat 1",
                MinimumLevel = 2,
                FocusType = "focus type 1",
                Power = 3,
                Frequency = new Frequency { Quantity = 4, TimePeriod = "time period 1" },
                MaximumLevel = 5,
                FrequencyQuantityAbility = "ability 1",
                SizeRequirement = "size 1",
                AllowFocusOfAll = allowFocusOfAll,
                RequiredFeats = requiredFeats,
            };
        }

        private static void AssertSelection(CharacterClassFeatDataSelection actual, bool allowFocusOfAll, params (string Feat, string Focus)[] requiredFeats)
        {
            Assert.That(actual.Feat, Is.EqualTo("feat 1"));
            Assert.That(actual.MinimumLevel, Is.EqualTo(2));
            Assert.That(actual.FocusType, Is.EqualTo("focus type 1"));
            Assert.That(actual.Power, Is.EqualTo(3));
            Assert.That(actual.Frequency.Quantity, Is.EqualTo(4));
            Assert.That(actual.Frequency.TimePeriod, Is.EqualTo("time period 1"));
            Assert.That(actual.MaximumLevel, Is.EqualTo(5));
            Assert.That(actual.FrequencyQuantityAbility, Is.EqualTo("ability 1"));
            Assert.That(actual.SizeRequirement, Is.EqualTo("size 1"));
            Assert.That(actual.AllowFocusOfAll, Is.EqualTo(allowFocusOfAll));
            Assert.That(actual.RequiredFeats.Select(r => (r.Feat, r.Focus)), Is.EqualTo(requiredFeats));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromString_ReturnsSelection_NoRequiredFeats(bool allowFocusOfAll)
        {
            var newSelection = CharacterClassFeatDataSelection.Map(BuildData(string.Empty, allowFocusOfAll));
            AssertSelection(newSelection, allowFocusOfAll);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromString_ReturnsSelection_OneRequiredFeat(bool allowFocusOfAll)
        {
            var newSelection = CharacterClassFeatDataSelection.Map(BuildData("feat 2#focus 2", allowFocusOfAll));
            AssertSelection(newSelection, allowFocusOfAll, ("feat 2", "focus 2"));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromString_ReturnsSelection_TwoRequiredFeats(bool allowFocusOfAll)
        {
            var newSelection = CharacterClassFeatDataSelection.Map(BuildData("feat 2#|feat 3#focus 3", allowFocusOfAll));
            AssertSelection(newSelection, allowFocusOfAll, ("feat 2", string.Empty), ("feat 3", "focus 3"));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromSelection_ReturnsString_NoRequiredFeats(bool allowFocusOfAll)
        {
            var data = CharacterClassFeatDataSelection.Map(BuildSelection(allowFocusOfAll));
            Assert.That(data, Is.EqualTo(BuildData(string.Empty, allowFocusOfAll)));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromSelection_ReturnsString_OneRequiredFeat(bool allowFocusOfAll)
        {
            var data = CharacterClassFeatDataSelection.Map(BuildSelection(allowFocusOfAll, new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }));
            Assert.That(data, Is.EqualTo(BuildData("feat 2#focus 2", allowFocusOfAll)));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Map_FromSelection_ReturnsString_TwoRequiredFeats(bool allowFocusOfAll)
        {
            var data = CharacterClassFeatDataSelection.Map(BuildSelection(
                allowFocusOfAll,
                new RequiredFeatDataSelection { Feat = "feat 2" },
                new RequiredFeatDataSelection { Feat = "feat 3", Focus = "focus 3" }));
            Assert.That(data, Is.EqualTo(BuildData("feat 2#|feat 3#focus 3", allowFocusOfAll)));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var newSelection = selection.MapTo(BuildData("feat 2#focus 2"));
            AssertSelection(newSelection, true, ("feat 2", "focus 2"));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var data = selection.MapFrom(BuildSelection(true, new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }));
            Assert.That(data, Is.EqualTo(BuildData("feat 2#focus 2")));
        }

        [Test]
        public void CharacterLevelInBoundsMeetsRequirement([Range(2, 4)] int characterLevel)
        {
            characterClass.Level = characterLevel;
            selection.MaximumLevel = 4;
            selection.MinimumLevel = 2;

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [TestCase(1)]
        [TestCase(5)]
        public void CharacterLevelOutOfBoundsDoesNotMeetRequirement(int characterLevel)
        {
            characterClass.Level = characterLevel;
            selection.MaximumLevel = 4;
            selection.MinimumLevel = 2;

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void RequirementsMetWithNoMaximumLevel()
        {
            characterClass.Level = 5;
            selection.MinimumLevel = 2;

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void MetIfNoSizeRequirement()
        {
            race.Size = "size";

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void MetIfMatchingSizeRequirement()
        {
            race.Size = "size";
            selection.SizeRequirement = "size";

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void NotMetIfSizeRequirementDoesNotMatch()
        {
            race.Size = "size";
            selection.SizeRequirement = "other size";

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void MetIfNoRequiredFeats()
        {
            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void MetWithAllRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };
            feats.Add(new Feat { Name = "feat 1" });
            feats.Add(new Feat { Name = "feat 2" });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void NotMetWithSomeRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };
            feats.Add(new Feat { Name = "feat 1" });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void NotMetWithNoRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void MetWithAllRequiredFeatsAndFoci()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1", Focus = "focus 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1", Foci = new[] { "focus 1", "focus 3" } });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 4", "focus 2" } });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void MetWithExtraRequiredFeatsAndFoci()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1", Focus = "focus 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1", Foci = new[] { "focus 1", "focus 2" } });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 2", "focus 1", "focus 3" } });
            feats.Add(new Feat { Name = "feat 3" });
            feats.Add(new Feat { Name = "feat 4", Foci = new[] { "focus 4" } });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void NotMetWithSomeRequiredFeatsAndFoci()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1", Focus = "focus 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1", Foci = new[] { "focus 2" } });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 2", "focus 1" } });
            feats.Add(new Feat { Name = "feat 3", Foci = new[] { "focus 1" } });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void NotMetWithNoRequiredFeatsAndFoci()
        {
            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1", Focus = "focus 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1", Foci = new[] { "focus 2" } });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 1" } });
            feats.Add(new Feat { Name = "feat 3", Foci = new[] { "focus 1", "focus 2" } });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void AllRequirementsMet()
        {
            characterClass.Level = 3;
            race.Size = "size";
            selection.SizeRequirement = "size";
            selection.MaximumLevel = 4;
            selection.MinimumLevel = 2;

            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1" });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 2" } });

            var requirementsMet = selection.RequirementsMet(characterClass, race, feats);
            Assert.That(requirementsMet, Is.True);
        }
    }
}