using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Races
{
    [TestFixture]
    public class HeightsTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> heights;

        protected override string tableName => TableNameConstants.Set.Adjustments.Heights;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            heights = GetHeights();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(heights.Keys);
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
        public void Heights(string key)
        {
            Assert.That(heights, Contains.Key(key));
            AssertTypesAndAmounts(key, heights[key]);
        }

        private static Dictionary<string, Dictionary<string, int>> GetHeights()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[RaceConstants.BaseRaces.Aasimar] = new()
            {
                ["Female"] = 60,
                ["Male"] = 62,
            };
            data[RaceConstants.BaseRaces.AquaticElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.Azer] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.BlueSlaad] = new()
            {
                ["Female"] = 114,
                ["Male"] = 114,
            };
            data[RaceConstants.BaseRaces.Bugbear] = new()
            {
                ["Female"] = 66,
                ["Male"] = 66,
            };
            data[RaceConstants.BaseRaces.Centaur] = new()
            {
                ["Female"] = 71,
                ["Male"] = 71,
            };
            data[RaceConstants.BaseRaces.CloudGiant] = new()
            {
                ["Female"] = 198,
                ["Male"] = 204,
            };
            data[RaceConstants.BaseRaces.DeathSlaad] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.DeepDwarf] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.DeepHalfling] = new()
            {
                ["Female"] = 30,
                ["Male"] = 32,
            };
            data[RaceConstants.BaseRaces.Derro] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.Doppelganger] = new()
            {
                ["Female"] = 66,
                ["Male"] = 66,
            };
            data[RaceConstants.BaseRaces.Drow] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.DuergarDwarf] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.FireGiant] = new()
            {
                ["Female"] = 126,
                ["Male"] = 132,
            };
            data[RaceConstants.BaseRaces.ForestGnome] = new()
            {
                ["Female"] = 34,
                ["Male"] = 36,
            };
            data[RaceConstants.BaseRaces.FrostGiant] = new()
            {
                ["Female"] = 162,
                ["Male"] = 168,
            };
            data[RaceConstants.BaseRaces.Gargoyle] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Githyanki] = new()
            {
                ["Female"] = 63,
                ["Male"] = 66,
            };
            data[RaceConstants.BaseRaces.Githzerai] = new()
            {
                ["Female"] = 63,
                ["Male"] = 66,
            };
            data[RaceConstants.BaseRaces.Gnoll] = new()
            {
                ["Female"] = 63,
                ["Male"] = 66,
            };
            data[RaceConstants.BaseRaces.Goblin] = new()
            {
                ["Female"] = 30,
                ["Male"] = 32,
            };
            data[RaceConstants.BaseRaces.GrayElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.GraySlaad] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.GreenSlaad] = new()
            {
                ["Female"] = 114,
                ["Male"] = 114,
            };
            data[RaceConstants.BaseRaces.Grimlock] = new()
            {
                ["Female"] = 58,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.HalfElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 55,
            };
            data[RaceConstants.BaseRaces.HalfOrc] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Harpy] = new()
            {
                ["Female"] = 55,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.HighElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.HillDwarf] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.HillGiant] = new()
            {
                ["Female"] = 108,
                ["Male"] = 114,
            };
            data[RaceConstants.BaseRaces.Hobgoblin] = new()
            {
                ["Female"] = 48,
                ["Male"] = 50,
            };
            data[RaceConstants.BaseRaces.HoundArchon] = new()
            {
                ["Female"] = 70,
                ["Male"] = 72,
            };
            data[RaceConstants.BaseRaces.Human] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Janni] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Kapoacinth] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Kobold] = new()
            {
                ["Female"] = 28,
                ["Male"] = 30,
            };
            data[RaceConstants.BaseRaces.KuoToa] = new()
            {
                ["Female"] = 59,
                ["Male"] = 57,
            };
            data[RaceConstants.BaseRaces.LightfootHalfling] = new()
            {
                ["Female"] = 30,
                ["Male"] = 32,
            };
            data[RaceConstants.BaseRaces.Lizardfolk] = new()
            {
                ["Female"] = 50,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.Locathah] = new()
            {
                ["Female"] = 50,
                ["Male"] = 50,
            };
            data[RaceConstants.BaseRaces.Merfolk] = new()
            {
                ["Female"] = 57,
                ["Male"] = 57,
            };
            data[RaceConstants.BaseRaces.Merrow] = new()
            {
                ["Female"] = 100,
                ["Male"] = 108,
            };
            data[RaceConstants.BaseRaces.MindFlayer] = new()
            {
                ["Female"] = 72,
                ["Male"] = 74,
            };
            data[RaceConstants.BaseRaces.Minotaur] = new()
            {
                ["Female"] = 74,
                ["Male"] = 78,
            };
            data[RaceConstants.BaseRaces.MountainDwarf] = new()
            {
                ["Female"] = 43,
                ["Male"] = 45,
            };
            data[RaceConstants.BaseRaces.Mummy] = new()
            {
                ["Female"] = 56,
                ["Male"] = 56,
            };
            data[RaceConstants.BaseRaces.Ogre] = new()
            {
                ["Female"] = 100,
                ["Male"] = 108,
            };
            data[RaceConstants.BaseRaces.OgreMage] = new()
            {
                ["Female"] = 100,
                ["Male"] = 108,
            };
            data[RaceConstants.BaseRaces.Orc] = new()
            {
                ["Female"] = 57,
                ["Male"] = 61,
            };
            data[RaceConstants.BaseRaces.Pixie] = new()
            {
                ["Female"] = 14,
                ["Male"] = 18,
            };
            data[RaceConstants.BaseRaces.Rakshasa] = new()
            {
                ["Female"] = 53,
                ["Male"] = 58,
            };
            data[RaceConstants.BaseRaces.RedSlaad] = new()
            {
                ["Female"] = 90,
                ["Male"] = 90,
            };
            data[RaceConstants.BaseRaces.RockGnome] = new()
            {
                ["Female"] = 34,
                ["Male"] = 36,
            };
            data[RaceConstants.BaseRaces.Sahuagin] = new()
            {
                ["Female"] = 56,
                ["Male"] = 56,
            };
            data[RaceConstants.BaseRaces.Satyr] = new()
            {
                ["Female"] = 65,
                ["Male"] = 70,
            };
            data[RaceConstants.BaseRaces.Scorpionfolk] = new()
            {
                ["Female"] = 72,
                ["Male"] = 70,
            };
            data[RaceConstants.BaseRaces.Scrag] = new()
            {
                ["Female"] = 102,
                ["Male"] = 96,
            };
            data[RaceConstants.BaseRaces.StoneGiant] = new()
            {
                ["Female"] = 126,
                ["Male"] = 132,
            };
            data[RaceConstants.BaseRaces.StoneGiantElder] = new()
            {
                ["Female"] = 126,
                ["Male"] = 132,
            };
            data[RaceConstants.BaseRaces.StormGiant] = new()
            {
                ["Female"] = 234,
                ["Male"] = 240,
            };
            data[RaceConstants.BaseRaces.Svirfneblin] = new()
            {
                ["Female"] = 34,
                ["Male"] = 36,
            };
            data[RaceConstants.BaseRaces.TallfellowHalfling] = new()
            {
                ["Female"] = 46,
                ["Male"] = 48,
            };
            data[RaceConstants.BaseRaces.Tiefling] = new()
            {
                ["Female"] = 60,
                ["Male"] = 62,
            };
            data[RaceConstants.BaseRaces.Troglodyte] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.Troll] = new()
            {
                ["Female"] = 102,
                ["Male"] = 96,
            };
            data[RaceConstants.BaseRaces.WildElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.WoodElf] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.YuanTiAbomination] = new()
            {
                ["Female"] = 96,
                ["Male"] = 96,
            };
            data[RaceConstants.BaseRaces.YuanTiHalfblood] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };
            data[RaceConstants.BaseRaces.YuanTiPureblood] = new()
            {
                ["Female"] = 53,
                ["Male"] = 53,
            };

            return data;
        }
    }
}
