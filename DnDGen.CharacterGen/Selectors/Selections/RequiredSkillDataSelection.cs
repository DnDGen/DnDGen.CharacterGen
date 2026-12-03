using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class RequiredSkillDataSelection : DataSelection<RequiredSkillDataSelection>
    {
        public string Skill { get; set; }
        public string Focus { get; set; }
        public int Ranks { get; set; }

        public override Func<string[], RequiredSkillDataSelection> MapTo => Map;
        public override Func<RequiredSkillDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 3;
        public override char Separator => '#';
        public static char Delimiter => '|';

        public RequiredSkillDataSelection()
        {
            Skill = string.Empty;
            Focus = string.Empty;
        }

        public static RequiredSkillDataSelection Map(string[] splitData)
        {
            return new RequiredSkillDataSelection
            {
                Skill = splitData[DataIndexConstants.RequiredSkillData.SkillIndex],
                Focus = splitData[DataIndexConstants.RequiredSkillData.FocusIndex],
                Ranks = Convert.ToInt32(splitData[DataIndexConstants.RequiredSkillData.RanksIndex]),
            };
        }

        public static string[] Map(RequiredSkillDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RequiredSkillData.SkillIndex] = selection.Skill;
            data[DataIndexConstants.RequiredSkillData.FocusIndex] = selection.Focus;
            data[DataIndexConstants.RequiredSkillData.RanksIndex] = selection.Ranks.ToString();

            return data;
        }

        public bool RequirementMet(IEnumerable<Skill> otherSkills)
        {
            var requiredSkill = otherSkills.FirstOrDefault(s => s.Name == Skill && s.Focus == Focus);

            if (requiredSkill == null)
                return false;

            return requiredSkill.EffectiveRanks >= Ranks;
        }
    }
}
