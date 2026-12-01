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

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.Racial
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
            var data = new Dictionary<string, IEnumerable<RacialFeatDataSelection>>();

            data[RaceConstants.BaseRaces.Aasimar] =
            [
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daylight, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.AquaticElf] =
            [
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SuperiorLowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Gills, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Azer] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.Heat, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 13, 0, 0),
                RacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.BlueSlaad] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HoldPerson, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Passwall, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Telekinesis, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SlaadFever, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SummonSlaad, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Bugbear] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Centaur] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.CloudGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ObscuringMist, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FogCloud, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.DeathSlaad] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Telepathy, "", 0, "", 0, "", 100, 0, 0),
                RacialFeat(FeatConstants.Stun, "", 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimateObjects, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FingerOfDeath, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fireball, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fly, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Identify, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Shatter, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CircleOfDeath, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CloakOfChaos, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.WordOfChaos, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Implosion, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PowerWordBlind, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be lawful to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.UseRope + " (when using to bind someone or something)", 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.BaseRaces.DeepDwarf] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 90, 0, 0),
                RacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.DeepHalfling] =
            [
                RacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Derro] =
            [
                RacialFeat(FeatConstants.Madness, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.PoisonUse, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SneakAttack, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daze, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SoundBurst, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.VulnerabilityToSunlight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Doppelganger] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Change Shape)", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff + " (when reading minds)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when reading minds)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Charm", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Drow] =
            [
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Will (spells and spell-like abilities)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.HandCrossbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class level to strength", 0, "", 0, "", 11, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FaerieFire, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Poison, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.DuergarDwarf] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.EnlargePerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Paralysis", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Phantasms", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Poison", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                RacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.FireGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.ForestGnome] =
            [
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Orc, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Reptilian humanoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giant", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals + " (Forest animals)", 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Prestidigitation, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PassWithoutTrace, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (in wooded areas)", 0, "", 0, "", 4, 0, 0),
            ];
            data[RaceConstants.BaseRaces.FrostGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.Gargoyle] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when concealed against a background of stone)", 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magic to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Freeze, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Githyanki] =
            [
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Githzerai] =
            [
                RacialFeat(FeatConstants.InertialArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Gnoll] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Goblin] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Ride, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.GrayElf] =
            [
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.GraySlaad] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 7, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 7, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 7, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 11, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Identify, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.LightningBolt, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Shatter, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimateObjects, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fly, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PowerWordStun, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be lawful to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.BaseRaces.GreenSlaad] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 13, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChaosHammer, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectMagic, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ProtectionFromLaw, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SeeInvisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelLaw, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fireball, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SummonSlaad, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking)", 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Grimlock] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Blindsight, "", 0, "", 0, "", 40, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Gaze attacks, visual effects, illusions, and other attack forms that rely on sight", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (In mountains or underground)", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Battleaxe, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HalfElf] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Diplomacy, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.GatherInformation, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ElvenBlood, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HalfOrc] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.OrcBlood, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Harpy] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.CaptivatingSong, "Will save DC 13 + CHA negates", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HighElf] =
            [
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HillDwarf] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HillGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.Hobgoblin] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
            ];
            data[RaceConstants.BaseRaces.HoundArchon] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.AuraOfMenace, "Will DC 15 + CHA", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Petrification", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Against poison", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite (1d8)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Slam (1d4)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MagicCircleAgainstEvil, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Teleport_Greater, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Tongues, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Aid, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ContinualFlame, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Message, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be evil to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 16, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Human] = [];
            data[RaceConstants.BaseRaces.Janni] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImprovedInitiative, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.ChangeSize, "", 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility + " (self only)", 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CreateFoodAndWater, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.EtherealJaunt, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PlaneShift, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 10, FeatConstants.Frequencies.Hit, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ElementalEndurance, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Telepathy, "", 0, "", 0, "", 100, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Kapoacinth] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when concealed against a background of stone)", 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magic to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Freeze, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Kobold] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.KuoToa] =
            [
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.Amphibious, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Adhesive, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightningBolt, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.KeenSight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Slippery, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.EscapeArtist, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.LightfootHalfling] =
            [
                RacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Climb, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Jump, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Lizardfolk] =
            [
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.HoldBreath, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Locathah] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Longspear, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFocus, WeaponConstants.Longspear, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Merfolk] =
            [
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Amphibious, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Merrow] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.MindFlayer] =
            [
                RacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Will", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Concentration, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Intimidate, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.MindBlast, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Tentacles (x4)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmMonster, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PlaneShift, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Extract, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Minotaur] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Greataxe, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Gore", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.PowerfulCharge, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalCunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.MountainDwarf] =
            [
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Appraise + " (Stone or metal items)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Orcs", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Spells and spell-like effects", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Poison", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giants", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Stability, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenWaraxe, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.DwarvenUrgrosh, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Mummy] =
            [
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Despair, "Save DC is 14 + CHA", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MummyRot, "Save DC is 14 + CHA", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, FeatConstants.Frequencies.Hit, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.VulnerabilityToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Ogre] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.OgreMage] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmPerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ConeOfCold, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GaseousForm, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Sleep, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Flight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Regeneration, "", 5, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 19, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Orc] =
            [
                RacialFeat(FeatConstants.LightSensitivity, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Pixie] =
            [
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Dodge, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFinesse, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be cold iron to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 15, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Confusion_Lesser, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectChaos, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectGood, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectLaw, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelMagic, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.PermanentImage, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Invisibility_Greater, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Rakshasa] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Change Shape)", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff + " (when using Detect Thoughts)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when using Detect Thoughts)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (1d4) x2", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectThoughts, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChangeShape, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be both good and piercing to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 15, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 27, 0, 0),
            ];
            data[RaceConstants.BaseRaces.RedSlaad] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Pounce, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Implant, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.StunningCroak, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SummonSlaad, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 1, FeatConstants.Frequencies.Turn, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Sonic, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.RockGnome] =
            [
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "Giant", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals + " (burrowing animals only), duration 1 minute", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DancingLights, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.GhostSound, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Prestidigitation, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 10, minimumAbilities: [AbilityConstants.Charisma]),
            ];
            data[RaceConstants.BaseRaces.Sahuagin] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Run, "Can use while swimming in a straight line", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot + " (when underwater)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (within 50 miles of its home)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Profession + "/" + SkillConstants.Foci.Profession.Hunter + " (within 50 miles of its home)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.HandleAnimal + " (when working with sharks)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Talon (1d4) x2", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite (1d4-1)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Blindsense, "", 0, "", 0, "", 30, 0, 0),
                RacialFeat(FeatConstants.BloodFrenzy, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Rake, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.FreshwaterSensitivity, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightBlindness, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpeakWithSharks, "", 0, "", 0, "", 150, 0, 0),
                RacialFeat(FeatConstants.WaterDependent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Satyr] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Perform, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Head butt (1d6)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be cold iron to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Scorpionfolk] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 18, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.Poison, "DC 17, initial damage is 1d4 Dex, secondary is 1d4 Dex", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Sting (1d8)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MajorImage, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.MirrorImage, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Trample, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.MountedCombat),
            ];
            data[RaceConstants.BaseRaces.Scrag] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Rend, "If both claws hit, does additional 2d6 + (1.5 x Strength Bonus) damage", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Regeneration, "Only if mostly immersed in water", 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.StoneGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (in rocky terrain)", 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 11, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.StormGiant] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 11, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 12, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockThrowing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.RockCatching, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LightArmorProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ShieldProficiency, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WaterBreathing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.FreedomOfMovement, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CallLightning, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ChainLightning, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ControlWeather, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Levitate, 2, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MediumArmorProficiency, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.LightArmorProficiency),
            ];
            data[RaceConstants.BaseRaces.Svirfneblin] =
            [
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 120, 0, 0),
                RacialFeat(FeatConstants.WeaponFamiliarity, WeaponConstants.GnomeHookedHammer, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImprovedSpell, CharacterClassConstants.Schools.Illusion, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Goblinoids", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, RaceConstants.BaseRaces.Kobold, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.DodgeBonus, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Stonecunning, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "also increases by class levels", 0, "", 0, "", 11, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Underground)", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.BlindnessDeafness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Blur, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DisguiseSelf, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Nondetection, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.TallfellowHalfling] =
            [
                RacialFeat(FeatConstants.SaveBonus, "Fear", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, FeatConstants.Foci.All, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.AttackBonus, "Thrown weapons and slings", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Tiefling] =
            [
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Troglodyte] =
            [
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 90, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Rocky area or underground)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Stench, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.Troll] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 9, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (1d6) x2", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite (1d6)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Rend, "If both claws hit, does additional 2d6 + (1.5 x Strength Bonus) damage", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Regeneration, "", 1, FeatConstants.Frequencies.Round, 0, "", 5, 0, 0),
            ];
            data[RaceConstants.BaseRaces.WildElf] =
            [
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.WoodElf] =
            [
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, CharacterClassConstants.Schools.Enchantment, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Sleep, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.PassiveSecretDoorSearch, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.YuanTiAbomination] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Constrict (1d6+6)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Aversion, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Poison, "Injury. Fortitude DC 17, initial damage 1d6 Con, secondary 1d6 Con", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ProduceAcid, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.AlternateForm, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChameleonPower, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 18, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Climb + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim + " (can always take 10)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when using Chameleon Power)", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.BalefulPolymorph, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Fear, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.YuanTiHalfblood] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Poison, "Injury. Fortitude DC 14, initial damage 1d6 Con, secondary 1d6 Con", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ProduceAcid, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.AlternateForm, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChameleonPower, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 16, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (when using Chameleon Power)", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CauseFear, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 3, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DeeperDarkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Suggestion, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ];
            data[RaceConstants.BaseRaces.YuanTiPureblood] =
            [
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.BlindFight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "Add class levels to power", 0, "", 0, "", 14, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Disguise + " (when impersonating a human)", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectPoison, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.AnimalTrance, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Entangle, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmPerson, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CauseFear, 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Wereboar_Dire] =
            [
                RacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.DireBoar, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.DireBoar, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Wereboar_Dire, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Ferocity, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Endurance, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Werewolf_Dire] =
            [
                RacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.DireWolf, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.DireWolf, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Werewolf_Dire, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking by scent)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Trip, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Run, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.WeaponFocus, "Bite", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Ghost] =
            [
                RacialFeat(FeatConstants.GhostSpecialAttack, FeatConstants.GhostSpecialAttack, 0, string.Empty, 0, string.Empty, 0, 0, 0, randomFociQuantity: "1d3"),
                RacialFeat(FeatConstants.Manifestation, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Rejuvenation, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.CorruptingGaze, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.CorruptingGaze),
                RacialFeat(FeatConstants.CorruptingTouch, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.CorruptingTouch),
                RacialFeat(FeatConstants.DrainingTouch, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.DrainingTouch),
                RacialFeat(FeatConstants.FrightfulMoan, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.FrightfulMoan),
                RacialFeat(FeatConstants.HorrificAppearance, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.HorrificAppearance),
                RacialFeat(FeatConstants.Malevolence, "", 1, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.Malevolence),
                RacialFeat(FeatConstants.Telekinesis, "", 0, "", 0, "", 0, 0, 0, requiredFeat: FeatConstants.GhostSpecialAttack, requiredFeatFocus: FeatConstants.Telekinesis),
            ];
            data[RaceConstants.Metaraces.HalfCelestial] =
            [
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Daylight, 0, FeatConstants.Frequencies.AtWill, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SmiteEvil, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Disease", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 1, "", 5, 11, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 12, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Fortitude (Poison)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.ProtectionFromEvil, 3, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Bless, 1, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Aid, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CureSeriousWounds, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.NeutralizePoison, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolySmite, 1, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 1, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.DispelEvil, 1, FeatConstants.Frequencies.Day, 9, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolyWord, 1, FeatConstants.Frequencies.Day, 11, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HolyAura, 3, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Hallow, 1, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.CharmMonster_Mass, 1, FeatConstants.Frequencies.Day, 15, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SummonMonsterIX + " (Celestials only)", 1, FeatConstants.Frequencies.Day, 17, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Resurrection, 1, FeatConstants.Frequencies.Day, 19, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
            ];
            data[RaceConstants.Metaraces.HalfDragon] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Paralysis", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Sleep", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
            ];
            data[RaceConstants.Metaraces.HalfFiend] =
            [
                RacialFeat(FeatConstants.SmiteGood, "", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Claw (x2)", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.NaturalWeapon, "Bite", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Poison", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Acid, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Fire, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 1, "", 5, 11, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical to overcome", 1, FeatConstants.Frequencies.Hit, 12, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellResistance, "", 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Darkvision, "", 0, "", 0, "", 60, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Darkness, 3, FeatConstants.Frequencies.Day, 1, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Desecrate, 1, FeatConstants.Frequencies.Day, 3, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.UnholyBlight, 1, FeatConstants.Frequencies.Day, 5, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Poison, 3, FeatConstants.Frequencies.Day, 7, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Contagion, 1, FeatConstants.Frequencies.Day, 9, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Blasphemy, 1, FeatConstants.Frequencies.Day, 11, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.UnholyAura, 3, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Unhallow, 1, FeatConstants.Frequencies.Day, 13, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.HorridWilting, 1, FeatConstants.Frequencies.Day, 15, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SummonMonsterIX + " (Fiends only)", 1, FeatConstants.Frequencies.Day, 17, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.Destruction, 1, FeatConstants.Frequencies.Day, 19, "", 0, 0, 8, minimumAbilities: [AbilityConstants.Wisdom, AbilityConstants.Intelligence]),
            ];
            data[RaceConstants.Metaraces.Lich] =
            [
                RacialFeat(FeatConstants.ArmorBonus, "", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.FearAura, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ParalyzingTouch, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical and bludgeoning to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 15, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, SpellConstants.Polymorph, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, "Mind-affecting attacks", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
            ];
            data[RaceConstants.Metaraces.None] = [];
            data[RaceConstants.Metaraces.Vampire] =
            [
                RacialFeat(FeatConstants.ArmorBonus, "", 0, "", 0, "", 6, 0, 0),
                RacialFeat(FeatConstants.Slam, "1d8", 0, "", 0, RaceConstants.Sizes.Large, 0, 0, 0),
                RacialFeat(FeatConstants.Slam, "1d6", 0, "", 0, RaceConstants.Sizes.Medium, 0, 0, 0),
                RacialFeat(FeatConstants.Slam, "1d4", 0, "", 0, RaceConstants.Sizes.Small, 0, 0, 0),
                RacialFeat(FeatConstants.BloodDrain, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ChildrenOfTheNight, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Dominate, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.CreateSpawn, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.EnergyDrain, "", 1, FeatConstants.Frequencies.Round, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.AlternateForm, "Bat, dire bat, wolf, or dire wolf", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.DamageReduction, "Must be magical and silver to overcome", 1, FeatConstants.Frequencies.Hit, 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.FastHealing, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.GaseousForm, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Cold, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.Resistance, FeatConstants.Foci.Electricity, 0, "", 0, "", 10, 0, 0),
                RacialFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpiderClimb, 0, FeatConstants.Frequencies.Constant, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.TurnResistance, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Bluff, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Search, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.SenseMotive, 0, "", 0, "", 8, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.CombatReflexes, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Dodge, "", 0, "", 0, "", 1, 0, 13, minimumAbilities: [AbilityConstants.Dexterity]),
                RacialFeat(FeatConstants.ImprovedInitiative, "", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.LightningReflexes, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 8, 0, 0),
            ];
            data[RaceConstants.Metaraces.Werebear] =
            [
                RacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.BrownBear, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, "Bears and dire bears", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Werebear, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Will, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Swim, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Wereboar] =
            [
                RacialFeat(FeatConstants.AlternateForm, RaceConstants.BaseRaces.Animals.Boar, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, RaceConstants.BaseRaces.Animals.Boar, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, RaceConstants.Metaraces.Wereboar, 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Ferocity, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Fortitude, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, SavingThrowConstants.Reflex, 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
            ];
            data[RaceConstants.Metaraces.Wererat] =
            [
                RacialFeat(FeatConstants.AlternateForm, "Rat", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, "Rat", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, "Wererat", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Disease, "Filth fever", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "All", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.WeaponFinesse, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Weretiger] =
            [
                RacialFeat(FeatConstants.AlternateForm, "Tiger", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, "Tiger", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, "Weretiger", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImprovedGrab, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Pounce, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Rake, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Alertness, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 5, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Will", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Hide + " (Tall grass or heavy undergrowth)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.MoveSilently, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Balance, 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Werewolf] =
            [
                RacialFeat(FeatConstants.AlternateForm, "Wolf", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Empathy, "Wolf", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.Lycanthropy, "Werewolf", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.IronWill, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Track, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Listen, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Spot, 0, "", 0, "", 1, 0, 0),
                RacialFeat(FeatConstants.SkillBonus, SkillConstants.Survival + " (when tracking by scent)", 0, "", 0, "", 4, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Fortitude", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.SaveBonus, "Reflex", 0, "", 0, "", 3, 0, 0),
                RacialFeat(FeatConstants.NaturalArmor, "", 0, "", 0, "", 2, 0, 0),
                RacialFeat(FeatConstants.Trip, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.LowLightVision, "", 0, "", 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.Scent, "", 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Black] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of acid) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Blue] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of lightning) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Brass] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Bronze] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of lightning) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Electricity, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Copper] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (60 ft line of acid) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Gold] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Green] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of acid gas) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Acid, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Red] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of fire) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Fire, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.Silver] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of cold) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ];
            data[RaceConstants.Metaraces.Species.White] =
            [
                RacialFeat(FeatConstants.NaturalWeapon, "Breath (30 ft cone of cold) (see Half-Dragon monster listing)", 1, FeatConstants.Frequencies.Day, 0, "", 0, 0, 0),
                RacialFeat(FeatConstants.ImmuneToEffect, FeatConstants.Foci.Cold, 0, "", 0, "", 0, 0, 0),
            ];

            return data;
        }

        private static RacialFeatDataSelection RacialFeat(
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
