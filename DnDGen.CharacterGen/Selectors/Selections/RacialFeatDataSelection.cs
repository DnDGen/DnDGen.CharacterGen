using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class RacialFeatDataSelection : DataSelection<RacialFeatDataSelection>
    {
        public string Feat { get; set; }
        public int MinimumHitDieRequirement { get; set; }
        public int MaximumHitDieRequirement { get; set; }
        public string SizeRequirement { get; set; }
        public Frequency Frequency { get; set; }
        public string FocusType { get; set; }
        public int Power { get; set; }
        public Dictionary<string, int> MinimumAbilities { get; set; }
        public string RandomFociQuantity { get; set; }
        public IEnumerable<RequiredFeatDataSelection> RequiredFeats { get; set; }

        public override Func<string[], RacialFeatDataSelection> MapTo => Map;
        public override Func<RacialFeatDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 12;

        public RacialFeatDataSelection()
        {
            Feat = string.Empty;
            SizeRequirement = string.Empty;
            Frequency = new Frequency();
            FocusType = string.Empty;
            MinimumAbilities = new Dictionary<string, int>();
            RandomFociQuantity = string.Empty;
            RequiredFeats = Enumerable.Empty<RequiredFeatDataSelection>();
        }

        public static RacialFeatDataSelection Map(string[] splitData)
        {
            return new RacialFeatDataSelection
            {
                Feat = splitData[DataIndexConstants.RacialFeatData.FeatNameIndex],
                SizeRequirement = splitData[DataIndexConstants.RacialFeatData.SizeRequirementIndex],
                MinimumHitDieRequirement = Convert.ToInt32(splitData[DataIndexConstants.RacialFeatData.MinimumHitDiceRequirementIndex]),
                Power = Convert.ToInt32(splitData[DataIndexConstants.RacialFeatData.PowerIndex]),
                FocusType = splitData[DataIndexConstants.RacialFeatData.FocusIndex],
                Frequency = new Frequency
                {
                    Quantity = Convert.ToInt32(splitData[DataIndexConstants.RacialFeatData.FrequencyQuantityIndex]),
                    TimePeriod = splitData[DataIndexConstants.RacialFeatData.FrequencyTimePeriodIndex],
                },
                MaximumHitDieRequirement = Convert.ToInt32(splitData[DataIndexConstants.RacialFeatData.MaximumHitDiceRequirementIndex]),
                MinimumAbilities = GetMinimumAbilities(
                    splitData[DataIndexConstants.RacialFeatData.RequiredStatIndex],
                    splitData[DataIndexConstants.RacialFeatData.RequiredStatMinimumValueIndex]),
                RandomFociQuantity = splitData[DataIndexConstants.RacialFeatData.RandomFociQuantity],
                RequiredFeats = GetRequiredFeats(splitData[DataIndexConstants.RacialFeatData.RequiredFeatsIndex]),
            };
        }

        private static Dictionary<string, int> GetMinimumAbilities(string abilitiesData, string valueData)
        {
            if (string.IsNullOrEmpty(abilitiesData))
                return [];

            var value = Convert.ToInt32(valueData);
            return abilitiesData.Split(',').ToDictionary(a => a, a => value);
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

        public static string[] Map(RacialFeatDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RacialFeatData.FeatNameIndex] = selection.Feat;
            data[DataIndexConstants.RacialFeatData.SizeRequirementIndex] = selection.SizeRequirement;
            data[DataIndexConstants.RacialFeatData.MinimumHitDiceRequirementIndex] = selection.MinimumHitDieRequirement.ToString();
            data[DataIndexConstants.RacialFeatData.PowerIndex] = selection.Power.ToString();
            data[DataIndexConstants.RacialFeatData.FocusIndex] = selection.FocusType;
            data[DataIndexConstants.RacialFeatData.FrequencyQuantityIndex] = selection.Frequency.Quantity.ToString();
            data[DataIndexConstants.RacialFeatData.FrequencyTimePeriodIndex] = selection.Frequency.TimePeriod;
            data[DataIndexConstants.RacialFeatData.MaximumHitDiceRequirementIndex] = selection.MaximumHitDieRequirement.ToString();
            data[DataIndexConstants.RacialFeatData.RequiredStatIndex] = string.Join(',', selection.MinimumAbilities.Keys);
            data[DataIndexConstants.RacialFeatData.RequiredStatMinimumValueIndex] = selection.MinimumAbilities.Values.FirstOrDefault().ToString();
            data[DataIndexConstants.RacialFeatData.RandomFociQuantity] = selection.RandomFociQuantity;
            data[DataIndexConstants.RacialFeatData.RequiredFeatsIndex] = string.Join(RequiredFeatDataSelection.Delimiter, selection.RequiredFeats.Select(DataHelper.Parse));

            return data;
        }

        public bool RequirementsMet(Race race, int monsterHitDice, Dictionary<string, Ability> abilities, IEnumerable<Feat> feats)
        {
            if (string.IsNullOrEmpty(SizeRequirement) == false && SizeRequirement != race.Size)
                return false;

            if (MaximumHitDieRequirement > 0 && monsterHitDice > MaximumHitDieRequirement)
                return false;

            if (MinimumAbilityMet(abilities) == false)
                return false;

            foreach (var requirement in RequiredFeats)
            {
                var requirementFeats = feats.Where(f => f.Name == requirement.Feat);

                if (requirementFeats.Any() == false)
                    return false;

                if (requirement.Focus != string.Empty && requirementFeats.Any(f => f.Foci.Contains(requirement.Focus)) == false)
                    return false;
            }

            return monsterHitDice >= MinimumHitDieRequirement;
        }

        private bool MinimumAbilityMet(Dictionary<string, Ability> stats)
        {
            if (MinimumAbilities.Any() == false)
                return true;

            foreach (var stat in MinimumAbilities)
                if (stats[stat.Key].Value >= stat.Value)
                    return true;

            return false;
        }
    }
}