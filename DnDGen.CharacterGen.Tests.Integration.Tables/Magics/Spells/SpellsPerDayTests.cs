using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Magics.Spells
{
    [TestFixture]
    public class SpellsPerDayTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> spellsPerDay;

        protected override string tableName => TableNameConstants.Set.Adjustments.SpellsPerDay;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            spellsPerDay = GetSpellsPerDay();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(spellsPerDay.Keys);
        }

        [Test]
        public void AllSpellcastersHaveSpellsPerDayAtEveryLevel()
        {
            var classNameGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups);
            var keys = classNameGroups[GroupConstants.Spellcasters]
                .SelectMany(c => Enumerable.Range(1, 20).Select(l => Key(c, l)));

            Assert.That(table.Keys, Is.SupersetOf(keys));
        }

        [TestCase(CharacterClassConstants.Adept, 1)]
        [TestCase(CharacterClassConstants.Adept, 2)]
        [TestCase(CharacterClassConstants.Adept, 3)]
        [TestCase(CharacterClassConstants.Adept, 4)]
        [TestCase(CharacterClassConstants.Adept, 5)]
        [TestCase(CharacterClassConstants.Adept, 6)]
        [TestCase(CharacterClassConstants.Adept, 7)]
        [TestCase(CharacterClassConstants.Adept, 8)]
        [TestCase(CharacterClassConstants.Adept, 9)]
        [TestCase(CharacterClassConstants.Adept, 10)]
        [TestCase(CharacterClassConstants.Adept, 11)]
        [TestCase(CharacterClassConstants.Adept, 12)]
        [TestCase(CharacterClassConstants.Adept, 13)]
        [TestCase(CharacterClassConstants.Adept, 14)]
        [TestCase(CharacterClassConstants.Adept, 15)]
        [TestCase(CharacterClassConstants.Adept, 16)]
        [TestCase(CharacterClassConstants.Adept, 17)]
        [TestCase(CharacterClassConstants.Adept, 18)]
        [TestCase(CharacterClassConstants.Adept, 19)]
        [TestCase(CharacterClassConstants.Adept, 20)]
        [TestCase(CharacterClassConstants.Bard, 1)]
        [TestCase(CharacterClassConstants.Bard, 2)]
        [TestCase(CharacterClassConstants.Bard, 3)]
        [TestCase(CharacterClassConstants.Bard, 4)]
        [TestCase(CharacterClassConstants.Bard, 5)]
        [TestCase(CharacterClassConstants.Bard, 6)]
        [TestCase(CharacterClassConstants.Bard, 7)]
        [TestCase(CharacterClassConstants.Bard, 8)]
        [TestCase(CharacterClassConstants.Bard, 9)]
        [TestCase(CharacterClassConstants.Bard, 10)]
        [TestCase(CharacterClassConstants.Bard, 11)]
        [TestCase(CharacterClassConstants.Bard, 12)]
        [TestCase(CharacterClassConstants.Bard, 13)]
        [TestCase(CharacterClassConstants.Bard, 14)]
        [TestCase(CharacterClassConstants.Bard, 15)]
        [TestCase(CharacterClassConstants.Bard, 16)]
        [TestCase(CharacterClassConstants.Bard, 17)]
        [TestCase(CharacterClassConstants.Bard, 18)]
        [TestCase(CharacterClassConstants.Bard, 19)]
        [TestCase(CharacterClassConstants.Bard, 20)]
        [TestCase(CharacterClassConstants.Cleric, 1)]
        [TestCase(CharacterClassConstants.Cleric, 2)]
        [TestCase(CharacterClassConstants.Cleric, 3)]
        [TestCase(CharacterClassConstants.Cleric, 4)]
        [TestCase(CharacterClassConstants.Cleric, 5)]
        [TestCase(CharacterClassConstants.Cleric, 6)]
        [TestCase(CharacterClassConstants.Cleric, 7)]
        [TestCase(CharacterClassConstants.Cleric, 8)]
        [TestCase(CharacterClassConstants.Cleric, 9)]
        [TestCase(CharacterClassConstants.Cleric, 10)]
        [TestCase(CharacterClassConstants.Cleric, 11)]
        [TestCase(CharacterClassConstants.Cleric, 12)]
        [TestCase(CharacterClassConstants.Cleric, 13)]
        [TestCase(CharacterClassConstants.Cleric, 14)]
        [TestCase(CharacterClassConstants.Cleric, 15)]
        [TestCase(CharacterClassConstants.Cleric, 16)]
        [TestCase(CharacterClassConstants.Cleric, 17)]
        [TestCase(CharacterClassConstants.Cleric, 18)]
        [TestCase(CharacterClassConstants.Cleric, 19)]
        [TestCase(CharacterClassConstants.Cleric, 20)]
        [TestCase(CharacterClassConstants.Druid, 1)]
        [TestCase(CharacterClassConstants.Druid, 2)]
        [TestCase(CharacterClassConstants.Druid, 3)]
        [TestCase(CharacterClassConstants.Druid, 4)]
        [TestCase(CharacterClassConstants.Druid, 5)]
        [TestCase(CharacterClassConstants.Druid, 6)]
        [TestCase(CharacterClassConstants.Druid, 7)]
        [TestCase(CharacterClassConstants.Druid, 8)]
        [TestCase(CharacterClassConstants.Druid, 9)]
        [TestCase(CharacterClassConstants.Druid, 10)]
        [TestCase(CharacterClassConstants.Druid, 11)]
        [TestCase(CharacterClassConstants.Druid, 12)]
        [TestCase(CharacterClassConstants.Druid, 13)]
        [TestCase(CharacterClassConstants.Druid, 14)]
        [TestCase(CharacterClassConstants.Druid, 15)]
        [TestCase(CharacterClassConstants.Druid, 16)]
        [TestCase(CharacterClassConstants.Druid, 17)]
        [TestCase(CharacterClassConstants.Druid, 18)]
        [TestCase(CharacterClassConstants.Druid, 19)]
        [TestCase(CharacterClassConstants.Druid, 20)]
        [TestCase(CharacterClassConstants.Paladin, 1)]
        [TestCase(CharacterClassConstants.Paladin, 2)]
        [TestCase(CharacterClassConstants.Paladin, 3)]
        [TestCase(CharacterClassConstants.Paladin, 4)]
        [TestCase(CharacterClassConstants.Paladin, 5)]
        [TestCase(CharacterClassConstants.Paladin, 6)]
        [TestCase(CharacterClassConstants.Paladin, 7)]
        [TestCase(CharacterClassConstants.Paladin, 8)]
        [TestCase(CharacterClassConstants.Paladin, 9)]
        [TestCase(CharacterClassConstants.Paladin, 10)]
        [TestCase(CharacterClassConstants.Paladin, 11)]
        [TestCase(CharacterClassConstants.Paladin, 12)]
        [TestCase(CharacterClassConstants.Paladin, 13)]
        [TestCase(CharacterClassConstants.Paladin, 14)]
        [TestCase(CharacterClassConstants.Paladin, 15)]
        [TestCase(CharacterClassConstants.Paladin, 16)]
        [TestCase(CharacterClassConstants.Paladin, 17)]
        [TestCase(CharacterClassConstants.Paladin, 18)]
        [TestCase(CharacterClassConstants.Paladin, 19)]
        [TestCase(CharacterClassConstants.Paladin, 20)]
        [TestCase(CharacterClassConstants.Ranger, 1)]
        [TestCase(CharacterClassConstants.Ranger, 2)]
        [TestCase(CharacterClassConstants.Ranger, 3)]
        [TestCase(CharacterClassConstants.Ranger, 4)]
        [TestCase(CharacterClassConstants.Ranger, 5)]
        [TestCase(CharacterClassConstants.Ranger, 6)]
        [TestCase(CharacterClassConstants.Ranger, 7)]
        [TestCase(CharacterClassConstants.Ranger, 8)]
        [TestCase(CharacterClassConstants.Ranger, 9)]
        [TestCase(CharacterClassConstants.Ranger, 10)]
        [TestCase(CharacterClassConstants.Ranger, 11)]
        [TestCase(CharacterClassConstants.Ranger, 12)]
        [TestCase(CharacterClassConstants.Ranger, 13)]
        [TestCase(CharacterClassConstants.Ranger, 14)]
        [TestCase(CharacterClassConstants.Ranger, 15)]
        [TestCase(CharacterClassConstants.Ranger, 16)]
        [TestCase(CharacterClassConstants.Ranger, 17)]
        [TestCase(CharacterClassConstants.Ranger, 18)]
        [TestCase(CharacterClassConstants.Ranger, 19)]
        [TestCase(CharacterClassConstants.Ranger, 20)]
        [TestCase(CharacterClassConstants.Sorcerer, 1)]
        [TestCase(CharacterClassConstants.Sorcerer, 2)]
        [TestCase(CharacterClassConstants.Sorcerer, 3)]
        [TestCase(CharacterClassConstants.Sorcerer, 4)]
        [TestCase(CharacterClassConstants.Sorcerer, 5)]
        [TestCase(CharacterClassConstants.Sorcerer, 6)]
        [TestCase(CharacterClassConstants.Sorcerer, 7)]
        [TestCase(CharacterClassConstants.Sorcerer, 8)]
        [TestCase(CharacterClassConstants.Sorcerer, 9)]
        [TestCase(CharacterClassConstants.Sorcerer, 10)]
        [TestCase(CharacterClassConstants.Sorcerer, 11)]
        [TestCase(CharacterClassConstants.Sorcerer, 12)]
        [TestCase(CharacterClassConstants.Sorcerer, 13)]
        [TestCase(CharacterClassConstants.Sorcerer, 14)]
        [TestCase(CharacterClassConstants.Sorcerer, 15)]
        [TestCase(CharacterClassConstants.Sorcerer, 16)]
        [TestCase(CharacterClassConstants.Sorcerer, 17)]
        [TestCase(CharacterClassConstants.Sorcerer, 18)]
        [TestCase(CharacterClassConstants.Sorcerer, 19)]
        [TestCase(CharacterClassConstants.Sorcerer, 20)]
        [TestCase(CharacterClassConstants.Wizard, 1)]
        [TestCase(CharacterClassConstants.Wizard, 2)]
        [TestCase(CharacterClassConstants.Wizard, 3)]
        [TestCase(CharacterClassConstants.Wizard, 4)]
        [TestCase(CharacterClassConstants.Wizard, 5)]
        [TestCase(CharacterClassConstants.Wizard, 6)]
        [TestCase(CharacterClassConstants.Wizard, 7)]
        [TestCase(CharacterClassConstants.Wizard, 8)]
        [TestCase(CharacterClassConstants.Wizard, 9)]
        [TestCase(CharacterClassConstants.Wizard, 10)]
        [TestCase(CharacterClassConstants.Wizard, 11)]
        [TestCase(CharacterClassConstants.Wizard, 12)]
        [TestCase(CharacterClassConstants.Wizard, 13)]
        [TestCase(CharacterClassConstants.Wizard, 14)]
        [TestCase(CharacterClassConstants.Wizard, 15)]
        [TestCase(CharacterClassConstants.Wizard, 16)]
        [TestCase(CharacterClassConstants.Wizard, 17)]
        [TestCase(CharacterClassConstants.Wizard, 18)]
        [TestCase(CharacterClassConstants.Wizard, 19)]
        [TestCase(CharacterClassConstants.Wizard, 20)]
        public void SpellsPerDay(string characterClass, int level)
        {
            var key = Key(characterClass, level);
            Assert.That(spellsPerDay, Contains.Key(key));
            AssertTypesAndAmounts(key, spellsPerDay[key]);
        }

        private static string Key(string characterClass, int level) => $"{characterClass}:{level}";

        private static Dictionary<string, Dictionary<string, int>> GetSpellsPerDay()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[Key(CharacterClassConstants.Adept, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 2)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 3)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
            };
            data[Key(CharacterClassConstants.Adept, 4)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Adept, 5)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 6)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 7)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[Key(CharacterClassConstants.Adept, 8)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 0,
            };
            data[Key(CharacterClassConstants.Adept, 9)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 10)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 11)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[Key(CharacterClassConstants.Adept, 12)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 0,
            };
            data[Key(CharacterClassConstants.Adept, 13)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 14)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 15)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Adept, 16)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 0,
            };
            data[Key(CharacterClassConstants.Adept, 17)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 18)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Adept, 19)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Adept, 20)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 1)] = new()
            {
                ["0"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 2)] = new()
            {
                ["0"] = 3,
                ["1"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 3)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 4)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 5)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 6)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 7)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 8)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 9)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 10)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 11)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 12)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 13)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 14)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 15)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 16)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 0,
            };
            data[Key(CharacterClassConstants.Bard, 17)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 1,
            };
            data[Key(CharacterClassConstants.Bard, 18)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[Key(CharacterClassConstants.Bard, 19)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
            };
            data[Key(CharacterClassConstants.Bard, 20)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 4,
            };
            data[Key(CharacterClassConstants.Cleric, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 4)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 5)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 6)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 13)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
                ["7"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 14)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 3,
                ["7"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 15)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 2,
                ["8"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 16)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 17)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 2,
                ["9"] = 1,
            };
            data[Key(CharacterClassConstants.Cleric, 18)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 3,
                ["9"] = 2,
            };
            data[Key(CharacterClassConstants.Cleric, 19)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 5,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 3,
                ["9"] = 3,
            };
            data[Key(CharacterClassConstants.Cleric, 20)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 5,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 4,
                ["9"] = 4,
            };
            data[Key(CharacterClassConstants.Druid, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 4)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 5)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 6)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 13)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
                ["7"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 14)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 3,
                ["7"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 15)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 2,
                ["8"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 16)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 17)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 2,
                ["9"] = 1,
            };
            data[Key(CharacterClassConstants.Druid, 18)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 3,
                ["9"] = 2,
            };
            data[Key(CharacterClassConstants.Druid, 19)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 5,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 3,
                ["9"] = 3,
            };
            data[Key(CharacterClassConstants.Druid, 20)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 5,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 4,
                ["9"] = 4,
            };
            data[Key(CharacterClassConstants.Paladin, 1)] = new();
            data[Key(CharacterClassConstants.Paladin, 2)] = new();
            data[Key(CharacterClassConstants.Paladin, 3)] = new();
            data[Key(CharacterClassConstants.Paladin, 4)] = new()
            {
                ["1"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 5)] = new()
            {
                ["1"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 6)] = new()
            {
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 7)] = new()
            {
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 8)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 9)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 10)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 11)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 12)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 13)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 14)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 0,
            };
            data[Key(CharacterClassConstants.Paladin, 15)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 16)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 17)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 18)] = new()
            {
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Paladin, 19)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Paladin, 20)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
            };
            data[Key(CharacterClassConstants.Ranger, 1)] = new();
            data[Key(CharacterClassConstants.Ranger, 2)] = new();
            data[Key(CharacterClassConstants.Ranger, 3)] = new();
            data[Key(CharacterClassConstants.Ranger, 4)] = new()
            {
                ["1"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 5)] = new()
            {
                ["1"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 6)] = new()
            {
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 7)] = new()
            {
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 8)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 9)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 10)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 11)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 12)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 13)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 14)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 0,
            };
            data[Key(CharacterClassConstants.Ranger, 15)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 16)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 17)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 18)] = new()
            {
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Ranger, 19)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Ranger, 20)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 1)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 2)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 3)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
            };
            data[Key(CharacterClassConstants.Sorcerer, 4)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 5)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 6)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 5,
                ["3"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 5,
                ["4"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 5,
                ["5"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 5,
                ["6"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 13)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 14)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 5,
                ["7"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 15)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 16)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 5,
                ["8"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 17)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 6,
                ["8"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 18)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 6,
                ["8"] = 5,
                ["9"] = 3,
            };
            data[Key(CharacterClassConstants.Sorcerer, 19)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 6,
                ["8"] = 6,
                ["9"] = 4,
            };
            data[Key(CharacterClassConstants.Sorcerer, 20)] = new()
            {
                ["0"] = 6,
                ["1"] = 6,
                ["2"] = 6,
                ["3"] = 6,
                ["4"] = 6,
                ["5"] = 6,
                ["6"] = 6,
                ["7"] = 6,
                ["8"] = 6,
                ["9"] = 6,
            };
            data[Key(CharacterClassConstants.Wizard, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 4)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 5)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 6)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 7)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 8)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 9)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 10)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 11)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 12)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 13)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
                ["7"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 14)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 3,
                ["7"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 15)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 2,
                ["8"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 16)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 17)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 2,
                ["9"] = 1,
            };
            data[Key(CharacterClassConstants.Wizard, 18)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 3,
                ["8"] = 3,
                ["9"] = 2,
            };
            data[Key(CharacterClassConstants.Wizard, 19)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 3,
                ["9"] = 3,
            };
            data[Key(CharacterClassConstants.Wizard, 20)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 4,
                ["7"] = 4,
                ["8"] = 4,
                ["9"] = 4,
            };

            return data;
        }
    }
}
