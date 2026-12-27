using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Combats;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Magics;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.TreasureGen.Items;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data
{
    [TestFixture]
    public class RacialFeatDataTests : CollectionTests
    {
        private Dictionary<string, IEnumerable<RacialFeatDataSelection>> racialFeatData;

        protected override string tableName => TableNameConstants.Set.Collection.RacialFeatData;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            racialFeatData = GetRacialFeatData();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(racialFeatData.Keys);
        }

        [Test]
        public void AllBaseRacesHaveFeatData()
        {
            var baseRaceGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups);
            Assert.That(table.Keys, Is.SupersetOf(baseRaceGroups[GroupConstants.All]));
        }

        [Test]
        public void AllMetaracesHaveFeatData()
        {
            var metaraceGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups);
            Assert.That(table.Keys, Is.SupersetOf(metaraceGroups[GroupConstants.All]));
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
        [TestCase(RaceConstants.Metaraces.Wereboar_Dire)]
        [TestCase(RaceConstants.Metaraces.Werewolf_Dire)]
        [TestCase(RaceConstants.Metaraces.Ghost)]
        [TestCase(RaceConstants.Metaraces.HalfCelestial)]
        [TestCase(RaceConstants.Metaraces.HalfDragon)]
        [TestCase(RaceConstants.Metaraces.HalfFiend)]
        [TestCase(RaceConstants.Metaraces.Lich)]
        [TestCase(RaceConstants.Metaraces.None)]
        [TestCase(RaceConstants.Metaraces.Vampire)]
        [TestCase(RaceConstants.Metaraces.Werebear)]
        [TestCase(RaceConstants.Metaraces.Wereboar)]
        [TestCase(RaceConstants.Metaraces.Wererat)]
        [TestCase(RaceConstants.Metaraces.Weretiger)]
        [TestCase(RaceConstants.Metaraces.Werewolf)]
        [TestCase(RaceConstants.Metaraces.Species.Black)]
        [TestCase(RaceConstants.Metaraces.Species.Blue)]
        [TestCase(RaceConstants.Metaraces.Species.Brass)]
        [TestCase(RaceConstants.Metaraces.Species.Bronze)]
        [TestCase(RaceConstants.Metaraces.Species.Copper)]
        [TestCase(RaceConstants.Metaraces.Species.Gold)]
        [TestCase(RaceConstants.Metaraces.Species.Green)]
        [TestCase(RaceConstants.Metaraces.Species.Red)]
        [TestCase(RaceConstants.Metaraces.Species.Silver)]
        [TestCase(RaceConstants.Metaraces.Species.White)]
        public void RacialFeatData(string collection)
        {
            Assert.That(racialFeatData, Contains.Key(collection));
            AssertCollection(collection, [.. racialFeatData[collection].Select(DataHelper.Parse)]);
        }

        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.CorruptingGaze)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.CorruptingTouch)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.DrainingTouch)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.FrightfulMoan)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.HorrificAppearance)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.Malevolence)]
        [TestCase(RaceConstants.Metaraces.Ghost, FeatConstants.GhostSpecialAttack, FeatConstants.Telekinesis)]
        public void FeatGroupOrderDependency(string collection, string prerequisiteFeat, string dependentFeat)
        {
            var feats = table[collection].Select(DataHelper.Parse<RacialFeatDataSelection>).Select(f => f.Feat).ToList();
            var prerequisiteIndex = feats.IndexOf(prerequisiteFeat);
            var dependentIndex = feats.IndexOf(dependentFeat);

            Assert.That(prerequisiteIndex, Is.Not.Negative);
            Assert.That(dependentIndex, Is.Not.Negative);
            Assert.That(prerequisiteIndex, Is.LessThan(dependentIndex));
        }

        private static Dictionary<string, IEnumerable<RacialFeatDataSelection>> GetRacialFeatData()
        {
            var data = new Dictionary<string, IEnumerable<RacialFeatDataSelection>>
            {
                [RaceConstants.BaseRaces.Aasimar] =
            [
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daylight, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.AquaticElf] =
            [
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SuperiorLowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Gills, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Azer] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.Heat, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 13, 0, 0),
                BuildRacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.BlueSlaad] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HoldPerson, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Passwall, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Telekinesis, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SlaadFever, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SummonSlaad, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.Bugbear] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Centaur] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.CloudGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ObscuringMist, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FogCloud, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.DeathSlaad] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Telepathy, "", 0, "", 0, "", 100, 0, 0),
                BuildRacialFeat(FeatConstants.Stun, "", 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimateObjects, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FingerOfDeath, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fireball, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fly, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Identify, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Shatter, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CircleOfDeath, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CloakOfChaos, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.WordOfChaos, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Implosion, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PowerWordBlind, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be lawful to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.UseRope + " (when using to bind someone or something)", 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.BaseRaces.DeepDwarf] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 90, 0, 0),
                BuildRacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.DeepHalfling] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.BaseRaces.Derro] =
            [
                BuildRacialFeat(FeatConstants.Madness, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.PoisonUse, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SneakAttack, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daze, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SoundBurst, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.VulnerabilityToSunlight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
            ],
                [RaceConstants.BaseRaces.Doppelganger] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Change Shape)", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff + " (when reading minds)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when reading minds)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Charm", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Drow] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Will (spells and spell-like abilities)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.HandCrossbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class level to strength", 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FaerieFire, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Poison, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.DuergarDwarf] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.EnlargePerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Paralysis", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Phantasms", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Poison", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                BuildRacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.FireGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.ForestGnome] =
            [
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Orc, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Reptilian humanoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giant", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals + " (Forest animals)", 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Prestidigitation, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PassWithoutTrace, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (in wooded areas)", 0, "", 0, "", 4, 0, 0),
            ],
                [RaceConstants.BaseRaces.FrostGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.Gargoyle] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when concealed against a background of stone)", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magic to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Freeze, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Githyanki] =
            [
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.Githzerai] =
            [
                BuildRacialFeat(FeatConstants.InertialArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.Gnoll] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
            ],
                [RaceConstants.BaseRaces.Goblin] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Ride, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.GrayElf] =
            [
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.GraySlaad] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 7, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 7, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Identify, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.LightningBolt, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Shatter, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimateObjects, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fly, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PowerWordStun, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be lawful to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.BaseRaces.GreenSlaad] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 13, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ProtectionFromLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fireball, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.BaseRaces.Grimlock] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Blindsight, "", 0, "", 0, "", 40, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Gaze attacks, visual effects, illusions, and other attack forms that rely on sight", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (In mountains or underground)", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Battleaxe, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.HalfElf] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Diplomacy, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.GatherInformation, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ElvenBlood, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.HalfOrc] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.OrcBlood, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Harpy] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.CaptivatingSong, "Will save DC 13 + CHA negates", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.HighElf] =
            [
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.HillDwarf] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.HillGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.Hobgoblin] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
            ],
                [RaceConstants.BaseRaces.HoundArchon] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.AuraOfMenace, "Will DC 15 + CHA", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Petrification", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Against poison", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite (1d8)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Slam (1d4)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstEvil, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Teleport_Greater, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Tongues, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Aid, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ContinualFlame, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Message, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be evil to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 16, 0, 0),
            ],
                [RaceConstants.BaseRaces.Human] = [],
                [RaceConstants.BaseRaces.Janni] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedInitiative, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeSize, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility + " (self only)", 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CreateFoodAndWater, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.EtherealJaunt, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PlaneShift, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 10, FeatConstants.Frequencies.Hit, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ElementalEndurance, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Telepathy, "", 0, "", 0, "", 100, 0, 0),
            ],
                [RaceConstants.BaseRaces.Kapoacinth] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when concealed against a background of stone)", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magic to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Freeze, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Kobold] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.KuoToa] =
            [
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.Amphibious, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Adhesive, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightningBolt, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.KeenSight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Slippery, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.EscapeArtist, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.LightfootHalfling] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Climb, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Jump, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.BaseRaces.Lizardfolk] =
            [
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.HoldBreath, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Locathah] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Longspear, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFocus, WeaponConstants.Longspear, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Merfolk] =
            [
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Amphibious, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Merrow] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.MindFlayer] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Will", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Concentration, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Intimidate, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.MindBlast, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Tentacles (x4)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmMonster, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PlaneShift, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Extract, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Minotaur] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Greataxe, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Gore", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.PowerfulCharge, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalCunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.MountainDwarf] =
            [
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.Mummy] =
            [
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Despair, "Save DC is 14 + CHA", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MummyRot, "Save DC is 14 + CHA", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, FeatConstants.Frequencies.Hit, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Ogre] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.OgreMage] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmPerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ConeOfCold, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GaseousForm, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Sleep, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Flight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Regeneration, "", 5, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 19, 0, 0),
            ],
                [RaceConstants.BaseRaces.Orc] =
            [
                BuildRacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.BaseRaces.Pixie] =
            [
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Dodge, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFinesse, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be cold iron to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 15, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Confusion_Lesser, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectChaos, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectGood, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectLaw, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelMagic, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PermanentImage, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility_Greater, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Rakshasa] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Change Shape)", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff + " (when using Detect Thoughts)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Detect Thoughts)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (1d4) x2", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be both good and piercing to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 15, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 27, 0, 0),
            ],
                [RaceConstants.BaseRaces.RedSlaad] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Pounce, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Implant, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.StunningCroak, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SummonSlaad, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.RockGnome] =
            [
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "Giant", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals + " (burrowing animals only), duration 1 minute", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Prestidigitation, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
            ],
                [RaceConstants.BaseRaces.Sahuagin] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (within 50 miles of its home)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Profession + "/" + SkillConstants.Foci.Profession.Hunter + " (within 50 miles of its home)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.HandleAnimal + " (when working with sharks)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Talon (1d4) x2", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite (1d4-1)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Blindsense, "", 0, "", 0, "", 30, 0, 0),
                BuildRacialFeat(FeatConstants.BloodFrenzy, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Rake, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.FreshwaterSensitivity, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpeakWithSharks, "", 0, "", 0, "", 150, 0, 0),
                BuildRacialFeat(FeatConstants.WaterDependent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Satyr] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Perform, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Head butt (1d6)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be cold iron to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.Scorpionfolk] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 18, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.Poison, "DC 17, initial damage is 1d4 Dex, secondary is 1d4 Dex", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Sting (1d8)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MajorImage, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MirrorImage, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Trample, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.MountedCombat),
            ],
                [RaceConstants.BaseRaces.Scrag] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Rend, "If both claws hit, does additional 2d6 + (1.5 x Strength Bonus) damage", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Regeneration, "Only if mostly immersed in water", 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.StoneGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (in rocky terrain)", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.StoneGiantElder] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (in rocky terrain)", 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.StoneShape, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.StoneTell, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, GroupConstants.StoneGiantElderTransmutation, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.StormGiant] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WaterBreathing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FreedomOfMovement, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CallLightning, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChainLightning, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ControlWeather, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ],
                [RaceConstants.BaseRaces.Svirfneblin] =
            [
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.DodgeBonus, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "also increases by class levels", 0, "", 0, "", 11, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Underground)", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.BlindnessDeafness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Blur, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DisguiseSelf, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Nondetection, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.TallfellowHalfling] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Tiefling] =
            [
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.Troglodyte] =
            [
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 90, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Rocky area or underground)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Stench, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.Troll] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Rend, "If both claws hit, does additional 2d6 + (1.5 x Strength Bonus) damage", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Regeneration, "", 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ],
                [RaceConstants.BaseRaces.WildElf] =
            [
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.WoodElf] =
            [
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.YuanTiAbomination] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Constrict (1d6+6)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Aversion, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Poison, "Injury. Fortitude DC 17, initial damage 1d6 Con, secondary 1d6 Con", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ProduceAcid, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.AlternateForm, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChameleonPower, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 18, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Climb + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when using Chameleon Power)", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.BalefulPolymorph, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.YuanTiHalfblood] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Poison, "Injury. Fortitude DC 14, initial damage 1d6 Con, secondary 1d6 Con", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ProduceAcid, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.AlternateForm, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChameleonPower, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 16, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when using Chameleon Power)", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CauseFear, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ],
                [RaceConstants.BaseRaces.YuanTiPureblood] =
            [
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 14, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when impersonating a human)", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmPerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CauseFear, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Wereboar_Dire] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.DireBoar, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.DireBoar, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Wereboar_Dire, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Ferocity, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Endurance, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Werewolf_Dire] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.DireWolf, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.DireWolf, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Werewolf_Dire, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking by scent)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Trip, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Run, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFocus, "Bite", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Ghost] =
            [
                BuildRacialFeat(FeatConstants.GhostSpecialAttack, FeatConstants.GhostSpecialAttack, 0, string.Empty, 0, string.Empty, 0, 0, 0, randomFociQuantity: "1d3"),
                BuildRacialFeat(FeatConstants.Manifestation, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Rejuvenation, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.CorruptingGaze, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.CorruptingGaze),
                BuildRacialFeat(FeatConstants.CorruptingTouch, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.CorruptingTouch),
                BuildRacialFeat(FeatConstants.DrainingTouch, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.DrainingTouch),
                BuildRacialFeat(FeatConstants.FrightfulMoan, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.FrightfulMoan),
                BuildRacialFeat(FeatConstants.HorrificAppearance, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.HorrificAppearance),
                BuildRacialFeat(FeatConstants.Malevolence, "", 1, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.Malevolence),
                BuildRacialFeat(FeatConstants.Telekinesis, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.Telekinesis),
            ],
                [RaceConstants.Metaraces.HalfCelestial] =
            [
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daylight, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SmiteEvil, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Disease", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 1, "", 5, 11, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 12, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Fortitude (Poison)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ProtectionFromEvil, 3, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Bless, 1, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Aid, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CureSeriousWounds, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolySmite, 1, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 1, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelEvil, 1, FeatConstants.Frequencies.Day, 9, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolyWord, 1, FeatConstants.Frequencies.Day, 11, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolyAura, 3, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Hallow, 1, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmMonster_Mass, 1, FeatConstants.Frequencies.Day, 15, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SummonMonsterIX + " (Celestials only)", 1, FeatConstants.Frequencies.Day, 17, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Resurrection, 1, FeatConstants.Frequencies.Day, 19, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
            ],
                [RaceConstants.Metaraces.HalfDragon] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Paralysis", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ],
                [RaceConstants.Metaraces.HalfFiend] =
            [
                BuildRacialFeat(FeatConstants.SmiteGood, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Poison", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 1, "", 5, 11, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 12, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 3, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Desecrate, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.UnholyBlight, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Poison, 3, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Contagion, 1, FeatConstants.Frequencies.Day, 9, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Blasphemy, 1, FeatConstants.Frequencies.Day, 11, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.UnholyAura, 3, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Unhallow, 1, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HorridWilting, 1, FeatConstants.Frequencies.Day, 15, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SummonMonsterIX + " (Fiends only)", 1, FeatConstants.Frequencies.Day, 17, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Destruction, 1, FeatConstants.Frequencies.Day, 19, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
            ],
                [RaceConstants.Metaraces.Lich] =
            [
                BuildRacialFeat(FeatConstants.ArmorBonus, "", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.FearAura, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ParalyzingTouch, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical and bludgeoning to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 15, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Polymorph, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, "Mind-affecting attacks", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
            ],
                [RaceConstants.Metaraces.None] = [],
                [RaceConstants.Metaraces.Vampire] =
            [
                BuildRacialFeat(FeatConstants.ArmorBonus, "", 0, "", 0, "", 6, 0, 0),
                BuildRacialFeat(FeatConstants.Slam, "1d8", 0, "", 0, RaceConstants.Sizes.Large, 0, 0, 0),
                BuildRacialFeat(FeatConstants.Slam, "1d6", 0, "", 0, RaceConstants.Sizes.Medium, 0, 0, 0),
                BuildRacialFeat(FeatConstants.Slam, "1d4", 0, "", 0, RaceConstants.Sizes.Small, 0, 0, 0),
                BuildRacialFeat(FeatConstants.BloodDrain, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ChildrenOfTheNight, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Dominate, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.CreateSpawn, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.EnergyDrain, "", 1, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.AlternateForm, "Bat, dire bat, wolf, or dire wolf", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.DamageReduction, "Must be magical and silver to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.FastHealing, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.GaseousForm, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                BuildRacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpiderClimb, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 8, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.CombatReflexes, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Dodge, "", 0, "", 0, "", 1, 0, 13, minimumAbilities: [AbilityConstants.Dexterity]),
                BuildRacialFeat(FeatConstants.ImprovedInitiative, "", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.LightningReflexes, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
            ],
                [RaceConstants.Metaraces.Werebear] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.BrownBear, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, "Bears and dire bears", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Werebear, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Wereboar] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.Boar, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.Boar, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Wereboar, 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Ferocity, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
            ],
                [RaceConstants.Metaraces.Wererat] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, "Rat", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, "Rat", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, "Wererat", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Disease, "Filth fever", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "All", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.WeaponFinesse, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Weretiger] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, "Tiger", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, "Tiger", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, "Weretiger", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Pounce, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Rake, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 5, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Will", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Tall grass or heavy undergrowth)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Balance, 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Werewolf] =
            [
                BuildRacialFeat(FeatConstants.AlternateForm, "Wolf", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Empathy, "Wolf", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.Lycanthropy, "Werewolf", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                BuildRacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking by scent)", 0, "", 0, "", 4, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 3, 0, 0),
                BuildRacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                BuildRacialFeat(FeatConstants.Trip, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Black] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of acid) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Blue] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of lightning) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Brass] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Bronze] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of lightning) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Copper] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of acid) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Gold] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Green] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of acid gas) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Red] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.Silver] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of cold) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ],
                [RaceConstants.Metaraces.Species.White] =
            [
                BuildRacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of cold) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                BuildRacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ]
            };

            return data;
        }

        private static RacialFeatDataSelection BuildRacialFeat(
            string feat,
            string focus,
            int frequencyQuantity,
            string frequencyTimePeriod,
            int minimumHitDiceRequirement,
            string sizeRequirement,
            int power,
            int maximumHitDiceRequirement,
            int requiredStatMinimumValue,
            string[] minimumAbilities = null,
            string randomFociQuantity = "",
            string requiredFeat = "",
            string requiredFeatFocus = "")
        {
            var selection = new RacialFeatDataSelection
            {
                Feat = feat,
                FocusType = focus,
                Frequency = new Frequency { Quantity = frequencyQuantity, TimePeriod = frequencyTimePeriod },
                MinimumHitDieRequirement = minimumHitDiceRequirement,
                SizeRequirement = sizeRequirement,
                Power = power,
                MaximumHitDieRequirement = maximumHitDiceRequirement,
                MinimumAbilities = (minimumAbilities ?? []).ToDictionary(a => a, a => requiredStatMinimumValue),
                RandomFociQuantity = randomFociQuantity,
            };

            if (!string.IsNullOrEmpty(requiredFeat))
                selection.RequiredFeats = [new RequiredFeatDataSelection { Feat = requiredFeat, Focus = requiredFeatFocus }];

            return selection;
        }
    }
}
