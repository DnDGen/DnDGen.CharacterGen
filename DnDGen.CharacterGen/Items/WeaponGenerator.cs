using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Items.Selectors;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using DnDGen.TreasureGen.Items.Mundane;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Items
{
    internal class WeaponGenerator(
        ICollectionSelector collectionsSelector,
        JustInTimeFactory justInTimeFactory,
        ITreasureLevelSelector treasureLevelSelector,
        IPercentileSelector percentileSelector) : IWeaponGenerator
    {
        private static readonly Dictionary<string, string> RodWeapons = new()
        {
            [RodConstants.Alertness] = WeaponConstants.LightMace,
            [RodConstants.Flailing] = WeaponConstants.DireFlail,
            [RodConstants.LordlyMight] = WeaponConstants.LightMace,
            [RodConstants.Python] = WeaponConstants.Quarterstaff,
            [RodConstants.ThunderAndLightning] = WeaponConstants.LightMace,
            [RodConstants.Viper] = WeaponConstants.HeavyMace,
            [RodConstants.Withering] = WeaponConstants.LightMace,
        };

        private readonly ICollectionSelector collectionsSelector = collectionsSelector;
        private readonly MundaneItemGenerator mundaneWeaponGenerator = justInTimeFactory.Build<MundaneItemGenerator>(ItemTypeConstants.Weapon);
        private readonly MagicalItemGenerator magicalWeaponGenerator = justInTimeFactory.Build<MagicalItemGenerator>(ItemTypeConstants.Weapon);
        private readonly ITreasureLevelSelector treasureLevelSelector = treasureLevelSelector;
        private readonly IPercentileSelector percentileSelector = percentileSelector;
        private readonly MagicalItemGenerator rodGenerator = justInTimeFactory.Build<MagicalItemGenerator>(ItemTypeConstants.Rod);

        public Weapon GenerateFrom(FeatCollections feats, CharacterClass characterClass, Race race)
        {
            var allWeapons = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, ItemTypeConstants.Weapon);
            var ammo = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.Ammunition);
            var filteredWeapons = allWeapons.Except(ammo);

            var weapon = GenerateFiltered(feats, characterClass, race, filteredWeapons);
            return weapon;
        }

        private IEnumerable<Feat> GetNonProficiencyFeatsWithWeaponFoci(IEnumerable<Feat> feats, IEnumerable<string> filteredWeapons = null)
        {
            var proficiencyFeats = GetProficiencyFeats(feats);
            var allWeapons = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, ItemTypeConstants.Weapon);

            var nonProficiencyFeats = feats.Except(proficiencyFeats).Where(f => f.Name != FeatConstants.WeaponFamiliarity);
            return nonProficiencyFeats.Where(f => GetPossibleWeapons(f, feats, filteredWeapons).Any());
        }

        private IEnumerable<Feat> GetProficiencyFeats(IEnumerable<Feat> feats, IEnumerable<string> filteredWeapons = null)
        {
            var proficiencyFeatNames = collectionsSelector.SelectFrom(
                Config.Name,
                TableNameConstants.Set.Collection.FeatGroups,
                ItemTypeConstants.Weapon + GroupConstants.Proficiency);
            return feats.Where(f => proficiencyFeatNames.Contains(f.Name) && GetPossibleWeapons(f, feats, filteredWeapons).Any());
        }

        public Weapon GenerateAmmunition(CharacterClass characterClass, Race race, string ammunitionType)
        {
            var ammunition = GenerateFrom(ammunitionType, characterClass, race);
            return ammunition;
        }

        public Weapon GenerateMeleeFrom(FeatCollections feats, CharacterClass characterClass, Race race)
        {
            var meleeWeapons = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.Melee);
            var weapon = GenerateFiltered(feats, characterClass, race, meleeWeapons);
            return weapon;
        }

        private Weapon GenerateFiltered(FeatCollections feats, CharacterClass characterClass, Race race, IEnumerable<string> filteredWeapons)
        {
            var possibleWeapons = GetPossibleWeapons(feats.All, filteredWeapons);
            if (!possibleWeapons.Any())
                return null;

            var power = treasureLevelSelector.SelectPowerFrom(characterClass, race);
            if (ReplaceWithRod(power))
            {
                var possibleRods = RodWeapons.Where(kvp => possibleWeapons.Contains(kvp.Value)).Select(kvp => kvp.Key);
                if (possibleRods.Any())
                {
                    var rodName = collectionsSelector.SelectRandomFrom(possibleRods);
                    var rod = rodGenerator.Generate(power, rodName, race.Size);
                    return rod as Weapon;
                }
            }

            var weaponName = GetPreferredWeapon(feats, filteredWeapons);
            var filteredWeapon = GenerateWeapon(power, weaponName, race);
            return filteredWeapon as Weapon;
        }

        private bool ReplaceWithRod(string power)
        {
            if (power != PowerConstants.Medium && power != PowerConstants.Major)
                return false;

            return percentileSelector.SelectFrom<bool>(Config.Name, TableNameConstants.Set.TrueOrFalse.RodAsWeapon);
        }

        private IEnumerable<string> GetPossibleWeapons(IEnumerable<Feat> feats, IEnumerable<string> filteredWeapons)
        {
            var nonProficiencyFeats = GetNonProficiencyFeatsWithWeaponFoci(feats);
            var proficiencyFeats = GetProficiencyFeats(feats);

            var nonProficiencyWeapons = nonProficiencyFeats.SelectMany(f => GetPossibleWeapons(f, feats));
            var proficiencyWeapons = proficiencyFeats.SelectMany(f => GetPossibleWeapons(f, feats));

            return proficiencyWeapons.Concat(nonProficiencyWeapons).Intersect(filteredWeapons);
        }

        private IEnumerable<string> GetPossibleWeapons(Feat feat, IEnumerable<Feat> allFeats, IEnumerable<string> filteredWeapons = null)
        {
            var possibleWeapons = feat.Foci;
            var isWeaponFeat = collectionsSelector.IsCollection(Config.Name, TableNameConstants.Set.Collection.FeatFoci, feat.Name);

            if (feat.Foci.Contains(FeatConstants.Foci.All) && isWeaponFeat)
            {
                possibleWeapons = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatFoci, feat.Name);

                if (feat.Name == FeatConstants.MartialWeaponProficiency)
                {
                    var weaponFamiliarities = allFeats.Where(f => f.Name == FeatConstants.WeaponFamiliarity).SelectMany(f => f.Foci);
                    possibleWeapons = possibleWeapons.Concat(weaponFamiliarities);
                }
            }

            filteredWeapons ??= collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, ItemTypeConstants.Weapon);
            return possibleWeapons.Intersect(filteredWeapons);
        }

        private Weapon GenerateFrom(string weaponName, CharacterClass characterClass, Race race)
        {
            var power = treasureLevelSelector.SelectPowerFrom(characterClass, race);

            var weapon = GenerateWeapon(power, weaponName, race);
            return weapon as Weapon;
        }

        private Item GenerateWeapon(string power, string weaponName, Race race)
        {
            if (power == PowerConstants.Mundane)
            {
                var mundaneWeapon = mundaneWeaponGenerator.Generate(weaponName, race.Size);
                return mundaneWeapon;
            }

            var magicalWeapon = magicalWeaponGenerator.Generate(power, weaponName, race.Size);
            return magicalWeapon;
        }

        public Weapon GenerateOneHandedMeleeFrom(FeatCollections feats, CharacterClass characterClass, Race race)
        {
            var melee = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.Melee);
            var twoHanded = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.TwoHanded);
            var filteredWeapons = melee.Except(twoHanded);

            var weapon = GenerateFiltered(feats, characterClass, race, filteredWeapons);
            return weapon;
        }

        public Weapon GenerateRangedFrom(FeatCollections feats, CharacterClass characterClass, Race race)
        {
            var rangedWeapons = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.Ranged);
            var ammo = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ItemGroups, AttributeConstants.Ammunition);
            var filteredWeapons = rangedWeapons.Except(ammo);

            var weapon = GenerateFiltered(feats, characterClass, race, filteredWeapons);
            return weapon;
        }

        private string GetPreferredWeapon(FeatCollections feats, IEnumerable<string> filteredWeapons)
        {
            var commonWeapons = GetPreferredWeapons(feats.Additional, filteredWeapons);
            var uncommonWeapons = GetPreferredWeapons(feats.Class, filteredWeapons);
            var rareWeapons = GetPreferredWeapons(feats.Racial, filteredWeapons);

            var preferredWeapon = collectionsSelector.SelectRandomFrom(commonWeapons, uncommonWeapons, rareWeapons);
            return preferredWeapon;
        }

        private IEnumerable<string> GetPreferredWeapons(IEnumerable<Feat> feats, IEnumerable<string> filteredWeapons)
        {
            var proficiencyFeats = GetProficiencyFeats(feats, filteredWeapons);
            if (!proficiencyFeats.Any())
                return [];

            var preferredFeat = GetPreferredFeat(feats, filteredWeapons);
            var preferredWeapons = GetPossibleWeapons(preferredFeat, feats, filteredWeapons);

            return preferredWeapons;
        }

        private Feat GetPreferredFeat(IEnumerable<Feat> feats, IEnumerable<string> filteredWeapons)
        {
            var nonProficiencyFeats = GetNonProficiencyFeatsWithWeaponFoci(feats, filteredWeapons);
            var proficiencyFeats = GetProficiencyFeats(feats, filteredWeapons);

            var weightedProficiencyFeats = WeightByProficiency(proficiencyFeats);

            return collectionsSelector.SelectRandomFrom(nonProficiencyFeats, weightedProficiencyFeats);
        }

        private static IEnumerable<Feat> WeightByProficiency(IEnumerable<Feat> proficiencyFeats)
        {
            var martial = proficiencyFeats.Where(f => f.Name == FeatConstants.MartialWeaponProficiency);
            var simple = proficiencyFeats.Where(f => f.Name == FeatConstants.SimpleWeaponProficiency);
            var exotic = proficiencyFeats.Where(f => f.Name == FeatConstants.ExoticWeaponProficiency);

            return martial
                .Concat(martial)
                .Concat(martial)
                .Concat(simple)
                .Concat(simple)
                .Concat(exotic);
        }
    }
}
