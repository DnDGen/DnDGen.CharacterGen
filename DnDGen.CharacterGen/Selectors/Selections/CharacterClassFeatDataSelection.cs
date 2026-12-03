using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class CharacterClassFeatDataSelection : DataSelection<CharacterClassFeatDataSelection>
    {
        public string Feat { get; set; }
        public string FocusType { get; set; }
        public int MinimumLevel { get; set; }
        public int MaximumLevel { get; set; }
        public int Power { get; set; }
        public Frequency Frequency { get; set; }
        public IEnumerable<RequiredFeatDataSelection> RequiredFeats { get; set; }
        public string FrequencyQuantityAbility { get; set; }
        public string SizeRequirement { get; set; }
        public bool AllowFocusOfAll { get; set; }

        public override Func<string[], CharacterClassFeatDataSelection> MapTo => Map;
        public override Func<CharacterClassFeatDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 11;

        public CharacterClassFeatDataSelection()
        {
            Feat = string.Empty;
            FocusType = string.Empty;
            Frequency = new Frequency();
            RequiredFeats = Enumerable.Empty<RequiredFeatDataSelection>();
            FrequencyQuantityAbility = string.Empty;
            SizeRequirement = string.Empty;
        }

        public static CharacterClassFeatDataSelection Map(string[] splitData)
        {
            return new CharacterClassFeatDataSelection
            {
                Feat = splitData[DataIndexConstants.CharacterClassFeatData.FeatNameIndex],
                MinimumLevel = Convert.ToInt32(splitData[DataIndexConstants.CharacterClassFeatData.MinimumLevelRequirementIndex]),
                FocusType = splitData[DataIndexConstants.CharacterClassFeatData.FocusTypeIndex],
                Power = Convert.ToInt32(splitData[DataIndexConstants.CharacterClassFeatData.PowerIndex]),
                Frequency = new Frequency
                {
                    Quantity = Convert.ToInt32(splitData[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityIndex]),
                    TimePeriod = splitData[DataIndexConstants.CharacterClassFeatData.FrequencyTimePeriodIndex],
                },
                MaximumLevel = Convert.ToInt32(splitData[DataIndexConstants.CharacterClassFeatData.MaximumLevelRequirementIndex]),
                FrequencyQuantityAbility = splitData[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityStatIndex],
                SizeRequirement = splitData[DataIndexConstants.CharacterClassFeatData.SizeRequirementIndex],
                AllowFocusOfAll = Convert.ToBoolean(splitData[DataIndexConstants.CharacterClassFeatData.AllowFocusOfAllIndex]),
                RequiredFeats = GetRequiredFeats(splitData[DataIndexConstants.CharacterClassFeatData.RequiredFeatsIndex]),
            };
        }

        private static IEnumerable<RequiredFeatDataSelection> GetRequiredFeats(string requiredFeatsData)
        {
            if (string.IsNullOrEmpty(requiredFeatsData))
                return [];

            return requiredFeatsData
                .Split(RequiredFeatDataSelection.Delimiter)
                .Select(DataHelper.Parse<RequiredFeatDataSelection>)
                .ToArray();
        }

        public static string[] Map(CharacterClassFeatDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CharacterClassFeatData.FeatNameIndex] = selection.Feat;
            data[DataIndexConstants.CharacterClassFeatData.MinimumLevelRequirementIndex] = selection.MinimumLevel.ToString();
            data[DataIndexConstants.CharacterClassFeatData.FocusTypeIndex] = selection.FocusType;
            data[DataIndexConstants.CharacterClassFeatData.PowerIndex] = selection.Power.ToString();
            data[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityIndex] = selection.Frequency.Quantity.ToString();
            data[DataIndexConstants.CharacterClassFeatData.FrequencyTimePeriodIndex] = selection.Frequency.TimePeriod;
            data[DataIndexConstants.CharacterClassFeatData.MaximumLevelRequirementIndex] = selection.MaximumLevel.ToString();
            data[DataIndexConstants.CharacterClassFeatData.FrequencyQuantityStatIndex] = selection.FrequencyQuantityAbility;
            data[DataIndexConstants.CharacterClassFeatData.SizeRequirementIndex] = selection.SizeRequirement;
            data[DataIndexConstants.CharacterClassFeatData.AllowFocusOfAllIndex] = selection.AllowFocusOfAll.ToString();
            data[DataIndexConstants.CharacterClassFeatData.RequiredFeatsIndex] = string.Join(RequiredFeatDataSelection.Delimiter, selection.RequiredFeats.Select(DataHelper.Parse));

            return data;
        }

        public bool RequirementsMet(CharacterClass characterClass, Race race, IEnumerable<Feat> feats)
        {
            if (string.IsNullOrEmpty(SizeRequirement) == false && SizeRequirement != race.Size)
                return false;

            if (MaximumLevel > 0 && characterClass.Level > MaximumLevel)
                return false;

            if (MinimumLevel > characterClass.Level)
                return false;

            foreach (var requirement in RequiredFeats)
            {
                var requirementFeats = feats.Where(f => f.Name == requirement.Feat);

                if (requirementFeats.Any() == false)
                    return false;

                if (requirement.Focus != string.Empty && requirementFeats.Any(f => f.Foci.Contains(requirement.Focus)) == false)
                    return false;
            }

            return true;
        }
    }
}