using DnDGen.CharacterGen.Abilities;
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
    public class RacialFeatDataSelectionTests
    {
        private RacialFeatDataSelection selection;
        private Race race;
        private Dictionary<string, Ability> stats;
        private List<Feat> feats;

        [SetUp]
        public void Setup()
        {
            selection = new RacialFeatDataSelection();
            race = new Race();
            stats = [];
            feats = [];

            stats["stat"] = new Ability("stat")
            {
                Value = 42
            };
        }

        [Test]
        public void SelectionIsInitialized()
        {
            Assert.That(selection.Feat, Is.Empty);
            Assert.That(selection.Power, Is.EqualTo(0));
            Assert.That(selection.MinimumHitDieRequirement, Is.EqualTo(0));
            Assert.That(selection.SizeRequirement, Is.Empty);
            Assert.That(selection.FocusType, Is.Empty);
            Assert.That(selection.Frequency, Is.Not.Null);
            Assert.That(selection.MaximumHitDieRequirement, Is.EqualTo(0));
            Assert.That(selection.MinimumAbilities, Is.Empty);
            Assert.That(selection.RandomFociQuantity, Is.Empty);
            Assert.That(selection.RequiredFeats, Is.Empty);
        }

        [Test]
        public void SectionCountIs12()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(12));
        }

        private static string[] BuildData(string minimumAbilities, int minimumAbilityValue, string requiredFeats)
        {
            var data = new string[12];
            data[DataIndexConstants.RacialFeatData.FeatNameIndex] = "feat 1";
            data[DataIndexConstants.RacialFeatData.SizeRequirementIndex] = "size 1";
            data[DataIndexConstants.RacialFeatData.MinimumHitDiceRequirementIndex] = "2";
            data[DataIndexConstants.RacialFeatData.PowerIndex] = "3";
            data[DataIndexConstants.RacialFeatData.FocusIndex] = "focus type 1";
            data[DataIndexConstants.RacialFeatData.FrequencyQuantityIndex] = "4";
            data[DataIndexConstants.RacialFeatData.FrequencyTimePeriodIndex] = "time period 1";
            data[DataIndexConstants.RacialFeatData.MaximumHitDiceRequirementIndex] = "5";
            data[DataIndexConstants.RacialFeatData.RequiredStatIndex] = minimumAbilities;
            data[DataIndexConstants.RacialFeatData.RequiredStatMinimumValueIndex] = minimumAbilityValue.ToString();
            data[DataIndexConstants.RacialFeatData.RandomFociQuantity] = "roll 1";
            data[DataIndexConstants.RacialFeatData.RequiredFeatsIndex] = requiredFeats;
            return data;
        }

        private static RacialFeatDataSelection BuildSelection(Dictionary<string, int> minimumAbilities, params RequiredFeatDataSelection[] requiredFeats)
        {
            return new RacialFeatDataSelection
            {
                Feat = "feat 1",
                SizeRequirement = "size 1",
                MinimumHitDieRequirement = 2,
                Power = 3,
                FocusType = "focus type 1",
                Frequency = new Frequency { Quantity = 4, TimePeriod = "time period 1" },
                MaximumHitDieRequirement = 5,
                MinimumAbilities = minimumAbilities,
                RandomFociQuantity = "roll 1",
                RequiredFeats = requiredFeats,
            };
        }

        private static void AssertSelection(RacialFeatDataSelection actual, Dictionary<string, int> minimumAbilities, params (string Feat, string Focus)[] requiredFeats)
        {
            Assert.That(actual.Feat, Is.EqualTo("feat 1"));
            Assert.That(actual.SizeRequirement, Is.EqualTo("size 1"));
            Assert.That(actual.MinimumHitDieRequirement, Is.EqualTo(2));
            Assert.That(actual.Power, Is.EqualTo(3));
            Assert.That(actual.FocusType, Is.EqualTo("focus type 1"));
            Assert.That(actual.Frequency.Quantity, Is.EqualTo(4));
            Assert.That(actual.Frequency.TimePeriod, Is.EqualTo("time period 1"));
            Assert.That(actual.MaximumHitDieRequirement, Is.EqualTo(5));
            Assert.That(actual.MinimumAbilities, Is.EqualTo(minimumAbilities));
            Assert.That(actual.RandomFociQuantity, Is.EqualTo("roll 1"));
            Assert.That(actual.RequiredFeats.Select(r => (r.Feat, r.Focus)), Is.EqualTo(requiredFeats));
        }

        private static Dictionary<string, int> BuildAbilities(int value, params string[] abilities)
        {
            return abilities.ToDictionary(a => a, a => value);
        }

        [TestCase("", 0)]
        [TestCase("ability 1", 6, "ability 1")]
        [TestCase("ability 1,ability 2", 6, "ability 1", "ability 2")]
        public void Map_FromString_ReturnsSelection_MinimumAbilities(string abilitiesData, int value, params string[] abilities)
        {
            var newSelection = RacialFeatDataSelection.Map(BuildData(abilitiesData, value, string.Empty));
            AssertSelection(newSelection, BuildAbilities(value, abilities));
        }

        [TestCase("", 0)]
        [TestCase("ability 1", 6, "ability 1")]
        [TestCase("ability 1,ability 2", 6, "ability 1", "ability 2")]
        public void Map_FromSelection_ReturnsString_MinimumAbilities(string abilitiesData, int value, params string[] abilities)
        {
            var data = RacialFeatDataSelection.Map(BuildSelection(BuildAbilities(value, abilities)));
            Assert.That(data, Is.EqualTo(BuildData(abilitiesData, value, string.Empty)));
        }

        [Test]
        public void Map_FromString_ReturnsSelection_NoRequiredFeats()
        {
            var newSelection = RacialFeatDataSelection.Map(BuildData(string.Empty, 0, string.Empty));
            AssertSelection(newSelection, []);
        }

        [Test]
        public void Map_FromString_ReturnsSelection_OneRequiredFeat()
        {
            var newSelection = RacialFeatDataSelection.Map(BuildData(string.Empty, 0, "feat 2#focus 2"));
            AssertSelection(newSelection, [], ("feat 2", "focus 2"));
        }

        [Test]
        public void Map_FromString_ReturnsSelection_TwoRequiredFeats()
        {
            var newSelection = RacialFeatDataSelection.Map(BuildData(string.Empty, 0, "feat 2#|feat 3#focus 3"));
            AssertSelection(newSelection, [], ("feat 2", string.Empty), ("feat 3", "focus 3"));
        }

        [Test]
        public void Map_FromSelection_ReturnsString_NoRequiredFeats()
        {
            var data = RacialFeatDataSelection.Map(BuildSelection([]));
            Assert.That(data, Is.EqualTo(BuildData(string.Empty, 0, string.Empty)));
        }

        [Test]
        public void Map_FromSelection_ReturnsString_OneRequiredFeat()
        {
            var data = RacialFeatDataSelection.Map(BuildSelection([], new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }));
            Assert.That(data, Is.EqualTo(BuildData(string.Empty, 0, "feat 2#focus 2")));
        }

        [Test]
        public void Map_FromSelection_ReturnsString_TwoRequiredFeats()
        {
            var data = RacialFeatDataSelection.Map(BuildSelection(
                [],
                new RequiredFeatDataSelection { Feat = "feat 2" },
                new RequiredFeatDataSelection { Feat = "feat 3", Focus = "focus 3" }));
            Assert.That(data, Is.EqualTo(BuildData(string.Empty, 0, "feat 2#|feat 3#focus 3")));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var newSelection = selection.MapTo(BuildData("ability 1", 6, "feat 2#focus 2"));
            AssertSelection(newSelection, BuildAbilities(6, "ability 1"), ("feat 2", "focus 2"));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var data = selection.MapFrom(BuildSelection(BuildAbilities(6, "ability 1"), new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }));
            Assert.That(data, Is.EqualTo(BuildData("ability 1", 6, "feat 2#focus 2")));
        }

        [Test]
        public void RequirementsMetIfNoRequirements()
        {
            var met = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementsNotMetIfWrongSize()
        {
            race.Size = "big";
            selection.SizeRequirement = "small";

            var met = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementsNotMetIfBelowHitDiceRange()
        {
            selection.MinimumHitDieRequirement = 3;

            var met = selection.RequirementsMet(race, 2, stats, feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementsNotMetIfAboveHitDiceRange()
        {
            selection.MaximumHitDieRequirement = 3;

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementsMetIfAboveMaximumOfZero()
        {
            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementsMetForMinimumHitDice()
        {
            selection.MinimumHitDieRequirement = 4;

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementsMetForMaximumHitDice()
        {
            selection.MaximumHitDieRequirement = 4;

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementsNotMetIfDoesNotHaveMinimumStat()
        {
            selection.MinimumAbilities["stat"] = 9266;

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementsMetIfAnyMinimumStatIsMet()
        {
            selection.MinimumAbilities["stat"] = 9266;
            selection.MinimumAbilities["stat 2"] = 600;

            stats["stat 2"] = new Ability("stat 2");
            stats["stat 2"].Value = 600;

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.True);
        }

        [Test]
        public void MetIfNoRequiredFeats()
        {
            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void MetWithAllRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };
            feats.Add(new Feat { Name = "feat 1" });
            feats.Add(new Feat { Name = "feat 2" });

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(requirementsMet, Is.True);
        }

        [Test]
        public void NotMetWithSomeRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };
            feats.Add(new Feat { Name = "feat 1" });

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void NotMetWithNoRequiredFeats()
        {
            selection.RequiredFeats = new[] { new RequiredFeatDataSelection { Feat = "feat 1" }, new RequiredFeatDataSelection { Feat = "feat 2" } };

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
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

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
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

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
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

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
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

            var requirementsMet = selection.RequirementsMet(race, 0, stats, feats);
            Assert.That(requirementsMet, Is.False);
        }

        [Test]
        public void AllRequirementsMet()
        {
            race.Size = "big";

            selection.SizeRequirement = race.Size;
            selection.MinimumHitDieRequirement = 3;
            selection.MaximumHitDieRequirement = 5;
            selection.MinimumAbilities["stat"] = 42;

            selection.RequiredFeats = new[]
            {
                new RequiredFeatDataSelection { Feat = "feat 1" },
                new RequiredFeatDataSelection { Feat = "feat 2", Focus = "focus 2" }
            };

            feats.Add(new Feat { Name = "feat 1" });
            feats.Add(new Feat { Name = "feat 2", Foci = new[] { "focus 2" } });

            var met = selection.RequirementsMet(race, 4, stats, feats);
            Assert.That(met, Is.True);
        }
    }
}