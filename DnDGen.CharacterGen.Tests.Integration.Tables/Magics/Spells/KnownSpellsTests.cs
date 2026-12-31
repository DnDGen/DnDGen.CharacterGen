using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Magics.Spells
{
    [TestFixture]
    public class KnownSpellsTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> knownSpells;

        protected override string tableName => TableNameConstants.Set.Adjustments.KnownSpells;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            knownSpells = GetKnownSpells();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(knownSpells.Keys);
        }

        [Test]
        public void AllSpellcastersHaveKnownSpellsAtEveryLevel()
        {
            var classNameGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups);
            var keys = classNameGroups[GroupConstants.Spellcasters]
                .SelectMany(c => Enumerable.Range(1, 20).Select(l => GetKey(c, l)));

            Assert.That(table.Keys, Is.SupersetOf(keys));
        }

        [Test]
        public void KnownSpells([Values(
            CharacterClassConstants.Adept,
            CharacterClassConstants.Bard,
            CharacterClassConstants.Cleric,
            CharacterClassConstants.Druid,
            CharacterClassConstants.Paladin,
            CharacterClassConstants.Ranger,
            CharacterClassConstants.Sorcerer,
            CharacterClassConstants.Wizard)] string characterClass, [Range(1, 20)] int level)
        {
            var key = GetKey(characterClass, level);
            Assert.That(knownSpells, Contains.Key(key));
            AssertTypesAndAmounts(key, knownSpells[key]);
        }

        private static string GetKey(string characterClass, int level) => $"{characterClass}:{level}";

        private static Dictionary<string, Dictionary<string, int>> GetKnownSpells()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[GetKey(CharacterClassConstants.Adept, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 2)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 3)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Adept, 4)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 0,
            };
            data[GetKey(CharacterClassConstants.Adept, 5)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 6)] = new()
            {
                ["0"] = 3,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 7)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Adept, 8)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 0,
            };
            data[GetKey(CharacterClassConstants.Adept, 9)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 10)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 11)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Adept, 12)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 0,
            };
            data[GetKey(CharacterClassConstants.Adept, 13)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 14)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 15)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Adept, 16)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 0,
            };
            data[GetKey(CharacterClassConstants.Adept, 17)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 18)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Adept, 19)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Adept, 20)] = new()
            {
                ["0"] = 3,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 1)] = new()
            {
                ["0"] = 4,
            };
            data[GetKey(CharacterClassConstants.Bard, 2)] = new()
            {
                ["0"] = 5,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 3)] = new()
            {
                ["0"] = 6,
                ["1"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 4)] = new()
            {
                ["0"] = 6,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 5)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 6)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 13)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 14)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 15)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 16)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 2,
            };
            data[GetKey(CharacterClassConstants.Bard, 17)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 18)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
            };
            data[GetKey(CharacterClassConstants.Bard, 19)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 4,
                ["6"] = 4,
            };
            data[GetKey(CharacterClassConstants.Bard, 20)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 5,
                ["4"] = 5,
                ["5"] = 5,
                ["6"] = 4,
            };
            data[GetKey(CharacterClassConstants.Cleric, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 4)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 5)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 6)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[GetKey(CharacterClassConstants.Cleric, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[GetKey(CharacterClassConstants.Cleric, 13)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 14)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 15)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 16)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 17)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 18)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 19)] = new()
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
            data[GetKey(CharacterClassConstants.Cleric, 20)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 4)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 5)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 6)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 7)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 8)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 9)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 10)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 11)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[GetKey(CharacterClassConstants.Druid, 12)] = new()
            {
                ["0"] = 6,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[GetKey(CharacterClassConstants.Druid, 13)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 14)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 15)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 16)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 17)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 18)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 19)] = new()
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
            data[GetKey(CharacterClassConstants.Druid, 20)] = new()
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
            data[GetKey(CharacterClassConstants.Paladin, 1)] = new();
            data[GetKey(CharacterClassConstants.Paladin, 2)] = new();
            data[GetKey(CharacterClassConstants.Paladin, 3)] = new();
            data[GetKey(CharacterClassConstants.Paladin, 4)] = new()
            {
                ["1"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 5)] = new()
            {
                ["1"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 6)] = new()
            {
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 7)] = new()
            {
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 8)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 9)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 10)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 11)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 12)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 13)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 14)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 0,
            };
            data[GetKey(CharacterClassConstants.Paladin, 15)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 16)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 17)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 18)] = new()
            {
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Paladin, 19)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Paladin, 20)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
            };
            data[GetKey(CharacterClassConstants.Ranger, 1)] = new();
            data[GetKey(CharacterClassConstants.Ranger, 2)] = new();
            data[GetKey(CharacterClassConstants.Ranger, 3)] = new();
            data[GetKey(CharacterClassConstants.Ranger, 4)] = new()
            {
                ["1"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 5)] = new()
            {
                ["1"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 6)] = new()
            {
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 7)] = new()
            {
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 8)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 9)] = new()
            {
                ["1"] = 1,
                ["2"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 10)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 11)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 12)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 13)] = new()
            {
                ["1"] = 1,
                ["2"] = 1,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 14)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 0,
            };
            data[GetKey(CharacterClassConstants.Ranger, 15)] = new()
            {
                ["1"] = 2,
                ["2"] = 1,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 16)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 1,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 17)] = new()
            {
                ["1"] = 2,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 18)] = new()
            {
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Ranger, 19)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Ranger, 20)] = new()
            {
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 3,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 1)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 2)] = new()
            {
                ["0"] = 5,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 3)] = new()
            {
                ["0"] = 5,
                ["1"] = 3,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 4)] = new()
            {
                ["0"] = 6,
                ["1"] = 3,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 5)] = new()
            {
                ["0"] = 6,
                ["1"] = 4,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 6)] = new()
            {
                ["0"] = 7,
                ["1"] = 4,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 7)] = new()
            {
                ["0"] = 7,
                ["1"] = 5,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 8)] = new()
            {
                ["0"] = 8,
                ["1"] = 5,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 9)] = new()
            {
                ["0"] = 8,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 10)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 11)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 12)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 13)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 14)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 3,
                ["6"] = 2,
                ["7"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 15)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 16)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 2,
                ["8"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 17)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 18)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 2,
                ["9"] = 1,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 19)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 3,
                ["9"] = 2,
            };
            data[GetKey(CharacterClassConstants.Sorcerer, 20)] = new()
            {
                ["0"] = 9,
                ["1"] = 5,
                ["2"] = 5,
                ["3"] = 4,
                ["4"] = 4,
                ["5"] = 4,
                ["6"] = 3,
                ["7"] = 3,
                ["8"] = 3,
                ["9"] = 3,
            };
            data[GetKey(CharacterClassConstants.Wizard, 1)] = new()
            {
                ["0"] = 3,
                ["1"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 2)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 3)] = new()
            {
                ["0"] = 4,
                ["1"] = 2,
                ["2"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 4)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 5)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 2,
                ["3"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 6)] = new()
            {
                ["0"] = 4,
                ["1"] = 3,
                ["2"] = 3,
                ["3"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 7)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 2,
                ["4"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 8)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 3,
                ["3"] = 3,
                ["4"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 9)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 2,
                ["5"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 10)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 3,
                ["4"] = 3,
                ["5"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 11)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 2,
                ["6"] = 1,
            };
            data[GetKey(CharacterClassConstants.Wizard, 12)] = new()
            {
                ["0"] = 4,
                ["1"] = 4,
                ["2"] = 4,
                ["3"] = 4,
                ["4"] = 3,
                ["5"] = 3,
                ["6"] = 2,
            };
            data[GetKey(CharacterClassConstants.Wizard, 13)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 14)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 15)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 16)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 17)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 18)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 19)] = new()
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
            data[GetKey(CharacterClassConstants.Wizard, 20)] = new()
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
