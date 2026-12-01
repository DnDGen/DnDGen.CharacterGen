using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Combats;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using DnDGen.TreasureGen.Items;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class AdditionalFeatDataSelection : DataSelection<AdditionalFeatDataSelection>
    {
        public string Feat { get; set; }
        public Frequency Frequency { get; set; }
        public int Power { get; set; }
        public IEnumerable<RequiredFeatDataSelection> RequiredFeats { get; set; }
        public int RequiredBaseAttack { get; set; }
        public Dictionary<string, int> RequiredAbilities { get; set; }
        public IEnumerable<RequiredSkillDataSelection> RequiredSkills { get; set; }
        public Dictionary<string, int> RequiredCharacterClasses { get; set; }
        public string FocusType { get; set; }
        public bool CanBeTakenMultipleTimes { get; set; }

        public override Func<string[], AdditionalFeatDataSelection> MapTo => Map;
        public override Func<AdditionalFeatDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 16;

        private static readonly Dictionary<string, int> abilityIndices = new()
        {
            [AbilityConstants.Strength] = DataIndexConstants.AdditionalFeatData.StrengthIndex,
            [AbilityConstants.Constitution] = DataIndexConstants.AdditionalFeatData.ConstitutionIndex,
            [AbilityConstants.Dexterity] = DataIndexConstants.AdditionalFeatData.DexterityIndex,
            [AbilityConstants.Intelligence] = DataIndexConstants.AdditionalFeatData.IntelligenceIndex,
            [AbilityConstants.Wisdom] = DataIndexConstants.AdditionalFeatData.WisdomIndex,
            [AbilityConstants.Charisma] = DataIndexConstants.AdditionalFeatData.CharismaIndex,
        };

        public AdditionalFeatDataSelection()
        {
            Feat = string.Empty;
            RequiredFeats = Enumerable.Empty<RequiredFeatDataSelection>();
            RequiredAbilities = new Dictionary<string, int>();
            RequiredSkills = Enumerable.Empty<RequiredSkillDataSelection>();
            RequiredCharacterClasses = new Dictionary<string, int>();
            FocusType = string.Empty;
            Frequency = new Frequency();
        }

        public static AdditionalFeatDataSelection Map(string[] splitData)
        {
            return new AdditionalFeatDataSelection
            {
                RequiredBaseAttack = Convert.ToInt32(splitData[DataIndexConstants.AdditionalFeatData.BaseAttackRequirementIndex]),
                FocusType = splitData[DataIndexConstants.AdditionalFeatData.FocusTypeIndex],
                Power = Convert.ToInt32(splitData[DataIndexConstants.AdditionalFeatData.PowerIndex]),
                Frequency = new Frequency
                {
                    Quantity = Convert.ToInt32(splitData[DataIndexConstants.AdditionalFeatData.FrequencyQuantityIndex]),
                    TimePeriod = splitData[DataIndexConstants.AdditionalFeatData.FrequencyTimePeriodIndex],
                },
                Feat = splitData[DataIndexConstants.AdditionalFeatData.FeatIndex],
                RequiredFeats = ParseList<RequiredFeatDataSelection>(splitData[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex], RequiredFeatDataSelection.Delimiter),
                RequiredSkills = ParseList<RequiredSkillDataSelection>(splitData[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex], RequiredSkillDataSelection.Delimiter),
                RequiredAbilities = abilityIndices
                    .Select(kvp => (Ability: kvp.Key, Value: Convert.ToInt32(splitData[kvp.Value])))
                    .Where(a => a.Value > 0)
                    .ToDictionary(a => a.Ability, a => a.Value),
                RequiredCharacterClasses = ParseList<RequiredClassDataSelection>(splitData[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex], RequiredClassDataSelection.Delimiter)
                    .ToDictionary(c => c.CharacterClass, c => c.Level),
                CanBeTakenMultipleTimes = Convert.ToBoolean(splitData[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex]),
            };
        }

        private static T[] ParseList<T>(string listData, char delimiter)
            where T : DataSelection<T>, new()
        {
            if (string.IsNullOrEmpty(listData))
                return [];

            return listData
                .Split(delimiter)
                .Select(DataHelper.Parse<T>)
                .ToArray();
        }

        public static string[] Map(AdditionalFeatDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AdditionalFeatData.BaseAttackRequirementIndex] = selection.RequiredBaseAttack.ToString();
            data[DataIndexConstants.AdditionalFeatData.FocusTypeIndex] = selection.FocusType;
            data[DataIndexConstants.AdditionalFeatData.PowerIndex] = selection.Power.ToString();
            data[DataIndexConstants.AdditionalFeatData.FrequencyQuantityIndex] = selection.Frequency.Quantity.ToString();
            data[DataIndexConstants.AdditionalFeatData.FrequencyTimePeriodIndex] = selection.Frequency.TimePeriod;
            data[DataIndexConstants.AdditionalFeatData.FeatIndex] = selection.Feat;
            data[DataIndexConstants.AdditionalFeatData.RequiredFeatsIndex] = string.Join(RequiredFeatDataSelection.Delimiter, selection.RequiredFeats.Select(DataHelper.Parse));
            data[DataIndexConstants.AdditionalFeatData.RequiredSkillsIndex] = string.Join(RequiredSkillDataSelection.Delimiter, selection.RequiredSkills.Select(DataHelper.Parse));

            foreach (var ability in abilityIndices)
                data[ability.Value] = selection.RequiredAbilities.GetValueOrDefault(ability.Key).ToString();

            var requiredClasses = selection.RequiredCharacterClasses.Select(kvp => new RequiredClassDataSelection { CharacterClass = kvp.Key, Level = kvp.Value });
            data[DataIndexConstants.AdditionalFeatData.RequiredCharacterClassesIndex] = string.Join(RequiredClassDataSelection.Delimiter, requiredClasses.Select(DataHelper.Parse));
            data[DataIndexConstants.AdditionalFeatData.CanBeTakenMultipleTimesIndex] = selection.CanBeTakenMultipleTimes.ToString();

            return data;
        }

        public bool ImmutableRequirementsMet(BaseAttack baseAttack, Dictionary<string, Ability> abilities, IEnumerable<Skill> skills, CharacterClass characterClass)
        {
            foreach (var stat in RequiredAbilities)
                if (abilities[stat.Key].Value < stat.Value)
                    return false;

            if (RequiredCharacterClasses.Any() && (RequiredCharacterClasses.ContainsKey(characterClass.Name) == false || RequiredCharacterClasses[characterClass.Name] > characterClass.Level))
                return false;

            if (baseAttack.BaseBonus < RequiredBaseAttack)
                return false;

            return !RequiredSkills.Any() || RequiredSkills.Any(s => s.RequirementMet(skills));
        }

        public bool MutableRequirementsMet(IEnumerable<Feat> feats)
        {
            if (FeatSelected(feats) && !CanBeTakenMultipleTimes)
                return false;

            if (!RequiredFeats.Any())
                return true;

            var proficiencyRequirement = RequiredFeats.FirstOrDefault(f => f.Feat == ItemTypeConstants.Weapon + GroupConstants.Proficiency);
            var requirementsWithoutProficiency = RequiredFeats.Except(new[] { proficiencyRequirement });

            return requirementsWithoutProficiency.All(f => f.RequirementMet(feats));
        }

        private bool FeatSelected(IEnumerable<Feat> feats)
        {
            return feats.Any(f => FeatSelected(f));
        }

        private bool FeatSelected(Feat feat)
        {
            return feat.Name == Feat && FocusSelected(feat);
        }

        private bool FocusSelected(Feat feat)
        {
            return string.IsNullOrEmpty(FocusType) || feat.Foci.Contains(FeatConstants.Foci.All);
        }
    }
}