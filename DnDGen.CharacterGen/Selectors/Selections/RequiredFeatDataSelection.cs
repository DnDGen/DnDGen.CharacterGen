using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class RequiredFeatDataSelection : DataSelection<RequiredFeatDataSelection>
    {
        public string Feat { get; set; }
        public string Focus { get; set; }

        public override Func<string[], RequiredFeatDataSelection> MapTo => Map;
        public override Func<RequiredFeatDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 2;
        public override char Separator => '#';
        public static char Delimiter => '|';

        public RequiredFeatDataSelection()
        {
            Feat = string.Empty;
            Focus = string.Empty;
        }

        public static RequiredFeatDataSelection Map(string[] splitData)
        {
            return new RequiredFeatDataSelection
            {
                Feat = splitData[DataIndexConstants.RequiredFeatData.FeatIndex],
                Focus = splitData[DataIndexConstants.RequiredFeatData.FocusIndex],
            };
        }

        public static string[] Map(RequiredFeatDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RequiredFeatData.FeatIndex] = selection.Feat;
            data[DataIndexConstants.RequiredFeatData.FocusIndex] = selection.Focus;

            return data;
        }

        public bool RequirementMet(IEnumerable<Feat> otherFeats)
        {
            var requiredFeats = otherFeats.Where(f => f.Name == Feat);

            if (requiredFeats.Any() == false)
                return false;

            if (string.IsNullOrEmpty(Focus))
                return true;

            return requiredFeats.Any(f => f.Foci.Contains(Focus));
        }
    }
}