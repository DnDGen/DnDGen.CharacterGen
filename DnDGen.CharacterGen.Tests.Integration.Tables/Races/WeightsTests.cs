using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Races
{
    [TestFixture]
    public class WeightsTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> weights;

        protected override string tableName => TableNameConstants.Set.Adjustments.Weights;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            weights = GetWeights();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(weights.Keys);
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
        [TestCase(RaceConstants.BaseRaces.WoodElf)]
        [TestCase(RaceConstants.BaseRaces.WildElf)]
        [TestCase(RaceConstants.BaseRaces.YuanTiAbomination)]
        [TestCase(RaceConstants.BaseRaces.YuanTiHalfblood)]
        [TestCase(RaceConstants.BaseRaces.YuanTiPureblood)]
        public void Weights(string key)
        {
            Assert.That(weights, Contains.Key(key));
            AssertTypesAndAmounts(key, weights[key]);
        }

        private static Dictionary<string, Dictionary<string, int>> GetWeights()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[RaceConstants.BaseRaces.Aasimar] = new()
            {
                ["Female"] = 90,
                ["Male"] = 110,
            };
            data[RaceConstants.BaseRaces.AquaticElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.Azer] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.BlueSlaad] = new()
            {
                ["Female"] = 900,
                ["Male"] = 900,
            };
            data[RaceConstants.BaseRaces.Bugbear] = new()
            {
                ["Female"] = 250,
                ["Male"] = 250,
            };
            data[RaceConstants.BaseRaces.Centaur] = new()
            {
                ["Female"] = 365,
                ["Male"] = 400,
            };
            data[RaceConstants.BaseRaces.CloudGiant] = new()
            {
                ["Female"] = 4200,
                ["Male"] = 4300,
            };
            data[RaceConstants.BaseRaces.DeathSlaad] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.DeepDwarf] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.DeepHalfling] = new()
            {
                ["Female"] = 25,
                ["Male"] = 30,
            };
            data[RaceConstants.BaseRaces.Derro] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.Doppelganger] = new()
            {
                ["Female"] = 120,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Drow] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.DuergarDwarf] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.FireGiant] = new()
            {
                ["Female"] = 6200,
                ["Male"] = 6300,
            };
            data[RaceConstants.BaseRaces.ForestGnome] = new()
            {
                ["Female"] = 35,
                ["Male"] = 40,
            };
            data[RaceConstants.BaseRaces.FrostGiant] = new()
            {
                ["Female"] = 2000,
                ["Male"] = 2100,
            };
            data[RaceConstants.BaseRaces.Gargoyle] = new()
            {
                ["Female"] = 220,
                ["Male"] = 300,
            };
            data[RaceConstants.BaseRaces.Githyanki] = new()
            {
                ["Female"] = 130,
                ["Male"] = 140,
            };
            data[RaceConstants.BaseRaces.Githzerai] = new()
            {
                ["Female"] = 130,
                ["Male"] = 140,
            };
            data[RaceConstants.BaseRaces.Gnoll] = new()
            {
                ["Female"] = 150,
                ["Male"] = 170,
            };
            data[RaceConstants.BaseRaces.Goblin] = new()
            {
                ["Female"] = 25,
                ["Male"] = 30,
            };
            data[RaceConstants.BaseRaces.GrayElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.GraySlaad] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.GreenSlaad] = new()
            {
                ["Female"] = 900,
                ["Male"] = 900,
            };
            data[RaceConstants.BaseRaces.Grimlock] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.HalfElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 100,
            };
            data[RaceConstants.BaseRaces.HalfOrc] = new()
            {
                ["Female"] = 110,
                ["Male"] = 150,
            };
            data[RaceConstants.BaseRaces.Harpy] = new()
            {
                ["Female"] = 50,
                ["Male"] = 65,
            };
            data[RaceConstants.BaseRaces.HighElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.HillDwarf] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.HillGiant] = new()
            {
                ["Female"] = 300,
                ["Male"] = 400,
            };
            data[RaceConstants.BaseRaces.Hobgoblin] = new()
            {
                ["Female"] = 145,
                ["Male"] = 165,
            };
            data[RaceConstants.BaseRaces.HoundArchon] = new()
            {
                ["Female"] = 150,
                ["Male"] = 180,
            };
            data[RaceConstants.BaseRaces.Human] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Janni] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Kapoacinth] = new()
            {
                ["Female"] = 220,
                ["Male"] = 300,
            };
            data[RaceConstants.BaseRaces.Kobold] = new()
            {
                ["Female"] = 20,
                ["Male"] = 25,
            };
            data[RaceConstants.BaseRaces.KuoToa] = new()
            {
                ["Female"] = 90,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.LightfootHalfling] = new()
            {
                ["Female"] = 25,
                ["Male"] = 30,
            };
            data[RaceConstants.BaseRaces.Lizardfolk] = new()
            {
                ["Female"] = 130,
                ["Male"] = 150,
            };
            data[RaceConstants.BaseRaces.Locathah] = new()
            {
                ["Female"] = 120,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Merfolk] = new()
            {
                ["Female"] = 35,
                ["Male"] = 40,
            };
            data[RaceConstants.BaseRaces.Merrow] = new()
            {
                ["Female"] = 600,
                ["Male"] = 620,
            };
            data[RaceConstants.BaseRaces.MindFlayer] = new()
            {
                ["Female"] = 105,
                ["Male"] = 110,
            };
            data[RaceConstants.BaseRaces.Minotaur] = new()
            {
                ["Female"] = 400,
                ["Male"] = 500,
            };
            data[RaceConstants.BaseRaces.MountainDwarf] = new()
            {
                ["Female"] = 100,
                ["Male"] = 130,
            };
            data[RaceConstants.BaseRaces.Mummy] = new()
            {
                ["Female"] = 100,
                ["Male"] = 100,
            };
            data[RaceConstants.BaseRaces.Ogre] = new()
            {
                ["Female"] = 600,
                ["Male"] = 620,
            };
            data[RaceConstants.BaseRaces.OgreMage] = new()
            {
                ["Female"] = 600,
                ["Male"] = 620,
            };
            data[RaceConstants.BaseRaces.Orc] = new()
            {
                ["Female"] = 120,
                ["Male"] = 160,
            };
            data[RaceConstants.BaseRaces.Pixie] = new()
            {
                ["Female"] = 4,
                ["Male"] = 6,
            };
            data[RaceConstants.BaseRaces.Rakshasa] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.RedSlaad] = new()
            {
                ["Female"] = 550,
                ["Male"] = 550,
            };
            data[RaceConstants.BaseRaces.RockGnome] = new()
            {
                ["Female"] = 35,
                ["Male"] = 40,
            };
            data[RaceConstants.BaseRaces.Sahuagin] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Satyr] = new()
            {
                ["Female"] = 130,
                ["Male"] = 170,
            };
            data[RaceConstants.BaseRaces.Scorpionfolk] = new()
            {
                ["Female"] = 260,
                ["Male"] = 240,
            };
            data[RaceConstants.BaseRaces.Scrag] = new()
            {
                ["Female"] = 450,
                ["Male"] = 440,
            };
            data[RaceConstants.BaseRaces.StoneGiant] = new()
            {
                ["Female"] = 700,
                ["Male"] = 800,
            };
            data[RaceConstants.BaseRaces.StoneGiantElder] = new()
            {
                ["Female"] = 700,
                ["Male"] = 800,
            };
            data[RaceConstants.BaseRaces.StormGiant] = new()
            {
                ["Female"] = 11200,
                ["Male"] = 11300,
            };
            data[RaceConstants.BaseRaces.Svirfneblin] = new()
            {
                ["Female"] = 35,
                ["Male"] = 40,
            };
            data[RaceConstants.BaseRaces.TallfellowHalfling] = new()
            {
                ["Female"] = 25,
                ["Male"] = 30,
            };
            data[RaceConstants.BaseRaces.Tiefling] = new()
            {
                ["Female"] = 90,
                ["Male"] = 110,
            };
            data[RaceConstants.BaseRaces.Troglodyte] = new()
            {
                ["Female"] = 120,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.Troll] = new()
            {
                ["Female"] = 450,
                ["Male"] = 440,
            };
            data[RaceConstants.BaseRaces.WoodElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.WildElf] = new()
            {
                ["Female"] = 80,
                ["Male"] = 85,
            };
            data[RaceConstants.BaseRaces.YuanTiAbomination] = new()
            {
                ["Female"] = 196,
                ["Male"] = 196,
            };
            data[RaceConstants.BaseRaces.YuanTiHalfblood] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };
            data[RaceConstants.BaseRaces.YuanTiPureblood] = new()
            {
                ["Female"] = 85,
                ["Male"] = 120,
            };

            return data;
        }
    }
}
