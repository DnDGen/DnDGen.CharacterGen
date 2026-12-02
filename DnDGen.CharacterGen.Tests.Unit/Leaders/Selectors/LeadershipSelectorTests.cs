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
                [LeadershipSelector.MinimumScore.ToString()] = new() { [GroupConstants.Cohort] = 1, ["1"] = 0, ["2"] = 0, ["3"] = 0, ["4"] = 0, ["5"] = 0, ["6"] = 0 },
                ["12"] = new() { [GroupConstants.Cohort] = 2, ["1"] = 3, ["2"] = 2, ["3"] = 1, ["4"] = 0, ["5"] = 0, ["6"] = 0 },
                [LeadershipSelector.MaximumScore.ToString()] = new() { [GroupConstants.Cohort] = 3, ["1"] = 4, ["2"] = 3, ["3"] = 3, ["4"] = 2, ["5"] = 2, ["6"] = 1 },
            };

            mockTypeAndAmountSelector
                .Setup(s => s.IsCollection(Config.Name, TableNameConstants.Set.Adjustments.Followers, It.IsAny<string>()))
                .Returns((string _, string _, string score) => followers.ContainsKey(score));
            mockTypeAndAmountSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Adjustments.Followers, It.IsAny<string>()))
                .Returns((string _, string _, string score) => TypesAndAmounts.BuildTypes(followers[score]));
        }

        [Test]
        public void MinimumScoreIs1()
        {
            Assert.That(LeadershipSelector.MinimumScore, Is.EqualTo(1));
        }

        [Test]
        public void MaximumScoreIs25()
        {
            Assert.That(LeadershipSelector.MaximumScore, Is.EqualTo(25));
        }

        [TestCase(LeadershipSelector.MinimumScore, 1)]
        [TestCase(12, 2)]
        [TestCase(LeadershipSelector.MaximumScore, 3)]
        public void ReturnCohortLevelFromTable(int leadershipScore, int cohortLevel)
        {
            var level = leadershipSelector.SelectCohortLevelFor(leadershipScore);
            Assert.That(level, Is.EqualTo(cohortLevel));
        }

        [TestCase(LeadershipSelector.MaximumScore + 1)]
        [TestCase(LeadershipSelector.MaximumScore + 10)]
        public void IfCohortLeadershipScoreIsHigherThanMax_ReturnMax(int leadershipScore)
        {
            var level = leadershipSelector.SelectCohortLevelFor(leadershipScore);
            Assert.That(level, Is.EqualTo(3));
        }

        [TestCase(LeadershipSelector.MinimumScore - 1)]
        [TestCase(LeadershipSelector.MinimumScore - 10)]
        public void IfCohortLeadershipScoreIsLowerThanMin_Return0(int leadershipScore)
        {
            var level = leadershipSelector.SelectCohortLevelFor(leadershipScore);
            Assert.That(level, Is.EqualTo(0));
        }

        [TestCase(LeadershipSelector.MinimumScore, 0, 0, 0, 0, 0, 0)]
        [TestCase(12, 3, 2, 1, 0, 0, 0)]
        [TestCase(LeadershipSelector.MaximumScore, 4, 3, 3, 2, 2, 1)]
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

        [TestCase(LeadershipSelector.MaximumScore + 1)]
        [TestCase(LeadershipSelector.MaximumScore + 10)]
        public void IfFollowerLeadershipScoreIsHigherThanMax_ReturnMax(int leadershipScore)
        {
            var followerQuantities = leadershipSelector.SelectFollowerQuantitiesFor(leadershipScore);
            Assert.That(followerQuantities.Level1, Is.EqualTo(4));
            Assert.That(followerQuantities.Level2, Is.EqualTo(3));
            Assert.That(followerQuantities.Level3, Is.EqualTo(3));
            Assert.That(followerQuantities.Level4, Is.EqualTo(2));
            Assert.That(followerQuantities.Level5, Is.EqualTo(2));
            Assert.That(followerQuantities.Level6, Is.EqualTo(1));
        }

        [TestCase(LeadershipSelector.MinimumScore - 1)]
        [TestCase(LeadershipSelector.MinimumScore - 10)]
        public void IfFollowerLeadershipScoreIsLowerThanMin_ReturnAll0(int leadershipScore)
        {
            var followerQuantities = leadershipSelector.SelectFollowerQuantitiesFor(leadershipScore);
            Assert.That(followerQuantities.Level1, Is.EqualTo(0));
            Assert.That(followerQuantities.Level2, Is.EqualTo(0));
            Assert.That(followerQuantities.Level3, Is.EqualTo(0));
            Assert.That(followerQuantities.Level4, Is.EqualTo(0));
            Assert.That(followerQuantities.Level5, Is.EqualTo(0));
            Assert.That(followerQuantities.Level6, Is.EqualTo(0));
        }

        [TestCase(LeadershipSelector.MinimumScore - 1)]
        [TestCase(12)]
        [TestCase(LeadershipSelector.MaximumScore + 1)]
        public void FollowersAreReadOneScoreAtATime(int leadershipScore)
        {
            leadershipSelector.SelectFollowerQuantitiesFor(leadershipScore);
            leadershipSelector.SelectCohortLevelFor(leadershipScore);

            mockTypeAndAmountSelector.Verify(s => s.SelectAllFrom(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
    }
}
