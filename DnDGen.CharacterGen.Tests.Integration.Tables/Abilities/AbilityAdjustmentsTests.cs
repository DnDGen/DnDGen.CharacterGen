using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Abilities
{
    [TestFixture]
    public class AbilityAdjustmentsTests : TypeAndAmountTests
    {
        private Dictionary<string, Dictionary<string, int>> abilityAdjustments;

        protected override string tableName => TableNameConstants.Set.Adjustments.AbilityAdjustments;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            abilityAdjustments = GetAbilityAdjustments();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(abilityAdjustments.Keys);
        }

        [Test]
        public void AllBaseRacesHaveAbilityAdjustments()
        {
            var groups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups);
            Assert.That(table.Keys, Is.SupersetOf(groups[GroupConstants.All]));
        }

        [Test]
        public void AllMetaracesHaveAbilityAdjustments()
        {
            var groups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups);
            Assert.That(table.Keys, Is.SupersetOf(groups[GroupConstants.All]));
        }

        [TestCase(RaceConstants.Ages.Adulthood)]
        [TestCase(RaceConstants.Ages.MiddleAge)]
        [TestCase(RaceConstants.Ages.Old)]
        [TestCase(RaceConstants.Ages.Venerable)]
        [TestCase(RaceConstants.BaseRaces.Aasimar)]
        [TestCase(RaceConstants.Metaraces.None)]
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
        [TestCase(RaceConstants.Metaraces.Wereboar_Dire)]
        [TestCase(RaceConstants.Metaraces.Werewolf_Dire)]
        [TestCase(RaceConstants.BaseRaces.Doppelganger)]
        [TestCase(RaceConstants.BaseRaces.Drow)]
        [TestCase(RaceConstants.BaseRaces.DuergarDwarf)]
        [TestCase(RaceConstants.BaseRaces.FireGiant)]
        [TestCase(RaceConstants.BaseRaces.ForestGnome)]
        [TestCase(RaceConstants.BaseRaces.FrostGiant)]
        [TestCase(RaceConstants.BaseRaces.Gargoyle)]
        [TestCase(RaceConstants.Metaraces.Ghost)]
        [TestCase(RaceConstants.BaseRaces.Githyanki)]
        [TestCase(RaceConstants.BaseRaces.Githzerai)]
        [TestCase(RaceConstants.BaseRaces.Gnoll)]
        [TestCase(RaceConstants.BaseRaces.Goblin)]
        [TestCase(RaceConstants.BaseRaces.GrayElf)]
        [TestCase(RaceConstants.BaseRaces.GraySlaad)]
        [TestCase(RaceConstants.BaseRaces.GreenSlaad)]
        [TestCase(RaceConstants.BaseRaces.Grimlock)]
        [TestCase(RaceConstants.Metaraces.HalfCelestial)]
        [TestCase(RaceConstants.Metaraces.HalfDragon)]
        [TestCase(RaceConstants.BaseRaces.HalfElf)]
        [TestCase(RaceConstants.Metaraces.HalfFiend)]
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
        [TestCase(RaceConstants.Metaraces.Lich)]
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
        [TestCase(RaceConstants.Metaraces.Vampire)]
        [TestCase(RaceConstants.Metaraces.Werebear)]
        [TestCase(RaceConstants.Metaraces.Wereboar)]
        [TestCase(RaceConstants.Metaraces.Wererat)]
        [TestCase(RaceConstants.Metaraces.Weretiger)]
        [TestCase(RaceConstants.Metaraces.Werewolf)]
        [TestCase(RaceConstants.BaseRaces.WildElf)]
        [TestCase(RaceConstants.BaseRaces.WoodElf)]
        [TestCase(RaceConstants.BaseRaces.YuanTiAbomination)]
        [TestCase(RaceConstants.BaseRaces.YuanTiHalfblood)]
        [TestCase(RaceConstants.BaseRaces.YuanTiPureblood)]
        public void AbilityAdjustments(string key)
        {
            Assert.That(abilityAdjustments, Contains.Key(key));
            AssertTypesAndAmounts(key, abilityAdjustments[key]);
        }

        private static Dictionary<string, Dictionary<string, int>> GetAbilityAdjustments()
        {
            var data = new Dictionary<string, Dictionary<string, int>>();

            data[RaceConstants.Ages.Adulthood] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.Ages.MiddleAge] = new()
            {
                [AbilityConstants.Charisma] = 1,
                [AbilityConstants.Constitution] = -1,
                [AbilityConstants.Dexterity] = -1,
                [AbilityConstants.Intelligence] = 1,
                [AbilityConstants.Strength] = -1,
                [AbilityConstants.Wisdom] = 1,
            };
            data[RaceConstants.Ages.Old] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = -3,
                [AbilityConstants.Dexterity] = -3,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = -3,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Ages.Venerable] = new()
            {
                [AbilityConstants.Charisma] = 3,
                [AbilityConstants.Constitution] = -6,
                [AbilityConstants.Dexterity] = -6,
                [AbilityConstants.Intelligence] = 3,
                [AbilityConstants.Strength] = -6,
                [AbilityConstants.Wisdom] = 3,
            };
            data[RaceConstants.BaseRaces.Aasimar] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.None] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.AquaticElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Azer] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.BlueSlaad] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 12,
                [AbilityConstants.Wisdom] = -4,
            };
            data[RaceConstants.BaseRaces.Bugbear] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Centaur] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.CloudGiant] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 12,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 24,
                [AbilityConstants.Wisdom] = 6,
            };
            data[RaceConstants.BaseRaces.DeathSlaad] = new()
            {
                [AbilityConstants.Charisma] = 8,
                [AbilityConstants.Constitution] = 10,
                [AbilityConstants.Dexterity] = 12,
                [AbilityConstants.Intelligence] = 8,
                [AbilityConstants.Strength] = 10,
                [AbilityConstants.Wisdom] = 8,
            };
            data[RaceConstants.BaseRaces.DeepDwarf] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.DeepHalfling] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Derro] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = -6,
            };
            data[RaceConstants.Metaraces.Wereboar_Dire] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Werewolf_Dire] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.Doppelganger] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Drow] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = -2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.DuergarDwarf] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.FireGiant] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 10,
                [AbilityConstants.Dexterity] = -2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 20,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.ForestGnome] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.FrostGiant] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 10,
                [AbilityConstants.Dexterity] = -2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 18,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Gargoyle] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.Metaraces.Ghost] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Githyanki] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = -2,
            };
            data[RaceConstants.BaseRaces.Githzerai] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 6,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.Gnoll] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Goblin] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.GrayElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = -2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.GraySlaad] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 10,
                [AbilityConstants.Dexterity] = 6,
                [AbilityConstants.Intelligence] = 4,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.GreenSlaad] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 12,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Grimlock] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = -2,
            };
            data[RaceConstants.Metaraces.HalfCelestial] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.Metaraces.HalfDragon] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.HalfElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.Metaraces.HalfFiend] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 4,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.HalfOrc] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Harpy] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.HighElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = -2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.HillDwarf] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.HillGiant] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = -2,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 14,
                [AbilityConstants.Wisdom] = -4,
            };
            data[RaceConstants.BaseRaces.Hobgoblin] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.HoundArchon] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Human] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Janni] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 4,
                [AbilityConstants.Strength] = 6,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Kapoacinth] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Kobold] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = -2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -4,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.KuoToa] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.Metaraces.Lich] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.LightfootHalfling] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Lizardfolk] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Locathah] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Merfolk] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Merrow] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 10,
                [AbilityConstants.Wisdom] = -4,
            };
            data[RaceConstants.BaseRaces.MindFlayer] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 8,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 6,
            };
            data[RaceConstants.BaseRaces.Minotaur] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.MountainDwarf] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Mummy] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 14,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Ogre] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 10,
                [AbilityConstants.Wisdom] = -4,
            };
            data[RaceConstants.BaseRaces.OgreMage] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 6,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 4,
                [AbilityConstants.Strength] = 10,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Orc] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = -2,
            };
            data[RaceConstants.BaseRaces.Pixie] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 8,
                [AbilityConstants.Intelligence] = 6,
                [AbilityConstants.Strength] = -4,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Rakshasa] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 6,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.RedSlaad] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 6,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 10,
                [AbilityConstants.Wisdom] = -4,
            };
            data[RaceConstants.BaseRaces.RockGnome] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Sahuagin] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 4,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.Satyr] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.Scorpionfolk] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Scrag] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 12,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 12,
                [AbilityConstants.Wisdom] = -2,
            };
            data[RaceConstants.BaseRaces.StoneGiant] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 16,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.StoneGiantElder] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 8,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 16,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.StormGiant] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 12,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 6,
                [AbilityConstants.Strength] = 28,
                [AbilityConstants.Wisdom] = 4,
            };
            data[RaceConstants.BaseRaces.Svirfneblin] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.TallfellowHalfling] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = -2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Tiefling] = new()
            {
                [AbilityConstants.Charisma] = -2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Troglodyte] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 4,
                [AbilityConstants.Dexterity] = -2,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.Troll] = new()
            {
                [AbilityConstants.Charisma] = -4,
                [AbilityConstants.Constitution] = 12,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = -4,
                [AbilityConstants.Strength] = 12,
                [AbilityConstants.Wisdom] = -2,
            };
            data[RaceConstants.Metaraces.Vampire] = new()
            {
                [AbilityConstants.Charisma] = 4,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 4,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 6,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Werebear] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Wereboar] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Wererat] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Weretiger] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.Metaraces.Werewolf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 0,
                [AbilityConstants.Intelligence] = 0,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 2,
            };
            data[RaceConstants.BaseRaces.WildElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.WoodElf] = new()
            {
                [AbilityConstants.Charisma] = 0,
                [AbilityConstants.Constitution] = -2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = -2,
                [AbilityConstants.Strength] = 2,
                [AbilityConstants.Wisdom] = 0,
            };
            data[RaceConstants.BaseRaces.YuanTiAbomination] = new()
            {
                [AbilityConstants.Charisma] = 8,
                [AbilityConstants.Constitution] = 6,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 10,
                [AbilityConstants.Strength] = 8,
                [AbilityConstants.Wisdom] = 10,
            };
            data[RaceConstants.BaseRaces.YuanTiHalfblood] = new()
            {
                [AbilityConstants.Charisma] = 6,
                [AbilityConstants.Constitution] = 2,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 8,
                [AbilityConstants.Strength] = 4,
                [AbilityConstants.Wisdom] = 8,
            };
            data[RaceConstants.BaseRaces.YuanTiPureblood] = new()
            {
                [AbilityConstants.Charisma] = 2,
                [AbilityConstants.Constitution] = 0,
                [AbilityConstants.Dexterity] = 2,
                [AbilityConstants.Intelligence] = 2,
                [AbilityConstants.Strength] = 0,
                [AbilityConstants.Wisdom] = 0,
            };

            return data;
        }
    }
}
