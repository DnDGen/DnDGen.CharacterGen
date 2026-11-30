using DnDGen.CharacterGen.Magics;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Magics
{
    [TestFixture]
    public class SpellTests
    {
        private Spell spell;

        [SetUp]
        public void Setup()
        {
            spell = new Spell();
        }

        [Test]
        public void SpellIsInitialized()
        {
            Assert.That(spell.Sources, Is.Empty);
            Assert.That(spell.Metamagic, Is.Empty);
            Assert.That(spell.Name, Is.Empty);
        }

        [Test]
        public void SummaryFromSingleSource()
        {
            spell.Name = "my spell";
            spell.Sources["my source"] = 9266;

            Assert.That(spell.Summary, Is.EqualTo("my spell (my source/9266)"));
        }

        [Test]
        public void SummaryFromMultipleSources_SameLevel()
        {
            spell.Name = "my spell";
            spell.Sources["my source"] = 9266;
            spell.Sources["my other source"] = 9266;

            Assert.That(spell.Summary, Is.EqualTo("my spell (my source/9266, my other source/9266)"));
        }

        [Test]
        public void SummaryFromMultipleSources_DifferentLevel()
        {
            spell.Name = "my spell";
            spell.Sources["my source"] = 9266;
            spell.Sources["my other source"] = 90210;

            Assert.That(spell.Summary, Is.EqualTo("my spell (my source/9266, my other source/90210)"));
        }

        [Test]
        public void ToStringIsTheSummary()
        {
            spell.Name = "spell 1";
            spell.Sources["source 1"] = 1;
            spell.Sources["source 2"] = 2;

            Assert.That(spell.ToString(), Is.EqualTo("spell 1 (source 1/1, source 2/2)"));
        }

        private static Spell BuildSpell(string name, params (string Source, int Level)[] sources)
        {
            var newSpell = new Spell { Name = name };
            foreach (var (source, level) in sources)
                newSpell.Sources[source] = level;

            return newSpell;
        }

        [Test]
        public void SpellsWithSameNameAndSourcesAreEqual()
        {
            var first = BuildSpell("spell 1", ("source 1", 1), ("source 2", 2));
            var second = BuildSpell("spell 1", ("source 1", 1), ("source 2", 2));

            Assert.That(first.Equals(second), Is.True);
        }

        [Test]
        public void SpellsWithDifferentNamesAreNotEqual()
        {
            var first = BuildSpell("spell 1", ("source 1", 1));
            var second = BuildSpell("spell 2", ("source 1", 1));

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void SpellsWithDifferentSourcesAreNotEqual()
        {
            var first = BuildSpell("spell 1", ("source 1", 1));
            var second = BuildSpell("spell 1", ("source 2", 1));

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void SpellsWithDifferentSourceLevelsAreNotEqual()
        {
            var first = BuildSpell("spell 1", ("source 1", 1));
            var second = BuildSpell("spell 1", ("source 1", 2));

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void SpellIsNotEqualToANonSpell()
        {
            var first = BuildSpell("spell 1", ("source 1", 1));

            Assert.That(first.Equals(first.Summary), Is.False);
        }

        [Test]
        public void SpellIsNotEqualToNull()
        {
            var first = BuildSpell("spell 1", ("source 1", 1));

            Assert.That(first.Equals(null), Is.False);
        }

        [Test]
        public void EqualSpellsHaveTheSameHashCode()
        {
            var first = BuildSpell("spell 1", ("source 1", 1), ("source 2", 2));
            var second = BuildSpell("spell 1", ("source 1", 1), ("source 2", 2));

            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        }
    }
}
