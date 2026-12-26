using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Races
{
    [TestFixture]
    public class AgesTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> ages;

        protected override string tableName => TableNameConstants.Set.Adjustments.Ages;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            ages = GetAges();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(ages.Keys);
        }

        [Test]
        public void AllBaseRacesHaveAges()
        {
            var groups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups);
            Assert.That(table.Keys, Is.SupersetOf(groups[GroupConstants.All]));
        }

        [TestCase(RaceConstants.BaseRaces.Aasimar)]
        [TestCase(RaceConstants.BaseRaces.AquaticElf)]
        [TestCase(RaceConstants.BaseRaces.Azer)]
        [TestCase(RaceConstants.BaseRaces.BlueSlaad)]
        [TestCase(RaceConstants.BaseRaces.Bugbear)]
        [TestCase(RaceConstants.BaseRaces.Centaur)]
        [TestCase(RaceConstants.BaseRaces.CloudGiant)]
        [TestCase(RaceConstants.BaseRaces.DeathSlaad)]
        [TestCase(RaceConstants.BaseRaces.DeepDwarf)]
        [TestCase(RaceConstants.BaseRaces.DeepHalfling)]
        [TestCase(RaceConstants.BaseRaces.Derro)]
        [TestCase(RaceConstants.BaseRaces.Doppelganger)]
        [TestCase(RaceConstants.BaseRaces.Drow)]
        [TestCase(RaceConstants.BaseRaces.DuergarDwarf)]
        [TestCase(RaceConstants.BaseRaces.FireGiant)]
        [TestCase(RaceConstants.BaseRaces.ForestGnome)]
        [TestCase(RaceConstants.BaseRaces.FrostGiant)]
        [TestCase(RaceConstants.BaseRaces.Gargoyle)]
        [TestCase(RaceConstants.BaseRaces.Githyanki)]
        [TestCase(RaceConstants.BaseRaces.Githzerai)]
        [TestCase(RaceConstants.BaseRaces.Gnoll)]
        [TestCase(RaceConstants.BaseRaces.Goblin)]
        [TestCase(RaceConstants.BaseRaces.GrayElf)]
        [TestCase(RaceConstants.BaseRaces.GraySlaad)]
        [TestCase(RaceConstants.BaseRaces.GreenSlaad)]
        [TestCase(RaceConstants.BaseRaces.Grimlock)]
        [TestCase(RaceConstants.BaseRaces.HalfElf)]
        [TestCase(RaceConstants.BaseRaces.HalfOrc)]
        [TestCase(RaceConstants.BaseRaces.Harpy)]
        [TestCase(RaceConstants.BaseRaces.HighElf)]
        [TestCase(RaceConstants.BaseRaces.HillDwarf)]
        [TestCase(RaceConstants.BaseRaces.HillGiant)]
        [TestCase(RaceConstants.BaseRaces.Hobgoblin)]
        [TestCase(RaceConstants.BaseRaces.HoundArchon)]
        [TestCase(RaceConstants.BaseRaces.Human)]
        [TestCase(RaceConstants.BaseRaces.Janni)]
        [TestCase(RaceConstants.BaseRaces.Kapoacinth)]
        [TestCase(RaceConstants.BaseRaces.Kobold)]
        [TestCase(RaceConstants.BaseRaces.KuoToa)]
        [TestCase(RaceConstants.BaseRaces.LightfootHalfling)]
        [TestCase(RaceConstants.BaseRaces.Lizardfolk)]
        [TestCase(RaceConstants.BaseRaces.Locathah)]
        [TestCase(RaceConstants.BaseRaces.Merfolk)]
        [TestCase(RaceConstants.BaseRaces.Merrow)]
        [TestCase(RaceConstants.BaseRaces.MindFlayer)]
        [TestCase(RaceConstants.BaseRaces.Minotaur)]
        [TestCase(RaceConstants.BaseRaces.MountainDwarf)]
        [TestCase(RaceConstants.BaseRaces.Mummy)]
        [TestCase(RaceConstants.BaseRaces.Ogre)]
        [TestCase(RaceConstants.BaseRaces.OgreMage)]
        [TestCase(RaceConstants.BaseRaces.Orc)]
        [TestCase(RaceConstants.BaseRaces.Pixie)]
        [TestCase(RaceConstants.BaseRaces.Rakshasa)]
        [TestCase(RaceConstants.BaseRaces.RedSlaad)]
        [TestCase(RaceConstants.BaseRaces.RockGnome)]
        [TestCase(RaceConstants.BaseRaces.Sahuagin)]
        [TestCase(RaceConstants.BaseRaces.Satyr)]
        [TestCase(RaceConstants.BaseRaces.Scorpionfolk)]
        [TestCase(RaceConstants.BaseRaces.Scrag)]
        [TestCase(RaceConstants.BaseRaces.StoneGiant)]
        [TestCase(RaceConstants.BaseRaces.StoneGiantElder)]
        [TestCase(RaceConstants.BaseRaces.StormGiant)]
        [TestCase(RaceConstants.BaseRaces.Svirfneblin)]
        [TestCase(RaceConstants.BaseRaces.TallfellowHalfling)]
        [TestCase(RaceConstants.BaseRaces.Tiefling)]
        [TestCase(RaceConstants.BaseRaces.Troglodyte)]
        [TestCase(RaceConstants.BaseRaces.Troll)]
        [TestCase(RaceConstants.BaseRaces.WildElf)]
        [TestCase(RaceConstants.BaseRaces.WoodElf)]
        [TestCase(RaceConstants.BaseRaces.YuanTiAbomination)]
        [TestCase(RaceConstants.BaseRaces.YuanTiHalfblood)]
        [TestCase(RaceConstants.BaseRaces.YuanTiPureblood)]
        public void Ages(string key)
        {
            Assert.That(ages, Contains.Key(key));
            AssertTypesAndAmounts(key, ages[key]);
        }

        private static Dictionary<string, Dictionary<string, int>> GetAges()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[RaceConstants.BaseRaces.Aasimar] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 45,
                [RaceConstants.Ages.Old] = 68,
                [RaceConstants.Ages.Venerable] = 90,
            };
            data[RaceConstants.BaseRaces.AquaticElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.Azer] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.BlueSlaad] = new()
            {
                [RaceConstants.Ages.Adulthood] = 1,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.Bugbear] = new()
            {
                [RaceConstants.Ages.Adulthood] = 11,
                [RaceConstants.Ages.MiddleAge] = 30,
                [RaceConstants.Ages.Old] = 45,
                [RaceConstants.Ages.Venerable] = 60,
            };
            data[RaceConstants.BaseRaces.Centaur] = new()
            {
                [RaceConstants.Ages.Adulthood] = 13,
                [RaceConstants.Ages.MiddleAge] = 55,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 90,
            };
            data[RaceConstants.BaseRaces.CloudGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 120,
                [RaceConstants.Ages.Old] = 260,
                [RaceConstants.Ages.Venerable] = 300,
            };
            data[RaceConstants.BaseRaces.DeathSlaad] = new()
            {
                [RaceConstants.Ages.Adulthood] = 100,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.DeepDwarf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.DeepHalfling] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 100,
            };
            data[RaceConstants.BaseRaces.Derro] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.Doppelganger] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.Drow] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.DuergarDwarf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.FireGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 35,
                [RaceConstants.Ages.MiddleAge] = 105,
                [RaceConstants.Ages.Old] = 228,
                [RaceConstants.Ages.Venerable] = 263,
            };
            data[RaceConstants.BaseRaces.ForestGnome] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 100,
                [RaceConstants.Ages.Old] = 150,
                [RaceConstants.Ages.Venerable] = 200,
            };
            data[RaceConstants.BaseRaces.FrostGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 25,
                [RaceConstants.Ages.MiddleAge] = 75,
                [RaceConstants.Ages.Old] = 163,
                [RaceConstants.Ages.Venerable] = 188,
            };
            data[RaceConstants.BaseRaces.Gargoyle] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 500,
                [RaceConstants.Ages.Old] = 1000,
                [RaceConstants.Ages.Venerable] = 1500,
            };
            data[RaceConstants.BaseRaces.Githyanki] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 100,
            };
            data[RaceConstants.BaseRaces.Githzerai] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 100,
            };
            data[RaceConstants.BaseRaces.Gnoll] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 80,
            };
            data[RaceConstants.BaseRaces.Goblin] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 20,
                [RaceConstants.Ages.Old] = 30,
                [RaceConstants.Ages.Venerable] = 40,
            };
            data[RaceConstants.BaseRaces.GrayElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.GraySlaad] = new()
            {
                [RaceConstants.Ages.Adulthood] = 100,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.GreenSlaad] = new()
            {
                [RaceConstants.Ages.Adulthood] = 1,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.Grimlock] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.HalfElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 62,
                [RaceConstants.Ages.Old] = 93,
                [RaceConstants.Ages.Venerable] = 125,
            };
            data[RaceConstants.BaseRaces.HalfOrc] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 30,
                [RaceConstants.Ages.Old] = 45,
                [RaceConstants.Ages.Venerable] = 60,
            };
            data[RaceConstants.BaseRaces.Harpy] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 25,
                [RaceConstants.Ages.Old] = 50,
                [RaceConstants.Ages.Venerable] = 80,
            };
            data[RaceConstants.BaseRaces.HighElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.HillDwarf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.HillGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 60,
                [RaceConstants.Ages.Old] = 130,
                [RaceConstants.Ages.Venerable] = 150,
            };
            data[RaceConstants.BaseRaces.Hobgoblin] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 30,
                [RaceConstants.Ages.Old] = 45,
                [RaceConstants.Ages.Venerable] = 60,
            };
            data[RaceConstants.BaseRaces.HoundArchon] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 72,
                [RaceConstants.Ages.Old] = 144,
                [RaceConstants.Ages.Venerable] = 216,
            };
            data[RaceConstants.BaseRaces.Human] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.Janni] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.Kapoacinth] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 500,
                [RaceConstants.Ages.Old] = 1000,
                [RaceConstants.Ages.Venerable] = 1500,
            };
            data[RaceConstants.BaseRaces.Kobold] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 20,
                [RaceConstants.Ages.Old] = 30,
                [RaceConstants.Ages.Venerable] = 40,
            };
            data[RaceConstants.BaseRaces.KuoToa] = new()
            {
                [RaceConstants.Ages.Adulthood] = 10,
                [RaceConstants.Ages.MiddleAge] = 20,
                [RaceConstants.Ages.Old] = 40,
                [RaceConstants.Ages.Venerable] = 50,
            };
            data[RaceConstants.BaseRaces.LightfootHalfling] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 100,
            };
            data[RaceConstants.BaseRaces.Lizardfolk] = new()
            {
                [RaceConstants.Ages.Adulthood] = 10,
                [RaceConstants.Ages.MiddleAge] = 30,
                [RaceConstants.Ages.Old] = 50,
                [RaceConstants.Ages.Venerable] = 65,
            };
            data[RaceConstants.BaseRaces.Locathah] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.Merfolk] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 62,
                [RaceConstants.Ages.Old] = 93,
                [RaceConstants.Ages.Venerable] = 125,
            };
            data[RaceConstants.BaseRaces.Merrow] = new()
            {
                [RaceConstants.Ages.Adulthood] = 30,
                [RaceConstants.Ages.MiddleAge] = 60,
                [RaceConstants.Ages.Old] = 80,
                [RaceConstants.Ages.Venerable] = 120,
            };
            data[RaceConstants.BaseRaces.MindFlayer] = new()
            {
                [RaceConstants.Ages.Adulthood] = 18,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 80,
                [RaceConstants.Ages.Venerable] = 115,
            };
            data[RaceConstants.BaseRaces.Minotaur] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 30,
                [RaceConstants.Ages.Old] = 45,
                [RaceConstants.Ages.Venerable] = 60,
            };
            data[RaceConstants.BaseRaces.MountainDwarf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 125,
                [RaceConstants.Ages.Old] = 188,
                [RaceConstants.Ages.Venerable] = 250,
            };
            data[RaceConstants.BaseRaces.Mummy] = new()
            {
                [RaceConstants.Ages.Adulthood] = 100,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.Ogre] = new()
            {
                [RaceConstants.Ages.Adulthood] = 30,
                [RaceConstants.Ages.MiddleAge] = 60,
                [RaceConstants.Ages.Old] = 80,
                [RaceConstants.Ages.Venerable] = 120,
            };
            data[RaceConstants.BaseRaces.OgreMage] = new()
            {
                [RaceConstants.Ages.Adulthood] = 30,
                [RaceConstants.Ages.MiddleAge] = 60,
                [RaceConstants.Ages.Old] = 80,
                [RaceConstants.Ages.Venerable] = 120,
            };
            data[RaceConstants.BaseRaces.Orc] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 20,
                [RaceConstants.Ages.Old] = 30,
                [RaceConstants.Ages.Venerable] = 40,
            };
            data[RaceConstants.BaseRaces.Pixie] = new()
            {
                [RaceConstants.Ages.Adulthood] = 2,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.Rakshasa] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 53,
                [RaceConstants.Ages.Venerable] = 70,
            };
            data[RaceConstants.BaseRaces.RedSlaad] = new()
            {
                [RaceConstants.Ages.Adulthood] = 1,
                [RaceConstants.Ages.MiddleAge] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Old] = RaceConstants.Ages.Ageless,
                [RaceConstants.Ages.Venerable] = RaceConstants.Ages.Ageless,
            };
            data[RaceConstants.BaseRaces.RockGnome] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 100,
                [RaceConstants.Ages.Old] = 150,
                [RaceConstants.Ages.Venerable] = 200,
            };
            data[RaceConstants.BaseRaces.Sahuagin] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 75,
            };
            data[RaceConstants.BaseRaces.Satyr] = new()
            {
                [RaceConstants.Ages.Adulthood] = 30,
                [RaceConstants.Ages.MiddleAge] = 100,
                [RaceConstants.Ages.Old] = 150,
                [RaceConstants.Ages.Venerable] = 200,
            };
            data[RaceConstants.BaseRaces.Scorpionfolk] = new()
            {
                [RaceConstants.Ages.Adulthood] = 14,
                [RaceConstants.Ages.MiddleAge] = 35,
                [RaceConstants.Ages.Old] = 55,
                [RaceConstants.Ages.Venerable] = 75,
            };
            data[RaceConstants.BaseRaces.Scrag] = new()
            {
                [RaceConstants.Ages.Adulthood] = 10,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 80,
            };
            data[RaceConstants.BaseRaces.StoneGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 80,
                [RaceConstants.Ages.MiddleAge] = 240,
                [RaceConstants.Ages.Old] = 460,
                [RaceConstants.Ages.Venerable] = 600,
            };
            data[RaceConstants.BaseRaces.StoneGiantElder] = new()
            {
                [RaceConstants.Ages.Adulthood] = 80,
                [RaceConstants.Ages.MiddleAge] = 240,
                [RaceConstants.Ages.Old] = 460,
                [RaceConstants.Ages.Venerable] = 600,
            };
            data[RaceConstants.BaseRaces.StormGiant] = new()
            {
                [RaceConstants.Ages.Adulthood] = 60,
                [RaceConstants.Ages.MiddleAge] = 180,
                [RaceConstants.Ages.Old] = 390,
                [RaceConstants.Ages.Venerable] = 450,
            };
            data[RaceConstants.BaseRaces.Svirfneblin] = new()
            {
                [RaceConstants.Ages.Adulthood] = 40,
                [RaceConstants.Ages.MiddleAge] = 100,
                [RaceConstants.Ages.Old] = 150,
                [RaceConstants.Ages.Venerable] = 200,
            };
            data[RaceConstants.BaseRaces.TallfellowHalfling] = new()
            {
                [RaceConstants.Ages.Adulthood] = 20,
                [RaceConstants.Ages.MiddleAge] = 50,
                [RaceConstants.Ages.Old] = 75,
                [RaceConstants.Ages.Venerable] = 100,
            };
            data[RaceConstants.BaseRaces.Tiefling] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 45,
                [RaceConstants.Ages.Old] = 68,
                [RaceConstants.Ages.Venerable] = 90,
            };
            data[RaceConstants.BaseRaces.Troglodyte] = new()
            {
                [RaceConstants.Ages.Adulthood] = 12,
                [RaceConstants.Ages.MiddleAge] = 20,
                [RaceConstants.Ages.Old] = 30,
                [RaceConstants.Ages.Venerable] = 40,
            };
            data[RaceConstants.BaseRaces.Troll] = new()
            {
                [RaceConstants.Ages.Adulthood] = 10,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 80,
            };
            data[RaceConstants.BaseRaces.WildElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.WoodElf] = new()
            {
                [RaceConstants.Ages.Adulthood] = 110,
                [RaceConstants.Ages.MiddleAge] = 175,
                [RaceConstants.Ages.Old] = 263,
                [RaceConstants.Ages.Venerable] = 350,
            };
            data[RaceConstants.BaseRaces.YuanTiAbomination] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 75,
            };
            data[RaceConstants.BaseRaces.YuanTiHalfblood] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 75,
            };
            data[RaceConstants.BaseRaces.YuanTiPureblood] = new()
            {
                [RaceConstants.Ages.Adulthood] = 15,
                [RaceConstants.Ages.MiddleAge] = 40,
                [RaceConstants.Ages.Old] = 60,
                [RaceConstants.Ages.Venerable] = 75,
            };

            return data;
        }
    }
}
