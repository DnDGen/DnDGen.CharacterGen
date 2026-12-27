using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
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
    public class ClassFeatDataTests : CollectionTests
    {
        private Dictionary<string, IEnumerable<CharacterClassFeatDataSelection>> classFeatData;

        protected override string tableName => TableNameConstants.Set.Collection.ClassFeatData;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            classFeatData = GetClassFeatData();
        }

        [Test]
        public override void CollectionNames()
        {
            AssertCollectionNames(classFeatData.Keys);
        }

        [Test]
        public void AllClassesHaveFeatData()
        {
            var classNameGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups);
            Assert.That(table.Keys, Is.SupersetOf(classNameGroups[GroupConstants.All]));
        }

        [TestCase(CharacterClassConstants.Adept)]
        [TestCase(CharacterClassConstants.Aristocrat)]
        [TestCase(CharacterClassConstants.Barbarian)]
        [TestCase(CharacterClassConstants.Bard)]
        [TestCase(CharacterClassConstants.Cleric)]
        [TestCase(CharacterClassConstants.Commoner)]
        [TestCase(CharacterClassConstants.Druid)]
        [TestCase(CharacterClassConstants.Expert)]
        [TestCase(CharacterClassConstants.Fighter)]
        [TestCase(CharacterClassConstants.Monk)]
        [TestCase(CharacterClassConstants.Paladin)]
        [TestCase(CharacterClassConstants.Ranger)]
        [TestCase(CharacterClassConstants.Rogue)]
        [TestCase(CharacterClassConstants.Sorcerer)]
        [TestCase(CharacterClassConstants.Warrior)]
        [TestCase(CharacterClassConstants.Wizard)]
        [TestCase(CharacterClassConstants.Domains.Air)]
        [TestCase(CharacterClassConstants.Domains.Animal)]
        [TestCase(CharacterClassConstants.Domains.Chaos)]
        [TestCase(CharacterClassConstants.Domains.Death)]
        [TestCase(CharacterClassConstants.Domains.Destruction)]
        [TestCase(CharacterClassConstants.Domains.Earth)]
        [TestCase(CharacterClassConstants.Domains.Evil)]
        [TestCase(CharacterClassConstants.Domains.Fire)]
        [TestCase(CharacterClassConstants.Domains.Good)]
        [TestCase(CharacterClassConstants.Domains.Healing)]
        [TestCase(CharacterClassConstants.Domains.Knowledge)]
        [TestCase(CharacterClassConstants.Domains.Law)]
        [TestCase(CharacterClassConstants.Domains.Luck)]
        [TestCase(CharacterClassConstants.Domains.Magic)]
        [TestCase(CharacterClassConstants.Domains.Plant)]
        [TestCase(CharacterClassConstants.Domains.Protection)]
        [TestCase(CharacterClassConstants.Domains.Strength)]
        [TestCase(CharacterClassConstants.Domains.Sun)]
        [TestCase(CharacterClassConstants.Domains.Travel)]
        [TestCase(CharacterClassConstants.Domains.Trickery)]
        [TestCase(CharacterClassConstants.Domains.War)]
        [TestCase(CharacterClassConstants.Domains.Water)]
        [TestCase(CharacterClassConstants.Schools.Abjuration)]
        [TestCase(CharacterClassConstants.Schools.Conjuration)]
        [TestCase(CharacterClassConstants.Schools.Divination)]
        [TestCase(CharacterClassConstants.Schools.Enchantment)]
        [TestCase(CharacterClassConstants.Schools.Evocation)]
        [TestCase(CharacterClassConstants.Schools.Illusion)]
        [TestCase(CharacterClassConstants.Schools.Necromancy)]
        [TestCase(CharacterClassConstants.Schools.Transmutation)]
        public void ClassFeatData(string collection)
        {
            Assert.That(classFeatData, Contains.Key(collection));
            AssertCollection(collection, [.. classFeatData[collection].Select(DataHelper.Parse)]);
        }

        [TestCase(CharacterClassConstants.Ranger, FeatConstants.CombatStyle, FeatConstants.ImprovedCombatStyle)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.ImprovedCombatStyle, FeatConstants.CombatStyleMastery)]
        public void FeatGroupOrderDependency(string collection, string prerequisiteFeat, string dependentFeat)
        {
            var feats = table[collection].Select(DataHelper.Parse<CharacterClassFeatDataSelection>).Select(f => f.Feat).ToList();
            var prerequisiteIndex = feats.IndexOf(prerequisiteFeat);
            var dependentIndex = feats.IndexOf(dependentFeat);

            Assert.That(prerequisiteIndex, Is.Not.Negative);
            Assert.That(dependentIndex, Is.Not.Negative);
            Assert.That(prerequisiteIndex, Is.LessThan(dependentIndex));
        }

        private static Dictionary<string, IEnumerable<CharacterClassFeatDataSelection>> GetClassFeatData()
        {
            var data = new Dictionary<string, IEnumerable<CharacterClassFeatDataSelection>>
            {
                [CharacterClassConstants.Adept] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Aristocrat] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MediumArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.ShieldProficiency),
                ],
                [CharacterClassConstants.Barbarian] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Illiteracy, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 1, "", FeatConstants.Frequencies.Day, 1, 3, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 2, "", FeatConstants.Frequencies.Day, 4, 7, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 3, "", FeatConstants.Frequencies.Day, 8, 11, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 4, "", FeatConstants.Frequencies.Day, 12, 15, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 5, "", FeatConstants.Frequencies.Day, 16, 19, 0, "", true),
                    BuildClassFeat(FeatConstants.Rage, "", 6, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.UncannyDodge, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 3, 5, 1, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 6, 8, 2, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 9, 11, 3, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 12, 14, 4, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 15, 17, 5, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 18, 0, 6, "", true),
                    BuildClassFeat(FeatConstants.ImprovedUncannyDodge, "", 0, "", "", 5, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 7, 9, 1, "", true),
                    BuildClassFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 10, 12, 2, "", true),
                    BuildClassFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 13, 15, 3, "", true),
                    BuildClassFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 16, 18, 4, "", true),
                    BuildClassFeat(FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 19, 0, 5, "", true),
                    BuildClassFeat(FeatConstants.GreaterRage, "", 0, "", "", 11, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.IndomitableWill, "", 0, "", "", 14, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TirelessRage, "", 0, "", "", 17, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MightyRage, "", 0, "", "", 20, 0, 0, "", true),
                ],
                [CharacterClassConstants.Bard] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Sap, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.Whip, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 1, "", FeatConstants.Frequencies.Day, 1, 1, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 2, "", FeatConstants.Frequencies.Day, 2, 2, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 3, "", FeatConstants.Frequencies.Day, 3, 3, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 4, "", FeatConstants.Frequencies.Day, 4, 4, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 5, "", FeatConstants.Frequencies.Day, 5, 5, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 6, "", FeatConstants.Frequencies.Day, 6, 6, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 7, "", FeatConstants.Frequencies.Day, 7, 7, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 8, "", FeatConstants.Frequencies.Day, 8, 8, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 9, "", FeatConstants.Frequencies.Day, 9, 9, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 10, "", FeatConstants.Frequencies.Day, 10, 10, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 11, "", FeatConstants.Frequencies.Day, 11, 11, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 12, "", FeatConstants.Frequencies.Day, 12, 12, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 13, "", FeatConstants.Frequencies.Day, 13, 13, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 14, "", FeatConstants.Frequencies.Day, 14, 14, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 15, "", FeatConstants.Frequencies.Day, 15, 15, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 16, "", FeatConstants.Frequencies.Day, 16, 16, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 17, "", FeatConstants.Frequencies.Day, 17, 17, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 18, "", FeatConstants.Frequencies.Day, 18, 18, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 19, "", FeatConstants.Frequencies.Day, 19, 19, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicMusic, "", 20, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.BardicKnowledge, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Countersong, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Fascinate, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.InspireCourage, "", 0, "", "", 1, 7, 1, "", true),
                    BuildClassFeat(FeatConstants.InspireCourage, "", 0, "", "", 8, 13, 2, "", true),
                    BuildClassFeat(FeatConstants.InspireCourage, "", 0, "", "", 14, 19, 3, "", true),
                    BuildClassFeat(FeatConstants.InspireCourage, "", 0, "", "", 20, 0, 4, "", true),
                    BuildClassFeat(FeatConstants.InspireCompetence, "", 0, "", "", 3, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Suggestion, "", 0, "", "", 6, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.InspireGreatness, "", 0, "", "", 9, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SongOfFreedom, "", 0, "", "", 12, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.InspireHeroics, "", 0, "", "", 15, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MassSuggestion, "", 0, "", "", 18, 0, 0, "", true),
                ],
                [CharacterClassConstants.Cleric] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MediumArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Turn, "Undead", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SpontaneousCasting, "", 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Commoner] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", false),
                ],
                [CharacterClassConstants.Druid] =
                [
                    BuildClassFeat(FeatConstants.SpontaneousCasting, FeatConstants.Foci.SummonNaturesAllySpells, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dart, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sling, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Shortspear, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Longspear, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sickle, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Scimitar, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.NatureSense, "", 0, "", "", 1, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.WildEmpathy, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 1, "", FeatConstants.Frequencies.Day, 5, 5, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 2, "", FeatConstants.Frequencies.Day, 6, 6, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 3, "", FeatConstants.Frequencies.Day, 7, 9, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 4, "", FeatConstants.Frequencies.Day, 10, 13, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 5, "", FeatConstants.Frequencies.Day, 14, 17, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "", 6, "", FeatConstants.Frequencies.Day, 18, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Large", 0, "", "", 8, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Tiny", 0, "", "", 11, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Plant", 0, "", "", 12, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Huge", 0, "", "", 15, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Elemental", 1, "", FeatConstants.Frequencies.Day, 16, 17, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Elemental", 2, "", FeatConstants.Frequencies.Day, 18, 19, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Elemental", 3, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildShape, "Huge Elemental", 0, "", "", 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WoodlandStride, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TracklessStep, "", 0, "", "", 3, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ResistNaturesLure, "", 0, "", "", 4, 0, 4, "", true),
                    BuildClassFeat(FeatConstants.AThousandFaces, "", 0, "", "", 13, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TimelessBody, "", 0, "", "", 15, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.VenomImmunity, "", 0, "", "", 9, 0, 0, "", true),
                ],
                [CharacterClassConstants.Expert] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Fighter] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MediumArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.ShieldProficiency),
                ],
                [CharacterClassConstants.Monk] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.HeavyCrossbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sling, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Handaxe, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Javelin, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.Kama, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.Nunchaku, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.Siangham, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ArmorBonus, "Add Wisdom bonus to AC if unarmored and unencumbered", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ArmorBonus, "", 0, "", "", 5, 9, 1, "", true),
                    BuildClassFeat(FeatConstants.ArmorBonus, "", 0, "", "", 10, 14, 2, "", true),
                    BuildClassFeat(FeatConstants.ArmorBonus, "", 0, "", "", 15, 19, 3, "", true),
                    BuildClassFeat(FeatConstants.ArmorBonus, "", 0, "", "", 20, 0, 4, "", true),
                    BuildClassFeat(FeatConstants.FlurryOfBlows, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.GreaterFlurry, "", 0, "", "", 11, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d4", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d6", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d10", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Small, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d6", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d10", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d10", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Medium, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "3d6", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "3d8", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.MonkUnarmedStrike, "4d8", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Large, true),
                    BuildClassFeat(FeatConstants.ImprovedUnarmedStrike, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "1", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "2", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "6", 0, "", "", 6, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ImprovedGrapple, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.ImprovedGrapple),
                    BuildClassFeat(FeatConstants.StunningFist, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.StunningFist),
                    BuildClassFeat(FeatConstants.CombatReflexes, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.CombatReflexes),
                    BuildClassFeat(FeatConstants.DeflectArrows, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.DeflectArrows),
                    BuildClassFeat(FeatConstants.ImprovedDisarm, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.ImprovedDisarm),
                    BuildClassFeat(FeatConstants.ImprovedTrip, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MonkBonusFeat, requiredFeatFocus: FeatConstants.ImprovedTrip),
                    BuildClassFeat(FeatConstants.Evasion, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 3, 5, 10, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 6, 8, 20, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 9, 11, 30, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 12, 14, 40, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 15, 17, 50, "", true),
                    BuildClassFeat(FeatConstants.FastMovement, "", 0, "", "", 18, 0, 60, "", true),
                    BuildClassFeat(FeatConstants.StillMind, "", 0, "", "", 3, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.KiStrike, "Magic", 0, "", "", 4, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.KiStrike, "Lawful", 0, "", "", 10, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.KiStrike, "Adamantine", 0, "", "", 16, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 4, 5, 20, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 6, 7, 30, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 8, 9, 40, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 10, 11, 50, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 12, 13, 60, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 14, 15, 70, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 16, 17, 80, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "", 0, "", "", 18, 19, 90, "", true),
                    BuildClassFeat(FeatConstants.SlowFall, "Any distance", 0, "", "", 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.PurityOfBody, "", 0, "", "", 5, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WholenessOfBody, "", 0, "", "", 7, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ImprovedEvasion, "", 0, "", "", 9, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.DiamondBody, "", 0, "", "", 11, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.AbundantStep, "", 1, "", FeatConstants.Frequencies.Day, 12, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.DiamondSoul, "", 0, "", "", 13, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.QuiveringPalm, "", 1, "", FeatConstants.Frequencies.Week, 15, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TimelessBody, "", 0, "", "", 17, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TongueOfSunAndMoon, "", 0, "", "", 17, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.EmptyBody, "", 0, "", "", 19, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.PerfectSelf, "", 0, "", "", 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.Shuriken, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Paladin] =
                [
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 1, "", FeatConstants.Frequencies.Week, 6, 8, 0, "", true),
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 2, "", FeatConstants.Frequencies.Week, 9, 11, 0, "", true),
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 3, "", FeatConstants.Frequencies.Week, 12, 14, 0, "", true),
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 4, "", FeatConstants.Frequencies.Week, 15, 17, 0, "", true),
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 5, "", FeatConstants.Frequencies.Week, 18, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Turn, "Undead (as cleric of level - 3)", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 4, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.DivineHealth, "", 0, "", "", 3, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.AuraOfCourage, "", 0, "", "", 3, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LayOnHands, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.DivineGrace, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SmiteEvil, "", 1, "", FeatConstants.Frequencies.Day, 1, 4, 0, "", true),
                    BuildClassFeat(FeatConstants.SmiteEvil, "", 2, "", FeatConstants.Frequencies.Day, 5, 9, 0, "", true),
                    BuildClassFeat(FeatConstants.SmiteEvil, "", 3, "", FeatConstants.Frequencies.Day, 10, 14, 0, "", true),
                    BuildClassFeat(FeatConstants.SmiteEvil, "", 4, "", FeatConstants.Frequencies.Day, 15, 19, 0, "", true),
                    BuildClassFeat(FeatConstants.SmiteEvil, "", 5, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 0, "", FeatConstants.Frequencies.AtWill, 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.AuraOfGood, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MediumArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Ranger] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 1, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 5, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 10, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 15, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 20, 0, 2, "", true),
                    BuildClassFeat(FeatConstants.Track, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.WildEmpathy, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.CombatStyle, FeatConstants.CombatStyle, 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Endurance, "", 0, "", "", 3, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ImprovedCombatStyle, FeatConstants.CombatStyle, 0, "", "", 6, 0, 0, "", true, requiredFeat: FeatConstants.CombatStyle),
                    BuildClassFeat(FeatConstants.WoodlandStride, "", 0, "", "", 7, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SwiftTracker, "", 0, "", "", 8, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Evasion, "", 0, "", "", 9, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.CombatStyleMastery, FeatConstants.CombatStyle, 0, "", "", 11, 0, 0, "", true, requiredFeat: FeatConstants.ImprovedCombatStyle),
                    BuildClassFeat(FeatConstants.Camouflage, "", 0, "", "", 13, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.HideInPlainSight, "", 0, "", "", 17, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.RapidShot, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.CombatStyle, requiredFeatFocus: FeatConstants.Foci.Archery),
                    BuildClassFeat(FeatConstants.TwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.CombatStyle, requiredFeatFocus: FeatConstants.TwoWeaponFighting),
                    BuildClassFeat(FeatConstants.Manyshot, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.ImprovedCombatStyle, requiredFeatFocus: FeatConstants.Foci.Archery),
                    BuildClassFeat(FeatConstants.ImprovedTwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.ImprovedCombatStyle, requiredFeatFocus: FeatConstants.TwoWeaponFighting),
                    BuildClassFeat(FeatConstants.ImprovedPreciseShot, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.CombatStyleMastery, requiredFeatFocus: FeatConstants.Foci.Archery),
                    BuildClassFeat(FeatConstants.GreaterTwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.CombatStyleMastery, requiredFeatFocus: FeatConstants.TwoWeaponFighting),
                ],
                [CharacterClassConstants.Rogue] =
                [
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 1, 2, 1, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 3, 4, 2, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 5, 6, 3, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 7, 8, 4, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 9, 10, 5, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 11, 12, 6, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 13, 14, 7, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 15, 16, 8, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 17, 18, 9, "", true),
                    BuildClassFeat(FeatConstants.SneakAttack, "", 0, "", "", 19, 0, 10, "", true),
                    BuildClassFeat(FeatConstants.Trapfinding, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.Evasion, "", 0, "", "", 2, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.UncannyDodge, "", 0, "", "", 4, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 3, 5, 1, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 6, 8, 2, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 9, 11, 3, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 12, 14, 4, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 15, 17, 5, "", true),
                    BuildClassFeat(FeatConstants.TrapSense, "", 0, "", "", 18, 0, 6, "", true),
                    BuildClassFeat(FeatConstants.ImprovedUncannyDodge, "", 0, "", "", 8, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.ExoticWeaponProficiency, WeaponConstants.HandCrossbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Sap, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Sorcerer] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Warrior] =
                [
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.LightArmorProficiency),
                    BuildClassFeat(FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.MediumArmorProficiency),
                    BuildClassFeat(FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, requiredFeat: FeatConstants.ShieldProficiency),
                ],
                [CharacterClassConstants.Wizard] =
                [
                    BuildClassFeat(FeatConstants.ScribeScroll, "", 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.HeavyCrossbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", "", 1, 0, 0, "", true),
                    BuildClassFeat(FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Air] =
                [
                    BuildClassFeat(FeatConstants.Turn, "Turn earth creatures, rebuke air creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Animal] =
                [
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals, 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Chaos] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Chaos, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Death] =
                [
                    BuildClassFeat(FeatConstants.DeathTouch, "", 1, "", FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Destruction] =
                [
                    BuildClassFeat(FeatConstants.Smite, "", 1, "", FeatConstants.Frequencies.Day, 1, 0, 4, "", true),
                ],
                [CharacterClassConstants.Domains.Earth] =
                [
                    BuildClassFeat(FeatConstants.Turn, "Turn air creatures, rebuke earth creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Evil] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Evil, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Fire] =
                [
                    BuildClassFeat(FeatConstants.Turn, "Turn water creatures, rebuke fire creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Good] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Good, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Healing] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Healing, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Knowledge] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Schools.Divination, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Law] =
                [
                    BuildClassFeat(FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Law, 0, "", "", 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Luck] =
                [
                    BuildClassFeat(FeatConstants.GoodFortune, "", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Magic] =
                [
                    BuildClassFeat(FeatConstants.UseMagicDeviceAsWizard, "Use as if a Wizard of half your Cleric level", 0, "", "", 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Plant] =
                [
                    BuildClassFeat(FeatConstants.Turn, "Rebuke plant creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Protection] =
                [
                    BuildClassFeat(FeatConstants.SpellLikeAbility, "Grant someone you touch a resistance bonus equal to your cleric level on his or her next saving throw.", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Strength] =
                [
                    BuildClassFeat(FeatConstants.SupernaturalStrength, "Enhance strength by cleric level, lasts 1 round", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Sun] =
                [
                    BuildClassFeat(FeatConstants.GreaterTurning, "Undead", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Travel] =
                [
                    BuildClassFeat(FeatConstants.SpellLikeAbility, SpellConstants.FreedomOfMovement + " (Total time of 1 round/level)", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true),
                ],
                [CharacterClassConstants.Domains.Trickery] = [],
                [CharacterClassConstants.Domains.War] =
                [
                    BuildClassFeat(FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 0, 0, 0, "", false),
                    BuildClassFeat(FeatConstants.WeaponFocus, FeatConstants.Foci.WeaponsWithUnarmedAndGrappleAndRay, 0, "", "", 0, 0, 0, "", false, requiredFeat: ItemTypeConstants.Weapon + GroupConstants.Proficiency),
                ],
                [CharacterClassConstants.Domains.Water] =
                [
                    BuildClassFeat(FeatConstants.Turn, "Turn fire creatures, rebuke water creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true),
                ],
                [CharacterClassConstants.Schools.Abjuration] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Abjuration spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Conjuration] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Conjuration spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Divination] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Divination spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Enchantment] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Enchantment spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Evocation] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Evocation spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Illusion] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Illusion spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Necromancy] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Necromancy spells)", 0, "", "", 1, 0, 2, "", true),
                ],
                [CharacterClassConstants.Schools.Transmutation] =
                [
                    BuildClassFeat(FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Transmutation spells)", 0, "", "", 1, 0, 2, "", true),
                ]
            };

            return data;
        }

        private static CharacterClassFeatDataSelection BuildClassFeat(
            string feat,
            string focusType,
            int frequencyQuantity,
            string frequencyQuantityStat,
            string frequencyTimePeriod,
            int minimumLevel,
            int maximumLevel,
            int power,
            string sizeRequirement,
            bool allowFocusOfAll,
            string requiredFeat = "",
            string requiredFeatFocus = "")
        {
            var selection = new CharacterClassFeatDataSelection
            {
                Feat = feat,
                FocusType = focusType,
                Frequency = new Frequency { Quantity = frequencyQuantity, TimePeriod = frequencyTimePeriod },
                FrequencyQuantityAbility = frequencyQuantityStat,
                MinimumLevel = minimumLevel,
                MaximumLevel = maximumLevel,
                Power = power,
                SizeRequirement = sizeRequirement,
                AllowFocusOfAll = allowFocusOfAll,
            };

            if (!string.IsNullOrEmpty(requiredFeat))
                selection.RequiredFeats = [new RequiredFeatDataSelection { Feat = requiredFeat, Focus = requiredFeatFocus }];

            return selection;
        }
    }
}
