using DnDGen.CharacterGen.Abilities;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Abilities
{
    [TestFixture]
    public class AbilityTests
    {
        private Ability ability;

        [SetUp]
        public void Setup()
        {
            ability = new Ability("ability name");
        }

        [Test]
        public void AbilityInitialized()
        {
            Assert.That(ability.Name, Is.EqualTo("ability name"));
            Assert.That(ability.Value, Is.EqualTo(10));
        }

        [Test]
        public void AbilityBonus([Range(1, 40)] int statValue)
        {
            var bonus = statValue / 2 - 5;

            ability.Value = statValue;
            Assert.That(ability.Bonus, Is.EqualTo(bonus));
        }
    }
}