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

        [TestCase(1, 1_000)]
        [TestCase(2, 3_000)]
        [TestCase(7, 28_000)]
        [TestCase(20, 210_000)]
        public void NextLevelExperiencePointsAreForTheNextEffectiveCharacterLevel(int effectiveCharacterLevel, int experience)
        {
            characterClass.EffectiveCharacterLevel = effectiveCharacterLevel;
            Assert.That(characterClass.NextLevelExperiencePoints, Is.EqualTo(experience));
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