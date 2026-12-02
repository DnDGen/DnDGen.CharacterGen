using DnDGen.CharacterGen.Leaders.Selectors;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Leadership
{
    [TestFixture]
    public class FollowersTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> followers;

        protected override string tableName => TableNameConstants.Set.Adjustments.Followers;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            followers = GetFollowers();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(followers.Keys);
        }

        [Test]
        public void MinimumScoreConstantMatchesTable()
        {
            var scores = table.Keys.Select(k => Convert.ToInt32(k));
            var minScore = scores.Min();
            Assert.That(LeadershipSelector.MinimumScore, Is.EqualTo(minScore));
        }

        [Test]
        public void MaximumScoreConstantMatchesTable()
        {
            var scores = table.Keys.Select(k => Convert.ToInt32(k));
            var maxScore = scores.Max();
            Assert.That(LeadershipSelector.MaximumScore, Is.EqualTo(maxScore));
        }

        [Test]
        public void ScoresRunFromMinimumToMaximum()
        {
            var scores = Enumerable
                .Range(LeadershipSelector.MinimumScore, LeadershipSelector.MaximumScore - LeadershipSelector.MinimumScore + 1)
                .Select(s => s.ToString());

            Assert.That(table.Keys, Is.EquivalentTo(scores));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        [TestCase(9)]
        [TestCase(10)]
        [TestCase(11)]
        [TestCase(12)]
        [TestCase(13)]
        [TestCase(14)]
        [TestCase(15)]
        [TestCase(16)]
        [TestCase(17)]
        [TestCase(18)]
        [TestCase(19)]
        [TestCase(20)]
        [TestCase(21)]
        [TestCase(22)]
        [TestCase(23)]
        [TestCase(24)]
        [TestCase(25)]
        public void Followers(int score)
        {
            var key = score.ToString();
            Assert.That(followers, Contains.Key(key));
            AssertTypesAndAmounts(key, followers[key]);
        }

        private static Dictionary<string, Dictionary<string, int>> GetFollowers()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data["1"] = new()
            {
                [GroupConstants.Cohort] = 0,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["2"] = new()
            {
                [GroupConstants.Cohort] = 1,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["3"] = new()
            {
                [GroupConstants.Cohort] = 2,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["4"] = new()
            {
                [GroupConstants.Cohort] = 3,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["5"] = new()
            {
                [GroupConstants.Cohort] = 3,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["6"] = new()
            {
                [GroupConstants.Cohort] = 4,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["7"] = new()
            {
                [GroupConstants.Cohort] = 5,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["8"] = new()
            {
                [GroupConstants.Cohort] = 5,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["9"] = new()
            {
                [GroupConstants.Cohort] = 6,
                ["1"] = 0,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["10"] = new()
            {
                [GroupConstants.Cohort] = 7,
                ["1"] = 5,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["11"] = new()
            {
                [GroupConstants.Cohort] = 7,
                ["1"] = 6,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["12"] = new()
            {
                [GroupConstants.Cohort] = 8,
                ["1"] = 8,
                ["2"] = 0,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["13"] = new()
            {
                [GroupConstants.Cohort] = 9,
                ["1"] = 10,
                ["2"] = 1,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["14"] = new()
            {
                [GroupConstants.Cohort] = 10,
                ["1"] = 15,
                ["2"] = 1,
                ["3"] = 0,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["15"] = new()
            {
                [GroupConstants.Cohort] = 10,
                ["1"] = 20,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["16"] = new()
            {
                [GroupConstants.Cohort] = 11,
                ["1"] = 25,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 0,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["17"] = new()
            {
                [GroupConstants.Cohort] = 12,
                ["1"] = 30,
                ["2"] = 3,
                ["3"] = 1,
                ["4"] = 1,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["18"] = new()
            {
                [GroupConstants.Cohort] = 12,
                ["1"] = 35,
                ["2"] = 3,
                ["3"] = 1,
                ["4"] = 1,
                ["5"] = 0,
                ["6"] = 0,
            };
            data["19"] = new()
            {
                [GroupConstants.Cohort] = 13,
                ["1"] = 40,
                ["2"] = 4,
                ["3"] = 2,
                ["4"] = 1,
                ["5"] = 1,
                ["6"] = 0,
            };
            data["20"] = new()
            {
                [GroupConstants.Cohort] = 14,
                ["1"] = 50,
                ["2"] = 5,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
                ["6"] = 0,
            };
            data["21"] = new()
            {
                [GroupConstants.Cohort] = 15,
                ["1"] = 60,
                ["2"] = 6,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
                ["6"] = 1,
            };
            data["22"] = new()
            {
                [GroupConstants.Cohort] = 15,
                ["1"] = 75,
                ["2"] = 7,
                ["3"] = 4,
                ["4"] = 2,
                ["5"] = 2,
                ["6"] = 1,
            };
            data["23"] = new()
            {
                [GroupConstants.Cohort] = 16,
                ["1"] = 90,
                ["2"] = 9,
                ["3"] = 5,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data["24"] = new()
            {
                [GroupConstants.Cohort] = 17,
                ["1"] = 110,
                ["2"] = 11,
                ["3"] = 6,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data["25"] = new()
            {
                [GroupConstants.Cohort] = 17,
                ["1"] = 135,
                ["2"] = 13,
                ["3"] = 7,
                ["4"] = 4,
                ["5"] = 2,
                ["6"] = 2,
            };

            return data;
        }
    }
}
