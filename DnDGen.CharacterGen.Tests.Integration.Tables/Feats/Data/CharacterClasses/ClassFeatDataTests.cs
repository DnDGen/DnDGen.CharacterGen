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
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses
{
    [TestFixture]
    public class ClassFeatDataTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.Set.Collection.ClassFeatData;

        [Test]
        public override void CollectionNames()
        {
            var names = new[]
            {
                CharacterClassConstants.Adept,
                CharacterClassConstants.Aristocrat,
                CharacterClassConstants.Barbarian,
                CharacterClassConstants.Bard,
                CharacterClassConstants.Cleric,
                CharacterClassConstants.Commoner,
                CharacterClassConstants.Druid,
                CharacterClassConstants.Expert,
                CharacterClassConstants.Fighter,
                CharacterClassConstants.Monk,
                CharacterClassConstants.Paladin,
                CharacterClassConstants.Ranger,
                CharacterClassConstants.Rogue,
                CharacterClassConstants.Sorcerer,
                CharacterClassConstants.Warrior,
                CharacterClassConstants.Wizard,
                CharacterClassConstants.Domains.Air,
                CharacterClassConstants.Domains.Animal,
                CharacterClassConstants.Domains.Chaos,
                CharacterClassConstants.Domains.Death,
                CharacterClassConstants.Domains.Destruction,
                CharacterClassConstants.Domains.Earth,
                CharacterClassConstants.Domains.Evil,
                CharacterClassConstants.Domains.Fire,
                CharacterClassConstants.Domains.Good,
                CharacterClassConstants.Domains.Healing,
                CharacterClassConstants.Domains.Knowledge,
                CharacterClassConstants.Domains.Law,
                CharacterClassConstants.Domains.Luck,
                CharacterClassConstants.Domains.Magic,
                CharacterClassConstants.Domains.Plant,
                CharacterClassConstants.Domains.Protection,
                CharacterClassConstants.Domains.Strength,
                CharacterClassConstants.Domains.Sun,
                CharacterClassConstants.Domains.Travel,
                CharacterClassConstants.Domains.Trickery,
                CharacterClassConstants.Domains.War,
                CharacterClassConstants.Domains.Water,
                CharacterClassConstants.Schools.Abjuration,
                CharacterClassConstants.Schools.Conjuration,
                CharacterClassConstants.Schools.Divination,
                CharacterClassConstants.Schools.Enchantment,
                CharacterClassConstants.Schools.Evocation,
                CharacterClassConstants.Schools.Illusion,
                CharacterClassConstants.Schools.Necromancy,
                CharacterClassConstants.Schools.Transmutation,
            };

            AssertCollectionNames(names);
        }

        [TestCase(CharacterClassConstants.Adept, 1)]
        [TestCase(CharacterClassConstants.Aristocrat, 7)]
        [TestCase(CharacterClassConstants.Barbarian, 30)]
        [TestCase(CharacterClassConstants.Bard, 42)]
        [TestCase(CharacterClassConstants.Cleric, 6)]
        [TestCase(CharacterClassConstants.Commoner, 1)]
        [TestCase(CharacterClassConstants.Druid, 34)]
        [TestCase(CharacterClassConstants.Expert, 2)]
        [TestCase(CharacterClassConstants.Fighter, 7)]
        [TestCase(CharacterClassConstants.Monk, 78)]
        [TestCase(CharacterClassConstants.Paladin, 23)]
        [TestCase(CharacterClassConstants.Ranger, 26)]
        [TestCase(CharacterClassConstants.Rogue, 27)]
        [TestCase(CharacterClassConstants.Sorcerer, 1)]
        [TestCase(CharacterClassConstants.Warrior, 7)]
        [TestCase(CharacterClassConstants.Wizard, 6)]
        [TestCase(CharacterClassConstants.Domains.Air, 1)]
        [TestCase(CharacterClassConstants.Domains.Animal, 1)]
        [TestCase(CharacterClassConstants.Domains.Chaos, 1)]
        [TestCase(CharacterClassConstants.Domains.Death, 1)]
        [TestCase(CharacterClassConstants.Domains.Destruction, 1)]
        [TestCase(CharacterClassConstants.Domains.Earth, 1)]
        [TestCase(CharacterClassConstants.Domains.Evil, 1)]
        [TestCase(CharacterClassConstants.Domains.Fire, 1)]
        [TestCase(CharacterClassConstants.Domains.Good, 1)]
        [TestCase(CharacterClassConstants.Domains.Healing, 1)]
        [TestCase(CharacterClassConstants.Domains.Knowledge, 1)]
        [TestCase(CharacterClassConstants.Domains.Law, 1)]
        [TestCase(CharacterClassConstants.Domains.Luck, 1)]
        [TestCase(CharacterClassConstants.Domains.Magic, 1)]
        [TestCase(CharacterClassConstants.Domains.Plant, 1)]
        [TestCase(CharacterClassConstants.Domains.Protection, 1)]
        [TestCase(CharacterClassConstants.Domains.Strength, 1)]
        [TestCase(CharacterClassConstants.Domains.Sun, 1)]
        [TestCase(CharacterClassConstants.Domains.Travel, 1)]
        [TestCase(CharacterClassConstants.Domains.Trickery, 0)]
        [TestCase(CharacterClassConstants.Domains.War, 2)]
        [TestCase(CharacterClassConstants.Domains.Water, 1)]
        [TestCase(CharacterClassConstants.Schools.Abjuration, 1)]
        [TestCase(CharacterClassConstants.Schools.Conjuration, 1)]
        [TestCase(CharacterClassConstants.Schools.Divination, 1)]
        [TestCase(CharacterClassConstants.Schools.Enchantment, 1)]
        [TestCase(CharacterClassConstants.Schools.Evocation, 1)]
        [TestCase(CharacterClassConstants.Schools.Illusion, 1)]
        [TestCase(CharacterClassConstants.Schools.Necromancy, 1)]
        [TestCase(CharacterClassConstants.Schools.Transmutation, 1)]
        public void EntryCount(string collection, int count)
        {
            Assert.That(table[collection].Count(), Is.EqualTo(count));
        }

        [TestCase(CharacterClassConstants.Adept, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MediumArmorProficiency)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Aristocrat, FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.ShieldProficiency)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.FastMovement, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Illiteracy, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 1, "", FeatConstants.Frequencies.Day, 1, 3, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 2, "", FeatConstants.Frequencies.Day, 4, 7, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 3, "", FeatConstants.Frequencies.Day, 8, 11, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 4, "", FeatConstants.Frequencies.Day, 12, 15, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 5, "", FeatConstants.Frequencies.Day, 16, 19, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.Rage, "", 6, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.UncannyDodge, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 3, 5, 1, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 6, 8, 2, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 9, 11, 3, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 12, 14, 4, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 15, 17, 5, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TrapSense, "", 0, "", "", 18, 0, 6, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.ImprovedUncannyDodge, "", 0, "", "", 5, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 7, 9, 1, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 10, 12, 2, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 13, 15, 3, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 16, 18, 4, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.DamageReduction, "Nothing overcomes", 1, "", FeatConstants.Frequencies.Hit, 19, 0, 5, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.GreaterRage, "", 0, "", "", 11, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.IndomitableWill, "", 0, "", "", 14, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.TirelessRage, "", 0, "", "", 17, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Barbarian, FeatConstants.MightyRage, "", 0, "", "", 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MartialWeaponProficiency, WeaponConstants.Longsword, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MartialWeaponProficiency, WeaponConstants.Sap, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.ExoticWeaponProficiency, WeaponConstants.Whip, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 1, "", FeatConstants.Frequencies.Day, 1, 1, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 2, "", FeatConstants.Frequencies.Day, 2, 2, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 3, "", FeatConstants.Frequencies.Day, 3, 3, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 4, "", FeatConstants.Frequencies.Day, 4, 4, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 5, "", FeatConstants.Frequencies.Day, 5, 5, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 6, "", FeatConstants.Frequencies.Day, 6, 6, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 7, "", FeatConstants.Frequencies.Day, 7, 7, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 8, "", FeatConstants.Frequencies.Day, 8, 8, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 9, "", FeatConstants.Frequencies.Day, 9, 9, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 10, "", FeatConstants.Frequencies.Day, 10, 10, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 11, "", FeatConstants.Frequencies.Day, 11, 11, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 12, "", FeatConstants.Frequencies.Day, 12, 12, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 13, "", FeatConstants.Frequencies.Day, 13, 13, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 14, "", FeatConstants.Frequencies.Day, 14, 14, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 15, "", FeatConstants.Frequencies.Day, 15, 15, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 16, "", FeatConstants.Frequencies.Day, 16, 16, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 17, "", FeatConstants.Frequencies.Day, 17, 17, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 18, "", FeatConstants.Frequencies.Day, 18, 18, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 19, "", FeatConstants.Frequencies.Day, 19, 19, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicMusic, "", 20, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.BardicKnowledge, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.Countersong, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.Fascinate, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireCourage, "", 0, "", "", 1, 7, 1, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireCourage, "", 0, "", "", 8, 13, 2, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireCourage, "", 0, "", "", 14, 19, 3, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireCourage, "", 0, "", "", 20, 0, 4, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireCompetence, "", 0, "", "", 3, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.Suggestion, "", 0, "", "", 6, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireGreatness, "", 0, "", "", 9, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.SongOfFreedom, "", 0, "", "", 12, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.InspireHeroics, "", 0, "", "", 15, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Bard, FeatConstants.MassSuggestion, "", 0, "", "", 18, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MediumArmorProficiency)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Cleric, FeatConstants.Turn, "Undead", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Commoner, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", false)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dart, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sling, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Shortspear, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Longspear, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sickle, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.MartialWeaponProficiency, WeaponConstants.Scimitar, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.NatureSense, "", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildEmpathy, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 1, "", FeatConstants.Frequencies.Day, 5, 5, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 2, "", FeatConstants.Frequencies.Day, 6, 6, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 3, "", FeatConstants.Frequencies.Day, 7, 9, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 4, "", FeatConstants.Frequencies.Day, 10, 13, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 5, "", FeatConstants.Frequencies.Day, 14, 17, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "", 6, "", FeatConstants.Frequencies.Day, 18, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Large", 0, "", "", 8, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Tiny", 0, "", "", 11, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Plant", 0, "", "", 12, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Huge", 0, "", "", 15, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Elemental", 1, "", FeatConstants.Frequencies.Day, 16, 17, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Elemental", 2, "", FeatConstants.Frequencies.Day, 18, 19, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Elemental", 3, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WildShape, "Huge Elemental", 0, "", "", 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.WoodlandStride, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.TracklessStep, "", 0, "", "", 3, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.ResistNaturesLure, "", 0, "", "", 4, 0, 4, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.AThousandFaces, "", 0, "", "", 13, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.TimelessBody, "", 0, "", "", 15, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Druid, FeatConstants.VenomImmunity, "", 0, "", "", 9, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Expert, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Expert, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MediumArmorProficiency)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Fighter, FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.ShieldProficiency)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.HeavyCrossbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Sling, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MartialWeaponProficiency, WeaponConstants.Handaxe, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Javelin, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ExoticWeaponProficiency, WeaponConstants.Kama, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ExoticWeaponProficiency, WeaponConstants.Nunchaku, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ExoticWeaponProficiency, WeaponConstants.Siangham, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ArmorBonus, "Add Wisdom bonus to AC if unarmored and unencumbered", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ArmorBonus, "", 0, "", "", 5, 9, 1, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ArmorBonus, "", 0, "", "", 10, 14, 2, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ArmorBonus, "", 0, "", "", 15, 19, 3, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ArmorBonus, "", 0, "", "", 20, 0, 4, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FlurryOfBlows, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.GreaterFlurry, "", 0, "", "", 11, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d4", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d6", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d10", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Small, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d6", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d10", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d10", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Medium, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "1d8", 0, "", "", 1, 3, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d6", 0, "", "", 4, 7, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "2d8", 0, "", "", 8, 11, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "3d6", 0, "", "", 12, 15, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "3d8", 0, "", "", 16, 19, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkUnarmedStrike, "4d8", 0, "", "", 20, 0, 0, RaceConstants.Sizes.Large, true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ImprovedUnarmedStrike, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "1", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "2", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.MonkBonusFeat, FeatConstants.MonkBonusFeat + "6", 0, "", "", 6, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ImprovedGrapple, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.ImprovedGrapple)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.StunningFist, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.StunningFist)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.CombatReflexes, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.CombatReflexes)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.DeflectArrows, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.DeflectArrows)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ImprovedDisarm, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.ImprovedDisarm)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ImprovedTrip, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MonkBonusFeat, FeatConstants.ImprovedTrip)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.Evasion, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 3, 5, 10, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 6, 8, 20, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 9, 11, 30, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 12, 14, 40, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 15, 17, 50, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.FastMovement, "", 0, "", "", 18, 0, 60, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.StillMind, "", 0, "", "", 3, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.KiStrike, "Magic", 0, "", "", 4, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.KiStrike, "Lawful", 0, "", "", 10, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.KiStrike, "Adamantine", 0, "", "", 16, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 4, 5, 20, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 6, 7, 30, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 8, 9, 40, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 10, 11, 50, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 12, 13, 60, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 14, 15, 70, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 16, 17, 80, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "", 0, "", "", 18, 19, 90, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.SlowFall, "Any distance", 0, "", "", 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.PurityOfBody, "", 0, "", "", 5, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.WholenessOfBody, "", 0, "", "", 7, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ImprovedEvasion, "", 0, "", "", 9, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.DiamondBody, "", 0, "", "", 11, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.AbundantStep, "", 1, "", FeatConstants.Frequencies.Day, 12, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.DiamondSoul, "", 0, "", "", 13, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.QuiveringPalm, "", 1, "", FeatConstants.Frequencies.Week, 15, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.TimelessBody, "", 0, "", "", 17, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.TongueOfSunAndMoon, "", 0, "", "", 17, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.EmptyBody, "", 0, "", "", 19, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.PerfectSelf, "", 0, "", "", 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Monk, FeatConstants.ExoticWeaponProficiency, WeaponConstants.Shuriken, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 1, "", FeatConstants.Frequencies.Week, 6, 8, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 2, "", FeatConstants.Frequencies.Week, 9, 11, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 3, "", FeatConstants.Frequencies.Week, 12, 14, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 4, "", FeatConstants.Frequencies.Week, 15, 17, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.RemoveDisease, 5, "", FeatConstants.Frequencies.Week, 18, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.Turn, "Undead (as cleric of level - 3)", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 4, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.DivineHealth, "", 0, "", "", 3, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.AuraOfCourage, "", 0, "", "", 3, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.LayOnHands, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.DivineGrace, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SmiteEvil, "", 1, "", FeatConstants.Frequencies.Day, 1, 4, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SmiteEvil, "", 2, "", FeatConstants.Frequencies.Day, 5, 9, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SmiteEvil, "", 3, "", FeatConstants.Frequencies.Day, 10, 14, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SmiteEvil, "", 4, "", FeatConstants.Frequencies.Day, 15, 19, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SmiteEvil, "", 5, "", FeatConstants.Frequencies.Day, 20, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SpellLikeAbility, SpellConstants.DetectEvil, 0, "", FeatConstants.Frequencies.AtWill, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.AuraOfGood, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MediumArmorProficiency)]
        [TestCase(CharacterClassConstants.Paladin, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 5, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 10, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 15, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.FavoredEnemy, GroupConstants.FavoredEnemies, 0, "", "", 20, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.Track, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.WildEmpathy, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.CombatStyle, FeatConstants.CombatStyle, 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.Endurance, "", 0, "", "", 3, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.ImprovedCombatStyle, FeatConstants.CombatStyle, 0, "", "", 6, 0, 0, "", true, FeatConstants.CombatStyle)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.WoodlandStride, "", 0, "", "", 7, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.SwiftTracker, "", 0, "", "", 8, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.Evasion, "", 0, "", "", 9, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.CombatStyleMastery, FeatConstants.CombatStyle, 0, "", "", 11, 0, 0, "", true, FeatConstants.ImprovedCombatStyle)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.Camouflage, "", 0, "", "", 13, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.HideInPlainSight, "", 0, "", "", 17, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.RapidShot, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.CombatStyle, FeatConstants.Foci.Archery)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.TwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.CombatStyle, FeatConstants.TwoWeaponFighting)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.Manyshot, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.ImprovedCombatStyle, FeatConstants.Foci.Archery)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.ImprovedTwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.ImprovedCombatStyle, FeatConstants.TwoWeaponFighting)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.ImprovedPreciseShot, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.CombatStyleMastery, FeatConstants.Foci.Archery)]
        [TestCase(CharacterClassConstants.Ranger, FeatConstants.GreaterTwoWeaponFighting, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.CombatStyleMastery, FeatConstants.TwoWeaponFighting)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 1, 2, 1, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 3, 4, 2, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 5, 6, 3, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 7, 8, 4, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 9, 10, 5, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 11, 12, 6, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 13, 14, 7, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 15, 16, 8, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 17, 18, 9, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SneakAttack, "", 0, "", "", 19, 0, 10, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.Trapfinding, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.Evasion, "", 0, "", "", 2, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.UncannyDodge, "", 0, "", "", 4, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 3, 5, 1, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 6, 8, 2, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 9, 11, 3, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 12, 14, 4, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 15, 17, 5, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.TrapSense, "", 0, "", "", 18, 0, 6, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.ImprovedUncannyDodge, "", 0, "", "", 8, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.ExoticWeaponProficiency, WeaponConstants.HandCrossbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.MartialWeaponProficiency, WeaponConstants.Rapier, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.MartialWeaponProficiency, WeaponConstants.Sap, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.MartialWeaponProficiency, WeaponConstants.Shortbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.MartialWeaponProficiency, WeaponConstants.ShortSword, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Rogue, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Sorcerer, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.SimpleWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.LightArmorProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.MediumArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.LightArmorProficiency)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.HeavyArmorProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.MediumArmorProficiency)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.ShieldProficiency, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Warrior, FeatConstants.TowerShieldProficiency, "", 0, "", "", 1, 0, 0, "", true, FeatConstants.ShieldProficiency)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.ScribeScroll, "", 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Club, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Dagger, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.SimpleWeaponProficiency, WeaponConstants.HeavyCrossbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.SimpleWeaponProficiency, WeaponConstants.LightCrossbow, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Wizard, FeatConstants.SimpleWeaponProficiency, WeaponConstants.Quarterstaff, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Air, FeatConstants.Turn, "Turn earth creatures, rebuke air creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Animal, FeatConstants.SpellLikeAbility, SpellConstants.SpeakWithAnimals, 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Chaos, FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Chaos, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Death, FeatConstants.DeathTouch, "", 1, "", FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Destruction, FeatConstants.Smite, "", 1, "", FeatConstants.Frequencies.Day, 1, 0, 4, "", true)]
        [TestCase(CharacterClassConstants.Domains.Earth, FeatConstants.Turn, "Turn air creatures, rebuke earth creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Evil, FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Evil, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Fire, FeatConstants.Turn, "Turn water creatures, rebuke fire creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Good, FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Good, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Healing, FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Healing, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Knowledge, FeatConstants.CastSpellBonus, CharacterClassConstants.Schools.Divination, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Law, FeatConstants.CastSpellBonus, CharacterClassConstants.Domains.Law, 0, "", "", 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Luck, FeatConstants.GoodFortune, "", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Magic, FeatConstants.UseMagicDeviceAsWizard, "Use as if a Wizard of half your Cleric level", 0, "", "", 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Plant, FeatConstants.Turn, "Rebuke plant creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Protection, FeatConstants.SpellLikeAbility, "Grant someone you touch a resistance bonus equal to your cleric level on his or her next saving throw.", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Strength, FeatConstants.SupernaturalStrength, "Enhance strength by cleric level, lasts 1 round", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Sun, FeatConstants.GreaterTurning, "Undead", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.Travel, FeatConstants.SpellLikeAbility, SpellConstants.FreedomOfMovement + " (Total time of 1 round/level)", 1, "", FeatConstants.Frequencies.Day, 0, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Domains.War, FeatConstants.MartialWeaponProficiency, FeatConstants.Foci.All, 0, "", "", 0, 0, 0, "", false)]
        [TestCase(CharacterClassConstants.Domains.War, FeatConstants.WeaponFocus, FeatConstants.Foci.WeaponsWithUnarmedAndGrappleAndRay, 0, "", "", 0, 0, 0, "", false, ItemTypeConstants.Weapon + GroupConstants.Proficiency)]
        [TestCase(CharacterClassConstants.Domains.Water, FeatConstants.Turn, "Turn fire creatures, rebuke water creatures", 3, AbilityConstants.Charisma, FeatConstants.Frequencies.Day, 1, 0, 0, "", true)]
        [TestCase(CharacterClassConstants.Schools.Abjuration, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Abjuration spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Conjuration, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Conjuration spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Divination, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Divination spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Enchantment, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Enchantment spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Evocation, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Evocation spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Illusion, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Illusion spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Necromancy, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Necromancy spells)", 0, "", "", 1, 0, 2, "", true)]
        [TestCase(CharacterClassConstants.Schools.Transmutation, FeatConstants.SkillBonus, SkillConstants.Spellcraft + " (Learn Transmutation spells)", 0, "", "", 1, 0, 2, "", true)]
        public void ClassFeatData(string collection, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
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

            Assert.That(table[collection], Has.Exactly(1).EqualTo(DataHelper.Parse(selection)));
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
    }
}
