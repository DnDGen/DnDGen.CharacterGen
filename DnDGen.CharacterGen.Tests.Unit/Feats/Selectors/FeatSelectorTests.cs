using DnDGen.CharacterGen.Feats.Selectors;
using DnDGen.CharacterGen.Selectors;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit.Feats.Selectors
{
    [TestFixture]
    public class FeatSelectorTests
    {
        private IFeatsSelector featsSelector;
        private Mock<ICollectionSelector> mockCollectionsSelector;
        private Mock<IAdjustmentsSelector> mockAdjustmentsSelector;
        private Mock<ICollectionDataSelector<CharacterClassFeatDataSelection>> mockClassFeatDataSelector;
        private Mock<ICollectionDataSelector<RacialFeatDataSelection>> mockRacialFeatDataSelector;
        private Dictionary<string, IEnumerable<string>> additionalFeatsData;

        [SetUp]
        public void Setup()
        {
            mockCollectionsSelector = new Mock<ICollectionSelector>();
            mockAdjustmentsSelector = new Mock<IAdjustmentsSelector>();
            mockClassFeatDataSelector = new Mock<ICollectionDataSelector<CharacterClassFeatDataSelection>>();
            mockRacialFeatDataSelector = new Mock<ICollectionDataSelector<RacialFeatDataSelection>>();
            featsSelector = new FeatsSelector(
                mockCollectionsSelector.Object,
                mockAdjustmentsSelector.Object,
                mockClassFeatDataSelector.Object,
                mockRacialFeatDataSelector.Object);

            additionalFeatsData = new Dictionary<string, IEnumerable<string>>();

            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, It.IsAny<string>(), It.IsAny<string>())).Returns(Enumerable.Empty<string>());
            mockAdjustmentsSelector.Setup(s => s.SelectAllFrom(It.IsAny<string>())).Returns(new Dictionary<string, int>());
            mockCollectionsSelector.Setup(s => s.SelectAllFrom(Config.Name, TableNameConstants.Set.Collection.AdditionalFeatData)).Returns(additionalFeatsData);
        }

        [Test]
        public void GetNoRacialFeats()
        {
            var racialFeatTableName = string.Format(TableNameConstants.Formattable.Collection.RACEFeatData, "race");
            mockRacialFeatDataSelector
                .Setup(s => s.SelectAllFrom(Config.Name, racialFeatTableName))
                .Returns(new Dictionary<string, IEnumerable<RacialFeatDataSelection>>());

            var racialFeats = featsSelector.SelectRacial("race");
            Assert.That(racialFeats, Is.Empty);
        }

        [Test]
        public void GetRacialFeat()
        {
            var racialFeat = new RacialFeatDataSelection { Feat = "racial feat 1" };
            var racialFeatTableName = string.Format(TableNameConstants.Formattable.Collection.RACEFeatData, "race");
            mockRacialFeatDataSelector
                .Setup(s => s.SelectAllFrom(Config.Name, racialFeatTableName))
                .Returns(new Dictionary<string, IEnumerable<RacialFeatDataSelection>>
                {
                    ["racial feat id 1"] = [racialFeat],
                });

            var racialFeats = featsSelector.SelectRacial("race");
            Assert.That(racialFeats, Is.EqualTo(new[] { racialFeat }));
        }

        [Test]
        public void GetDifferentRacialFeatsWithSameName()
        {
            var racialFeat1 = new RacialFeatDataSelection { Feat = "racial feat 1", FocusType = "focus 1" };
            var racialFeat2 = new RacialFeatDataSelection { Feat = "racial feat 1", FocusType = "focus 2" };
            var racialFeatTableName = string.Format(TableNameConstants.Formattable.Collection.RACEFeatData, "race");
            mockRacialFeatDataSelector
                .Setup(s => s.SelectAllFrom(Config.Name, racialFeatTableName))
                .Returns(new Dictionary<string, IEnumerable<RacialFeatDataSelection>>
                {
                    ["racial feat id 1"] = [racialFeat1],
                    ["racial feat id 2"] = [racialFeat2],
                });

            var racialFeats = featsSelector.SelectRacial("race");
            Assert.That(racialFeats, Is.EqualTo(new[] { racialFeat1, racialFeat2 }));
        }

        [Test]
        public void GetClassFeats()
        {
            var classFeat1 = new CharacterClassFeatDataSelection { Feat = "class feat 1" };
            var classFeat2 = new CharacterClassFeatDataSelection { Feat = "class feat 2" };
            var classFeatTableName = string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, "class name");
            mockClassFeatDataSelector
                .Setup(s => s.SelectAllFrom(Config.Name, classFeatTableName))
                .Returns(new Dictionary<string, IEnumerable<CharacterClassFeatDataSelection>>
                {
                    ["class feat id 1"] = [classFeat1],
                    ["class feat id 2"] = [classFeat2],
                });

            var classFeats = featsSelector.SelectClass("class name");
            Assert.That(classFeats, Is.EqualTo(new[] { classFeat1, classFeat2 }));
        }

        [Test]
        public void GetDifferentClassFeatsWithSameName()
        {
            var classFeat1 = new CharacterClassFeatDataSelection { Feat = "class feat 1", MinimumLevel = 1 };
            var classFeat2 = new CharacterClassFeatDataSelection { Feat = "class feat 1", MinimumLevel = 5 };
            var classFeatTableName = string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, "class name");
            mockClassFeatDataSelector
                .Setup(s => s.SelectAllFrom(Config.Name, classFeatTableName))
                .Returns(new Dictionary<string, IEnumerable<CharacterClassFeatDataSelection>>
                {
                    ["class feat id 1"] = [classFeat1],
                    ["class feat id 2"] = [classFeat2],
                });

            var classFeats = featsSelector.SelectClass("class name");
            Assert.That(classFeats, Is.EqualTo(new[] { classFeat1, classFeat2 }));
        }

        [Test]
        public void GetAdditionalFeats()
        {
            additionalFeatsData["additional feat 1"] = BuildAdditionalFeatData(string.Empty, 0, string.Empty, 9266, 42);
            additionalFeatsData["additional feat 2"] = BuildAdditionalFeatData("focus", 9266, "occasionally", 0, 0);

            var featRequirements = new Dictionary<string, IEnumerable<string>>();
            featRequirements["additional feat 1"] = new[] { "feat 1", "feat 2/focus" };
            mockCollectionsSelector.Setup(s => s.SelectAllFrom(Config.Name, TableNameConstants.Set.Collection.RequiredFeats)).Returns(featRequirements);

            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.HasClassRequirements))
                .Returns(new[] { "additional feat 1" });
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.HasSkillRequirements))
                .Returns(new[] { "additional feat 2" });
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.HasAbilityRequirements))
                .Returns(new[] { "additional feat 2" });

            var feat1ClassRequirements = new Dictionary<string, int>();
            feat1ClassRequirements["class 1"] = 3;
            feat1ClassRequirements["class 3"] = 5;

            var tableName = string.Format(TableNameConstants.Formattable.Adjustments.FEATClassRequirements, "additional feat 1");
            mockAdjustmentsSelector.Setup(s => s.SelectAllFrom(tableName)).Returns(feat1ClassRequirements);

            var feat2SkillRankRequirements = new Dictionary<string, int>();
            feat2SkillRankRequirements["skill 1"] = 0;
            feat2SkillRankRequirements["skill 2"] = 4;

            tableName = string.Format(TableNameConstants.Formattable.Adjustments.FEATSkillRankRequirements, "additional feat 2");
            mockAdjustmentsSelector.Setup(s => s.SelectAllFrom(tableName)).Returns(feat2SkillRankRequirements);

            var feat2StatRequirements = new Dictionary<string, int>();
            feat2StatRequirements["stat 1"] = 13;
            feat2StatRequirements["stat 2"] = 16;

            tableName = string.Format(TableNameConstants.Formattable.Adjustments.FEATAbilityRequirements, "additional feat 2");
            mockAdjustmentsSelector.Setup(s => s.SelectAllFrom(tableName)).Returns(feat2StatRequirements);

            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.TakenMultipleTimes))
                .Returns(new[] { "additional feat 2", "additional feat 3" });

            var additionalFeats = featsSelector.SelectAdditional();
            Assert.That(additionalFeats.Count(), Is.EqualTo(2));

            var first = additionalFeats.First();
            var last = additionalFeats.Last();

            Assert.That(first.Feat, Is.EqualTo("additional feat 1"));
            Assert.That(first.Power, Is.EqualTo(42));
            Assert.That(first.Frequency.Quantity, Is.EqualTo(0));
            Assert.That(first.Frequency.TimePeriod, Is.Empty);
            Assert.That(first.RequiredBaseAttack, Is.EqualTo(9266));
            Assert.That(first.RequiredCharacterClasses["class 1"], Is.EqualTo(3));
            Assert.That(first.RequiredCharacterClasses["class 3"], Is.EqualTo(5));
            Assert.That(first.RequiredCharacterClasses.Count, Is.EqualTo(2));
            Assert.That(first.CanBeTakenMultipleTimes, Is.False);

            var firstRequirement = first.RequiredFeats.First();
            var lastRequirement = first.RequiredFeats.Last();
            Assert.That(firstRequirement.Feat, Is.EqualTo("feat 1"));
            Assert.That(firstRequirement.Focus, Is.Empty);
            Assert.That(lastRequirement.Feat, Is.EqualTo("feat 2"));
            Assert.That(lastRequirement.Focus, Is.EqualTo("focus"));
            Assert.That(first.RequiredFeats.Count(), Is.EqualTo(2));

            Assert.That(first.RequiredSkills, Is.Empty);
            Assert.That(first.RequiredAbilities, Is.Empty);
            Assert.That(first.FocusType, Is.Empty);

            Assert.That(last.Feat, Is.EqualTo("additional feat 2"));
            Assert.That(last.Power, Is.EqualTo(0));
            Assert.That(last.Frequency.Quantity, Is.EqualTo(9266));
            Assert.That(last.Frequency.TimePeriod, Is.EqualTo("occasionally"));
            Assert.That(last.RequiredBaseAttack, Is.EqualTo(0));
            Assert.That(last.RequiredCharacterClasses, Is.Empty);
            Assert.That(last.RequiredFeats, Is.Empty);
            Assert.That(last.CanBeTakenMultipleTimes, Is.True);

            var requiredSkills = last.RequiredSkills.ToArray();
            Assert.That(requiredSkills[0].Skill, Is.EqualTo("skill 1"));
            Assert.That(requiredSkills[0].Ranks, Is.EqualTo(0));
            Assert.That(requiredSkills[0].Focus, Is.Empty);
            Assert.That(requiredSkills[1].Skill, Is.EqualTo("skill 2"));
            Assert.That(requiredSkills[1].Ranks, Is.EqualTo(4));
            Assert.That(requiredSkills[1].Focus, Is.Empty);
            Assert.That(requiredSkills.Length, Is.EqualTo(2));

            Assert.That(last.RequiredSkills.Count, Is.EqualTo(2));
            Assert.That(last.RequiredAbilities["stat 1"], Is.EqualTo(13));
            Assert.That(last.RequiredAbilities["stat 2"], Is.EqualTo(16));
            Assert.That(last.RequiredAbilities.Count, Is.EqualTo(2));
            Assert.That(last.FocusType, Is.EqualTo("focus"));
        }

        private IEnumerable<string> BuildAdditionalFeatData(string focus, int frequencyQuantity, string frequencyTimePeriod, int baseAttack, int power)
        {
            var data = new List<string>(5);
            while (data.Count < data.Capacity)
                data.Add(string.Empty);

            data[DataIndexConstants.AdditionalFeatData.BaseAttackRequirementIndex] = baseAttack.ToString();
            data[DataIndexConstants.AdditionalFeatData.FocusTypeIndex] = focus;
            data[DataIndexConstants.AdditionalFeatData.FrequencyQuantityIndex] = frequencyQuantity.ToString();
            data[DataIndexConstants.AdditionalFeatData.FrequencyTimePeriodIndex] = frequencyTimePeriod;
            data[DataIndexConstants.AdditionalFeatData.PowerIndex] = power.ToString();

            return data;
        }

        [Test]
        public void GetAdditionalFeatsWithRequiredSkillWithFocus()
        {
            additionalFeatsData["additional feat"] = BuildAdditionalFeatData(string.Empty, 0, string.Empty, 0, 0);

            var featRequirements = new Dictionary<string, IEnumerable<string>>();
            featRequirements["additional feat"] = Enumerable.Empty<string>();
            mockCollectionsSelector.Setup(s => s.SelectAllFrom(Config.Name, TableNameConstants.Set.Collection.RequiredFeats)).Returns(featRequirements);

            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.HasSkillRequirements))
                .Returns(new[] { "additional feat" });

            var skillRankRequirements = new Dictionary<string, int>();
            skillRankRequirements["skill 1"] = 0;
            skillRankRequirements["skill 2/focus"] = 4;

            var tableName = string.Format(TableNameConstants.Formattable.Adjustments.FEATSkillRankRequirements, "additional feat");
            mockAdjustmentsSelector.Setup(s => s.SelectAllFrom(tableName)).Returns(skillRankRequirements);

            var additionalFeats = featsSelector.SelectAdditional();
            var featSelection = additionalFeats.Single();
            Assert.That(featSelection.Feat, Is.EqualTo("additional feat"));

            var requiredSkills = featSelection.RequiredSkills.ToArray();
            Assert.That(requiredSkills[0].Skill, Is.EqualTo("skill 1"));
            Assert.That(requiredSkills[0].Ranks, Is.EqualTo(0));
            Assert.That(requiredSkills[0].Focus, Is.Empty);
            Assert.That(requiredSkills[1].Skill, Is.EqualTo("skill 2"));
            Assert.That(requiredSkills[1].Ranks, Is.EqualTo(4));
            Assert.That(requiredSkills[1].Focus, Is.EqualTo("focus"));
            Assert.That(requiredSkills.Length, Is.EqualTo(2));
        }
    }
}