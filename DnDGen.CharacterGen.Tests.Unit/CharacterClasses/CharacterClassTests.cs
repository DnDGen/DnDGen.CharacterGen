using DnDGen.CharacterGen.CharacterClasses;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.CharacterClasses
{
    [TestFixture]
    public class CharacterClassTests
    {
        private CharacterClass characterClass;

        [SetUp]
        public void Setup()
        {
            characterClass = new CharacterClass();
        }

        [Test]
        public void CharacterClassInitialized()
        {
            Assert.That(characterClass.Name, Is.Empty);
            Assert.That(characterClass.Level, Is.EqualTo(0));
            Assert.That(characterClass.EffectiveCharacterLevel, Is.Zero);
            Assert.That(characterClass.IsNPC, Is.False);
            Assert.That(characterClass.ExperiencePoints, Is.Zero);
            Assert.That(characterClass.SpecialistFields, Is.Empty);
            Assert.That(characterClass.ProhibitedFields, Is.Empty);
        }

        [TestCase(1, 0)]
        [TestCase(2, 1_000)]
        [TestCase(3, 3_000)]
        [TestCase(4, 6_000)]
        [TestCase(20, 190_000)]
        [TestCase(43, 903_000)]
        public void MinimumExperiencePointsForEffectiveCharacterLevel(int effectiveCharacterLevel, int experience)
        {
            var minimum = CharacterClass.GetMinimumExperiencePoints(effectiveCharacterLevel);
            Assert.That(minimum, Is.EqualTo(experience));
        }

        [TestCase(1, 0, 1_000)]
        [TestCase(2, 1_000, 3_000)]
        [TestCase(3, 3_000, 6_000)]
        [TestCase(4, 6_000, 10_000)]
        [TestCase(5, 10_000, 15_000)]
        [TestCase(6, 15_000, 21_000)]
        [TestCase(7, 21_000, 28_000)]
        [TestCase(8, 28_000, 36_000)]
        [TestCase(9, 36_000, 45_000)]
        [TestCase(10, 45_000, 55_000)]
        [TestCase(11, 55_000, 66_000)]
        [TestCase(12, 66_000, 78_000)]
        [TestCase(13, 78_000, 91_000)]
        [TestCase(14, 91_000, 105_000)]
        [TestCase(15, 105_000, 120_000)]
        [TestCase(16, 120_000, 136_000)]
        [TestCase(17, 136_000, 153_000)]
        [TestCase(18, 153_000, 171_000)]
        [TestCase(19, 171_000, 190_000)]
        [TestCase(20, 190_000, 210_000)]
        [TestCase(43, 903_000, 946_000)]
        public void NextLevelExperiencePointsAreForTheNextEffectiveCharacterLevel(int effectiveCharacterLevel, int levelStart, int nextLevel)
        {
            characterClass.EffectiveCharacterLevel = effectiveCharacterLevel;
            Assert.That(characterClass.NextLevelExperiencePoints, Is.EqualTo(nextLevel));
            //INFO: A check on the values above: each level spans 1,000 times its number
            Assert.That(nextLevel, Is.EqualTo(levelStart + effectiveCharacterLevel * 1000));
        }

        [Test]
        public void CharacterClassSummary()
        {
            characterClass.Name = "class name";
            characterClass.Level = 9266;

            Assert.That(characterClass.Summary, Is.EqualTo("Level 9266 class name"));
        }

        [Test]
        public void CharacterClassToString()
        {
            characterClass.Name = "class name";
            characterClass.Level = 9266;

            Assert.That(characterClass.ToString(), Is.EqualTo("Level 9266 class name"));
        }
    }
}