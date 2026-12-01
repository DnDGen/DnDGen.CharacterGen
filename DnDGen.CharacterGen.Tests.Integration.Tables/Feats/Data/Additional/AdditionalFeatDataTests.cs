using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.TreasureGen.Items;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.Additional
{
    [TestFixture]
    public class AdditionalFeatDataTests : CollectionTests
    {
        protected override string tableName
        {
            get { return TableNameConstants.Set.Collection.AdditionalFeatData; }
        }

        private static readonly string[] featNames =
        [
            FeatConstants.Acrobatic,
            FeatConstants.Agile,
            FeatConstants.Alertness,
            FeatConstants.AnimalAffinity,
            FeatConstants.Athletic,
            FeatConstants.AugmentSummoning,
            FeatConstants.BlindFight,
            FeatConstants.Cleave,
            FeatConstants.CombatCasting,
            FeatConstants.CombatExpertise,
            FeatConstants.CombatReflexes,
            FeatConstants.CripplingStrike,
            FeatConstants.Deceitful,
            FeatConstants.DefensiveRoll,
            FeatConstants.DeflectArrows,
            FeatConstants.DeftHands,
            FeatConstants.Diehard,
            FeatConstants.Diligent,
            FeatConstants.Dodge,
            FeatConstants.EmpowerSpell,
            FeatConstants.Endurance,
            FeatConstants.EnlargeSpell,
            FeatConstants.EschewMaterials,
            FeatConstants.ExoticWeaponProficiency,
            FeatConstants.ExtendSpell,
            FeatConstants.ExtraTurning,
            FeatConstants.FarShot,
            FeatConstants.GreatCleave,
            FeatConstants.GreaterSpellFocus,
            FeatConstants.GreaterSpellPenetration,
            FeatConstants.GreaterTwoWeaponFighting,
            FeatConstants.GreaterWeaponFocus,
            FeatConstants.GreaterWeaponSpecialization,
            FeatConstants.GreatFortitude,
            FeatConstants.HeavyArmorProficiency,
            FeatConstants.HeightenSpell,
            FeatConstants.ImprovedBullRush,
            FeatConstants.ImprovedCounterspell,
            FeatConstants.ImprovedCritical,
            FeatConstants.ImprovedDisarm,
            FeatConstants.ImprovedEvasion,
            FeatConstants.ImprovedFamiliar,
            FeatConstants.ImprovedFeint,
            FeatConstants.ImprovedGrapple,
            FeatConstants.ImprovedInitiative,
            FeatConstants.ImprovedOverrun,
            FeatConstants.ImprovedPreciseShot,
            FeatConstants.ImprovedShieldBash,
            FeatConstants.ImprovedSunder,
            FeatConstants.ImprovedTrip,
            FeatConstants.ImprovedTurning,
            FeatConstants.ImprovedTwoWeaponFighting,
            FeatConstants.ImprovedUnarmedStrike,
            FeatConstants.Investigator,
            FeatConstants.IronWill,
            FeatConstants.Leadership,
            FeatConstants.LightArmorProficiency,
            FeatConstants.LightningReflexes,
            FeatConstants.MagicalAptitude,
            FeatConstants.Manyshot,
            FeatConstants.MartialWeaponProficiency,
            FeatConstants.MaximizeSpell,
            FeatConstants.MediumArmorProficiency,
            FeatConstants.Mobility,
            FeatConstants.MountedArchery,
            FeatConstants.MountedCombat,
            FeatConstants.NaturalSpell,
            FeatConstants.Negotiator,
            FeatConstants.NimbleFingers,
            FeatConstants.Opportunist,
            FeatConstants.Persuasive,
            FeatConstants.PointBlankShot,
            FeatConstants.PowerAttack,
            FeatConstants.PreciseShot,
            FeatConstants.QuickDraw,
            FeatConstants.QuickenSpell,
            FeatConstants.RapidReload,
            FeatConstants.RapidShot,
            FeatConstants.RideByAttack,
            FeatConstants.Run,
            FeatConstants.ScribeScroll,
            FeatConstants.SelfSufficient,
            FeatConstants.ShieldProficiency,
            FeatConstants.ShotOnTheRun,
            FeatConstants.SilentSpell,
            FeatConstants.SimpleWeaponProficiency,
            FeatConstants.SkillFocus,
            FeatConstants.SkillMastery,
            FeatConstants.SlipperyMind,
            FeatConstants.SnatchArrows,
            FeatConstants.SpellFocus,
            FeatConstants.SpellMastery,
            FeatConstants.SpellPenetration,
            FeatConstants.SpiritedCharge,
            FeatConstants.SpringAttack,
            FeatConstants.Stealthy,
            FeatConstants.StillSpell,
            FeatConstants.StunningFist,
            FeatConstants.Toughness,
            FeatConstants.TowerShieldProficiency,
            FeatConstants.Track,
            FeatConstants.Trample,
            FeatConstants.TwoWeaponDefense,
            FeatConstants.TwoWeaponFighting,
            FeatConstants.WeaponFocus,
            FeatConstants.WeaponFinesse,
            FeatConstants.WeaponSpecialization,
            FeatConstants.WhirlwindAttack,
            FeatConstants.WidenSpell
        ];

        private static readonly Dictionary<string, RequiredFeatDataSelection[]> requiredFeats = new()
        {
            [FeatConstants.AugmentSummoning] = [new() { Feat = FeatConstants.SpellFocus, Focus = CharacterClassConstants.Schools.Conjuration }],
            [FeatConstants.Cleave] = [new() { Feat = FeatConstants.PowerAttack }],
            [FeatConstants.DeflectArrows] = [new() { Feat = FeatConstants.ImprovedUnarmedStrike }],
            [FeatConstants.Diehard] = [new() { Feat = FeatConstants.Endurance }],
            [FeatConstants.ExtraTurning] = [new() { Feat = FeatConstants.Turn }],
            [FeatConstants.FarShot] = [new() { Feat = FeatConstants.PointBlankShot }],
            [FeatConstants.GreatCleave] = [new() { Feat = FeatConstants.Cleave }],
            [FeatConstants.GreaterSpellFocus] = [new() { Feat = FeatConstants.SpellFocus }],
            [FeatConstants.GreaterSpellPenetration] = [new() { Feat = FeatConstants.SpellPenetration }],
            [FeatConstants.GreaterTwoWeaponFighting] = [new() { Feat = FeatConstants.ImprovedTwoWeaponFighting }],
            [FeatConstants.GreaterWeaponFocus] = [new() { Feat = FeatConstants.WeaponFocus }],
            [FeatConstants.GreaterWeaponSpecialization] = [new() { Feat = FeatConstants.WeaponSpecialization }, new() { Feat = FeatConstants.GreaterWeaponFocus }],
            [FeatConstants.HeavyArmorProficiency] = [new() { Feat = FeatConstants.MediumArmorProficiency }],
            [FeatConstants.ImprovedBullRush] = [new() { Feat = FeatConstants.PowerAttack }],
            [FeatConstants.ImprovedCritical] = [new() { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency }],
            [FeatConstants.ImprovedDisarm] = [new() { Feat = FeatConstants.CombatExpertise }],
            [FeatConstants.ImprovedFeint] = [new() { Feat = FeatConstants.CombatExpertise }],
            [FeatConstants.ImprovedGrapple] = [new() { Feat = FeatConstants.ImprovedUnarmedStrike }],
            [FeatConstants.ImprovedOverrun] = [new() { Feat = FeatConstants.PowerAttack }],
            [FeatConstants.ImprovedPreciseShot] = [new() { Feat = FeatConstants.PreciseShot }],
            [FeatConstants.ImprovedShieldBash] = [new() { Feat = FeatConstants.ShieldProficiency }],
            [FeatConstants.ImprovedSunder] = [new() { Feat = FeatConstants.PowerAttack }],
            [FeatConstants.ImprovedTrip] = [new() { Feat = FeatConstants.CombatExpertise }],
            [FeatConstants.ImprovedTurning] = [new() { Feat = FeatConstants.Turn }],
            [FeatConstants.ImprovedTwoWeaponFighting] = [new() { Feat = FeatConstants.TwoWeaponFighting }],
            [FeatConstants.Manyshot] = [new() { Feat = FeatConstants.RapidShot }],
            [FeatConstants.MediumArmorProficiency] = [new() { Feat = FeatConstants.LightArmorProficiency }],
            [FeatConstants.Mobility] = [new() { Feat = FeatConstants.Dodge }],
            [FeatConstants.MountedArchery] = [new() { Feat = FeatConstants.MountedCombat }],
            [FeatConstants.NaturalSpell] = [new() { Feat = FeatConstants.WildShape }],
            [FeatConstants.PreciseShot] = [new() { Feat = FeatConstants.PointBlankShot }],
            [FeatConstants.RapidReload] = [new() { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency }],
            [FeatConstants.RapidShot] = [new() { Feat = FeatConstants.PointBlankShot }],
            [FeatConstants.RideByAttack] = [new() { Feat = FeatConstants.MountedCombat }],
            [FeatConstants.ShotOnTheRun] = [new() { Feat = FeatConstants.Dodge }, new() { Feat = FeatConstants.Mobility }, new() { Feat = FeatConstants.PointBlankShot }],
            [FeatConstants.SnatchArrows] = [new() { Feat = FeatConstants.ImprovedUnarmedStrike }, new() { Feat = FeatConstants.DeflectArrows }],
            [FeatConstants.SpiritedCharge] = [new() { Feat = FeatConstants.MountedCombat }, new() { Feat = FeatConstants.RideByAttack }],
            [FeatConstants.SpringAttack] = [new() { Feat = FeatConstants.Dodge }, new() { Feat = FeatConstants.Mobility }],
            [FeatConstants.StunningFist] = [new() { Feat = FeatConstants.ImprovedUnarmedStrike }],
            [FeatConstants.TowerShieldProficiency] = [new() { Feat = FeatConstants.ShieldProficiency }],
            [FeatConstants.Trample] = [new() { Feat = FeatConstants.MountedCombat }],
            [FeatConstants.TwoWeaponDefense] = [new() { Feat = FeatConstants.TwoWeaponFighting }],
            [FeatConstants.WeaponFocus] = [new() { Feat = ItemTypeConstants.Weapon + GroupConstants.Proficiency }],
            [FeatConstants.WeaponSpecialization] = [new() { Feat = FeatConstants.WeaponFocus }],
            [FeatConstants.WhirlwindAttack] = [new() { Feat = FeatConstants.CombatExpertise }, new() { Feat = FeatConstants.Dodge }, new() { Feat = FeatConstants.SpringAttack }, new() { Feat = FeatConstants.Mobility }],
        };

        private static readonly Dictionary<string, RequiredSkillDataSelection[]> requiredSkills = new()
        {
            [FeatConstants.Acrobatic] = [new() { Skill = SkillConstants.Jump, Ranks = 0 }, new() { Skill = SkillConstants.Tumble, Ranks = 0 }],
            [FeatConstants.Agile] = [new() { Skill = SkillConstants.Balance, Ranks = 0 }, new() { Skill = SkillConstants.EscapeArtist, Ranks = 0 }],
            [FeatConstants.Alertness] = [new() { Skill = SkillConstants.Listen, Ranks = 0 }, new() { Skill = SkillConstants.Spot, Ranks = 0 }],
            [FeatConstants.AnimalAffinity] = [new() { Skill = SkillConstants.HandleAnimal, Ranks = 0 }, new() { Skill = SkillConstants.Ride, Ranks = 0 }],
            [FeatConstants.Athletic] = [new() { Skill = SkillConstants.Climb, Ranks = 0 }, new() { Skill = SkillConstants.Swim, Ranks = 0 }],
            [FeatConstants.Deceitful] = [new() { Skill = SkillConstants.Disguise, Ranks = 0 }, new() { Skill = SkillConstants.Forgery, Ranks = 0 }],
            [FeatConstants.DeftHands] = [new() { Skill = SkillConstants.SleightOfHand, Ranks = 0 }, new() { Skill = SkillConstants.UseRope, Ranks = 0 }],
            [FeatConstants.Diligent] = [new() { Skill = SkillConstants.Appraise, Ranks = 0 }, new() { Skill = SkillConstants.DecipherScript, Ranks = 0 }],
            [FeatConstants.Investigator] = [new() { Skill = SkillConstants.GatherInformation, Ranks = 0 }, new() { Skill = SkillConstants.Search, Ranks = 0 }],
            [FeatConstants.MagicalAptitude] = [new() { Skill = SkillConstants.Spellcraft, Ranks = 0 }, new() { Skill = SkillConstants.UseMagicDevice, Ranks = 0 }],
            [FeatConstants.MountedArchery] = [new() { Skill = SkillConstants.Ride, Ranks = 1 }],
            [FeatConstants.MountedCombat] = [new() { Skill = SkillConstants.Ride, Ranks = 1 }],
            [FeatConstants.Negotiator] = [new() { Skill = SkillConstants.Diplomacy, Ranks = 0 }, new() { Skill = SkillConstants.SenseMotive, Ranks = 0 }],
            [FeatConstants.NimbleFingers] = [new() { Skill = SkillConstants.DisableDevice, Ranks = 0 }, new() { Skill = SkillConstants.OpenLock, Ranks = 0 }],
            [FeatConstants.Persuasive] = [new() { Skill = SkillConstants.Bluff, Ranks = 0 }, new() { Skill = SkillConstants.Intimidate, Ranks = 0 }],
            [FeatConstants.RideByAttack] = [new() { Skill = SkillConstants.Ride, Ranks = 1 }],
            [FeatConstants.SelfSufficient] = [new() { Skill = SkillConstants.Heal, Ranks = 0 }, new() { Skill = SkillConstants.Survival, Ranks = 0 }],
            [FeatConstants.SpiritedCharge] = [new() { Skill = SkillConstants.Ride, Ranks = 1 }],
            [FeatConstants.Stealthy] = [new() { Skill = SkillConstants.Hide, Ranks = 0 }, new() { Skill = SkillConstants.MoveSilently, Ranks = 0 }],
            [FeatConstants.Trample] = [new() { Skill = SkillConstants.Ride, Ranks = 1 }],
        };

        private static readonly Dictionary<string, Dictionary<string, int>> requiredAbilities = new()
        {
            [FeatConstants.CombatExpertise] = new() { [AbilityConstants.Intelligence] = 13 },
            [FeatConstants.DeflectArrows] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.Dodge] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.GreaterTwoWeaponFighting] = new() { [AbilityConstants.Dexterity] = 19 },
            [FeatConstants.ImprovedGrapple] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.ImprovedPreciseShot] = new() { [AbilityConstants.Dexterity] = 19 },
            [FeatConstants.ImprovedTwoWeaponFighting] = new() { [AbilityConstants.Dexterity] = 17 },
            [FeatConstants.Manyshot] = new() { [AbilityConstants.Dexterity] = 17 },
            [FeatConstants.Mobility] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.NaturalSpell] = new() { [AbilityConstants.Wisdom] = 13 },
            [FeatConstants.PowerAttack] = new() { [AbilityConstants.Strength] = 13 },
            [FeatConstants.RapidShot] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.ShotOnTheRun] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.SnatchArrows] = new() { [AbilityConstants.Dexterity] = 15 },
            [FeatConstants.SpellMastery] = new() { [AbilityConstants.Intelligence] = 12 },
            [FeatConstants.SpringAttack] = new() { [AbilityConstants.Dexterity] = 13 },
            [FeatConstants.StunningFist] = new() { [AbilityConstants.Dexterity] = 13, [AbilityConstants.Wisdom] = 13 },
            [FeatConstants.TwoWeaponDefense] = new() { [AbilityConstants.Dexterity] = 15 },
            [FeatConstants.TwoWeaponFighting] = new() { [AbilityConstants.Dexterity] = 15 },
            [FeatConstants.WhirlwindAttack] = new() { [AbilityConstants.Dexterity] = 13, [AbilityConstants.Intelligence] = 13 },
        };

        private static readonly Dictionary<string, Dictionary<string, int>> requiredClasses = new()
        {
            [FeatConstants.CombatCasting] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.CripplingStrike] = new() { [CharacterClassConstants.Rogue] = 10 },
            [FeatConstants.DefensiveRoll] = new() { [CharacterClassConstants.Rogue] = 10 },
            [FeatConstants.EmpowerSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.EnlargeSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.EschewMaterials] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.ExtendSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.GreaterWeaponFocus] = new() { [CharacterClassConstants.Fighter] = 8 },
            [FeatConstants.GreaterWeaponSpecialization] = new() { [CharacterClassConstants.Fighter] = 12 },
            [FeatConstants.HeightenSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.ImprovedCounterspell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.ImprovedEvasion] = new() { [CharacterClassConstants.Rogue] = 10, [CharacterClassConstants.Monk] = 9 },
            [FeatConstants.ImprovedFamiliar] = new() { [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.Leadership] = new() { [CharacterClassConstants.Barbarian] = 6, [CharacterClassConstants.Bard] = 6, [CharacterClassConstants.Cleric] = 6, [CharacterClassConstants.Druid] = 6, [CharacterClassConstants.Fighter] = 6, [CharacterClassConstants.Monk] = 6, [CharacterClassConstants.Paladin] = 6, [CharacterClassConstants.Ranger] = 6, [CharacterClassConstants.Rogue] = 6, [CharacterClassConstants.Sorcerer] = 6, [CharacterClassConstants.Wizard] = 6 },
            [FeatConstants.MaximizeSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.Opportunist] = new() { [CharacterClassConstants.Rogue] = 10 },
            [FeatConstants.QuickenSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.ScribeScroll] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.SilentSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.SkillMastery] = new() { [CharacterClassConstants.Rogue] = 10 },
            [FeatConstants.SlipperyMind] = new() { [CharacterClassConstants.Rogue] = 10 },
            [FeatConstants.SpellFocus] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.SpellMastery] = new() { [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.SpellPenetration] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.StillSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
            [FeatConstants.WeaponSpecialization] = new() { [CharacterClassConstants.Fighter] = 4 },
            [FeatConstants.WidenSpell] = new() { [CharacterClassConstants.Bard] = 1, [CharacterClassConstants.Cleric] = 1, [CharacterClassConstants.Druid] = 1, [CharacterClassConstants.Paladin] = 4, [CharacterClassConstants.Ranger] = 4, [CharacterClassConstants.Sorcerer] = 1, [CharacterClassConstants.Wizard] = 1 },
        };

        private static readonly string[] takenMultipleTimes =
        [
            FeatConstants.ExtraTurning,
            FeatConstants.SkillMastery,
            FeatConstants.SpellMastery,
            FeatConstants.Toughness,
        ];

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames([GroupConstants.All]);
        }

        [Test]
        public void AllAdditionalFeats()
        {
            var feats = table[GroupConstants.All].Select(DataHelper.Parse<AdditionalFeatDataSelection>).Select(f => f.Feat);
            Assert.That(feats, Is.EquivalentTo(featNames));
        }

        [Test]
        public void RequirementsAreForAdditionalFeats()
        {
            Assert.That(requiredFeats.Keys, Is.SubsetOf(featNames));
            Assert.That(requiredSkills.Keys, Is.SubsetOf(featNames));
            Assert.That(requiredAbilities.Keys, Is.SubsetOf(featNames));
            Assert.That(requiredClasses.Keys, Is.SubsetOf(featNames));
            Assert.That(takenMultipleTimes, Is.SubsetOf(featNames));
        }

        [TestCase(FeatConstants.Acrobatic, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Agile, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Alertness, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.AnimalAffinity, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.HeavyArmorProficiency, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.MediumArmorProficiency, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.LightArmorProficiency, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Athletic, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.AugmentSummoning, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.BlindFight, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Cleave, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.CombatCasting, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.CombatExpertise, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.CombatReflexes, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.CripplingStrike, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Deceitful, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.DefensiveRoll, 0, "", 1, FeatConstants.Frequencies.Day, 0)]
        [TestCase(FeatConstants.DeflectArrows, 0, "", 1, FeatConstants.Frequencies.Round, 0)]
        [TestCase(FeatConstants.DeftHands, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Diehard, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Diligent, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Dodge, 0, "", 0, "", 1)]
        [TestCase(FeatConstants.EmpowerSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Endurance, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.EnlargeSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.EschewMaterials, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ExoticWeaponProficiency, 1, FeatConstants.Foci.All, 0, "", 0)]
        [TestCase(FeatConstants.ExtendSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ExtraTurning, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.FarShot, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.GreatCleave, 4, "", 0, "", 0)]
        [TestCase(FeatConstants.GreaterSpellFocus, 0, GroupConstants.SchoolsOfMagic, 0, "", 1)]
        [TestCase(FeatConstants.GreaterSpellPenetration, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.GreaterTwoWeaponFighting, 11, "", 0, "", 0)]
        [TestCase(FeatConstants.GreaterWeaponFocus, 0, FeatConstants.Foci.WeaponsWithUnarmedAndGrappleAndRay, 0, "", 1)]
        [TestCase(FeatConstants.GreaterWeaponSpecialization, 0, FeatConstants.Foci.WeaponsWithUnarmedAndGrapple, 0, "", 2)]
        [TestCase(FeatConstants.GreatFortitude, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.HeightenSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedBullRush, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedCounterspell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedCritical, 8, FeatConstants.Foci.WeaponsWithUnarmed, 0, "", 0)]
        [TestCase(FeatConstants.ImprovedDisarm, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedEvasion, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedFamiliar, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedFeint, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedGrapple, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedInitiative, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedOverrun, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedPreciseShot, 11, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedShieldBash, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedSunder, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedTrip, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedTurning, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.ImprovedTwoWeaponFighting, 6, "", 0, "", 0)]
        [TestCase(FeatConstants.ImprovedUnarmedStrike, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Investigator, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.IronWill, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Leadership, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.LightningReflexes, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.MagicalAptitude, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Manyshot, 6, "", 0, "", 0)]
        [TestCase(FeatConstants.MartialWeaponProficiency, 0, FeatConstants.Foci.All, 0, "", 0)]
        [TestCase(FeatConstants.MaximizeSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Mobility, 0, "", 0, "", 4)]
        [TestCase(FeatConstants.MountedArchery, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.MountedCombat, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.NaturalSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Negotiator, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.NimbleFingers, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.Opportunist, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Persuasive, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.PointBlankShot, 0, "", 0, "", 1)]
        [TestCase(FeatConstants.PowerAttack, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.PreciseShot, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.QuickDraw, 1, "", 0, "", 0)]
        [TestCase(FeatConstants.QuickenSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.RapidReload, 0, GroupConstants.ManualCrossbows, 0, "", 0)]
        [TestCase(FeatConstants.RapidShot, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.RideByAttack, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Run, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ScribeScroll, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SelfSufficient, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.ShieldProficiency, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.ShotOnTheRun, 4, "", 0, "", 0)]
        [TestCase(FeatConstants.SilentSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SimpleWeaponProficiency, 0, FeatConstants.Foci.All, 0, "", 0)]
        [TestCase(FeatConstants.SkillFocus, 0, GroupConstants.Skills, 0, "", 3)]
        [TestCase(FeatConstants.SkillMastery, 0, GroupConstants.Skills, 0, "", 3)]
        [TestCase(FeatConstants.SlipperyMind, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SnatchArrows, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SpellFocus, 0, GroupConstants.SchoolsOfMagic, 0, "", 1)]
        [TestCase(FeatConstants.SpellMastery, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SpellPenetration, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.SpiritedCharge, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.SpringAttack, 4, "", 0, "", 0)]
        [TestCase(FeatConstants.Stealthy, 0, "", 0, "", 2)]
        [TestCase(FeatConstants.StillSpell, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.StunningFist, 8, "", 0, "", 0)]
        [TestCase(FeatConstants.Toughness, 0, "", 0, "", 3)]
        [TestCase(FeatConstants.TowerShieldProficiency, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Track, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.Trample, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.TwoWeaponDefense, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.TwoWeaponFighting, 0, "", 0, "", 0)]
        [TestCase(FeatConstants.WeaponFocus, 1, FeatConstants.Foci.WeaponsWithUnarmedAndGrappleAndRay, 0, "", 1)]
        [TestCase(FeatConstants.WeaponFinesse, 1, "", 0, "", 0)]
        [TestCase(FeatConstants.WeaponSpecialization, 0, FeatConstants.Foci.WeaponsWithUnarmedAndGrapple, 0, "", 2)]
        [TestCase(FeatConstants.WhirlwindAttack, 4, "", 0, "", 0)]
        [TestCase(FeatConstants.WidenSpell, 0, "", 0, "", 0)]
        public void AdditionalFeatData(string name, int baseAttackRequirement, string focusType, int frequencyQuantity, string frequencyTimePeriod, int power)
        {
            var selection = new AdditionalFeatDataSelection
            {
                Feat = name,
                RequiredBaseAttack = baseAttackRequirement,
                FocusType = focusType,
                Frequency = new Frequency { Quantity = frequencyQuantity, TimePeriod = frequencyTimePeriod },
                Power = power,
                RequiredFeats = requiredFeats.GetValueOrDefault(name, []),
                RequiredSkills = requiredSkills.GetValueOrDefault(name, []),
                RequiredAbilities = requiredAbilities.GetValueOrDefault(name, []),
                RequiredCharacterClasses = requiredClasses.GetValueOrDefault(name, []),
                CanBeTakenMultipleTimes = takenMultipleTimes.Contains(name),
            };

            Assert.That(table[GroupConstants.All], Has.Exactly(1).EqualTo(DataHelper.Parse(selection)));
        }
    }
}
