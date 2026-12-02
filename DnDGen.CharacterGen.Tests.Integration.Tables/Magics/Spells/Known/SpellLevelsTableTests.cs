using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Magics.Spells.Known
{
    [TestFixture]
    public class SpellLevelsTableTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.Set.Collection.SpellLevels;

        [Test]
        public override void CollectionNames()
        {
            var classSpellLevels = new[]
            {
                (Focus: CharacterClassConstants.Adept, FirstLevel: 0, LevelCount: 6),
                (Focus: CharacterClassConstants.Bard, FirstLevel: 0, LevelCount: 7),
                (Focus: CharacterClassConstants.Cleric, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Druid, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Paladin, FirstLevel: 1, LevelCount: 4),
                (Focus: CharacterClassConstants.Ranger, FirstLevel: 1, LevelCount: 4),
                (Focus: CharacterClassConstants.Sorcerer, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Wizard, FirstLevel: 0, LevelCount: 10),
            };
            var classCollections = classSpellLevels.SelectMany(c => Enumerable.Range(c.FirstLevel, c.LevelCount)
                .Select(level => $"{c.Focus}:{level}"));
            var specialistFields = new[]
            {
                CharacterClassConstants.Domains.Air,
                CharacterClassConstants.Domains.Animal,
                CharacterClassConstants.Domains.Chaos,
                CharacterClassConstants.Domains.Death,
                CharacterClassConstants.Domains.Destruction,
                CharacterClassConstants.Domains.Earth,
                CharacterClassConstants.Domains.Evil,
                CharacterClassConstants.Domains.Fire,
                CharacterClassConstants.Domains.Good,
                CharacterClassConstants.Domains.Healing,
                CharacterClassConstants.Domains.Knowledge,
                CharacterClassConstants.Domains.Law,
                CharacterClassConstants.Domains.Luck,
                CharacterClassConstants.Domains.Magic,
                CharacterClassConstants.Domains.Plant,
                CharacterClassConstants.Domains.Protection,
                CharacterClassConstants.Domains.Strength,
                CharacterClassConstants.Domains.Sun,
                CharacterClassConstants.Domains.Travel,
                CharacterClassConstants.Domains.Trickery,
                CharacterClassConstants.Domains.War,
                CharacterClassConstants.Domains.Water,
                CharacterClassConstants.Schools.Abjuration,
                CharacterClassConstants.Schools.Conjuration,
                CharacterClassConstants.Schools.Divination,
                CharacterClassConstants.Schools.Enchantment,
                CharacterClassConstants.Schools.Evocation,
                CharacterClassConstants.Schools.Illusion,
                CharacterClassConstants.Schools.Necromancy,
                CharacterClassConstants.Schools.Transmutation,
            };
            var specialistCollections = specialistFields.SelectMany(field => Enumerable.Range(0, 10)
                .Select(level => $"{field}:{level}"));

            AssertCollectionNames(classCollections.Concat(specialistCollections));
        }
    }
}
