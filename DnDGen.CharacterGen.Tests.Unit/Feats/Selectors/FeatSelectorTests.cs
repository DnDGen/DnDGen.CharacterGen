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
        private Mock<ICollectionDataSelector<CharacterClassFeatDataSelection>> mockClassFeatDataSelector;
        private Mock<ICollectionDataSelector<RacialFeatDataSelection>> mockRacialFeatDataSelector;
        private Mock<ICollectionDataSelector<AdditionalFeatDataSelection>> mockAdditionalFeatDataSelector;

        [SetUp]
        public void Setup()
        {
            mockClassFeatDataSelector = new Mock<ICollectionDataSelector<CharacterClassFeatDataSelection>>();
            mockRacialFeatDataSelector = new Mock<ICollectionDataSelector<RacialFeatDataSelection>>();
            mockAdditionalFeatDataSelector = new Mock<ICollectionDataSelector<AdditionalFeatDataSelection>>();
            featsSelector = new FeatsSelector(
                mockClassFeatDataSelector.Object,
                mockRacialFeatDataSelector.Object,
                mockAdditionalFeatDataSelector.Object);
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
        public void GetNoAdditionalFeats()
        {
            mockAdditionalFeatDataSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.AdditionalFeatData, GroupConstants.All))
                .Returns([]);

            var additionalFeats = featsSelector.SelectAdditional();
            Assert.That(additionalFeats, Is.Empty);
        }

        [Test]
        public void GetAdditionalFeat()
        {
            var additionalFeat = new AdditionalFeatDataSelection { Feat = "additional feat 1" };
            mockAdditionalFeatDataSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.AdditionalFeatData, GroupConstants.All))
                .Returns([additionalFeat]);

            var additionalFeats = featsSelector.SelectAdditional();
            Assert.That(additionalFeats, Is.EqualTo(new[] { additionalFeat }));
        }

        [Test]
        public void GetAdditionalFeats()
        {
            var additionalFeat1 = new AdditionalFeatDataSelection { Feat = "additional feat 1" };
            var additionalFeat2 = new AdditionalFeatDataSelection { Feat = "additional feat 2" };
            mockAdditionalFeatDataSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.AdditionalFeatData, GroupConstants.All))
                .Returns([additionalFeat1, additionalFeat2]);

            var additionalFeats = featsSelector.SelectAdditional();
            Assert.That(additionalFeats, Is.EqualTo(new[] { additionalFeat1, additionalFeat2 }));
        }
    }
}