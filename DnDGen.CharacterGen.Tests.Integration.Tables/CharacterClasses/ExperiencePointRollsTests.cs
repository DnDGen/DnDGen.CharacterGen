using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using DnDGen.RollGen;
using NUnit.Framework;
using System.Linq;
using System.Text.RegularExpressions;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.CharacterClasses
{
    [TestFixture]
    public class ExperiencePointRollsTests : CollectionTests
    {
        protected override string tableName
        {
            get { return TableNameConstants.Set.Collection.ExperiencePointRolls; }
        }

        [Test]
        public override void CollectionNames()
        {
            var levels = Enumerable.Range(1, 100).Select(l => l.ToString());
            AssertCollectionNames(levels);
        }

        [Test]
        public void ExperiencePointRollCoversTheLevelWithRealDice([Range(1, 100)] int level)
        {
            var levelStart = CharacterClass.GetMinimumExperiencePoints(level);
            var nextLevelStart = CharacterClass.GetMinimumExperiencePoints(level + 1);
            var expected = RollHelper.GetRollWithMostEvenDistribution(levelStart, nextLevelStart - 1, true, false);

            AssertDistinctCollection(level.ToString(), expected);

            var dice = GetNewInstanceOf<Dice>();
            var roll = GetCollection(level.ToString()).Single();
            var minimum = dice.Roll(roll).AsPotentialMinimum();
            var maximum = dice.Roll(roll).AsPotentialMaximum();
            Assert.That(minimum, Is.EqualTo(levelStart));
            Assert.That(maximum, Is.EqualTo(nextLevelStart - 1));

            var dieSizes = Regex.Matches(roll, @"d(\d+)").Select(m => int.Parse(m.Groups[1].Value));
            Assert.That(dieSizes.Distinct(), Is.SubsetOf(new[] { 2, 3, 4, 6, 8, 10, 12, 20, 100 }));
        }
    }
}
