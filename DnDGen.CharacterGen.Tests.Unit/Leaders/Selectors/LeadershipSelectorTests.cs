using DnDGen.CharacterGen.Leaders.Selectors;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit.Leaders.Selectors
{
    [TestFixture]
    public class LeadershipSelectorTests
    {
        private ILeadershipSelector leadershipSelector;
        private Mock<ICollectionTypeAndAmountSelector> mockTypeAndAmountSelector;

        [SetUp]
        public void Setup()
        {
            mockTypeAndAmountSelector = new Mock<ICollectionTypeAndAmountSelector>();
            leadershipSelector = new LeadershipSelector(mockTypeAndAmountSelector.Object);

            var followers = new Dictionary<string, Dictionary<string, int>>
            {
                ["2"] = new() { [GroupConstants.Cohort] = 1, ["1"] = 0, ["2"] = 0, ["3"] = 0, ["4"] = 0, ["5"] = 0, ["6"] = 0 },
                ["3"] = new() { [GroupConstants.Cohort] = 2, ["1"] = 3, ["2"] = 2, ["3"] = 1, ["4"] = 0, ["5"] = 0, ["6"] = 0 },
                ["4"] = new() { [GroupConstants.Cohort] = 3, ["1"] = 4, ["2"] = 3, ["3"] = 3, ["4"] = 2, ["5"] = 2, ["6"] = 1 },
            };

            mockTypeAndAmountSelector
                .Setup(s => s.SelectAllFrom(Config.Name, TableNameConstants.Set.Adjustments.Followers))
                .Returns(() => followers.ToDictionary(kvp => kvp.Key, kvp => TypesAndAmounts.BuildTypes(kvp.Value)));
        }

        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 3)]
        public void ReturnCohortLevelFromTable(int leadershipScore, int cohortLevel)
        {
            var level = leadershipSelector.SelectCohortLevelFor(leadershipScore);
            Assert.That(level, Is.EqualTo(cohortLevel));
        }

        [Test]
        public void IfCohortLeadershipScoreIsHigherThanMax_ReturnMax()
        {
            var level = leadershipSelector.SelectCohortLevelFor(5);
            Assert.That(level, Is.EqualTo(3));
        }

        [Test]
        public void IfCohortLeadershipScoreIsLowerThanMin_Return0()
        {
            var level = leadershipSelector.SelectCohortLevelFor(1);
            Assert.That(level, Is.EqualTo(0));
        }

        [TestCase(2, 0, 0, 0, 0, 0, 0)]
        [TestCase(3, 3, 2, 1, 0, 0, 0)]
        [TestCase(4, 4, 3, 3, 2, 2, 1)]
        public void ReturnFollowerQuantities(int leadershipScore, int level1, int level2, int level3, int level4, int level5, int level6)
        {
            var followerQuantities = leadershipSelector.SelectFollowerQuantitiesFor(leadershipScore);
            Assert.That(followerQuantities.Level1, Is.EqualTo(level1));
            Assert.That(followerQuantities.Level2, Is.EqualTo(level2));
            Assert.That(followerQuantities.Level3, Is.EqualTo(level3));
            Assert.That(followerQuantities.Level4, Is.EqualTo(level4));
            Assert.That(followerQuantities.Level5, Is.EqualTo(level5));
            Assert.That(followerQuantities.Level6, Is.EqualTo(level6));
        }

        [Test]
        public void IfFollowerLeadershipScoreIsHigherThanMax_ReturnMax()
        {
            var followerQuantities = leadershipSelector.SelectFollowerQuantitiesFor(5);
            Assert.That(followerQuantities.Level1, Is.EqualTo(4));
            Assert.That(followerQuantities.Level2, Is.EqualTo(3));
            Assert.That(followerQuantities.Level3, Is.EqualTo(3));
            Assert.That(followerQuantities.Level4, Is.EqualTo(2));
            Assert.That(followerQuantities.Level5, Is.EqualTo(2));
            Assert.That(followerQuantities.Level6, Is.EqualTo(1));
        }

        [Test]
        public void IfFollowerLeadershipScoreIsLowerThanMin_ReturnAll0()
        {
            var followerQuantities = leadershipSelector.SelectFollowerQuantitiesFor(1);
            Assert.That(followerQuantities.Level1, Is.EqualTo(0));
            Assert.That(followerQuantities.Level2, Is.EqualTo(0));
            Assert.That(followerQuantities.Level3, Is.EqualTo(0));
            Assert.That(followerQuantities.Level4, Is.EqualTo(0));
            Assert.That(followerQuantities.Level5, Is.EqualTo(0));
            Assert.That(followerQuantities.Level6, Is.EqualTo(0));
        }
    }
}
