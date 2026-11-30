using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class SkillDataSelection : DataSelection<SkillDataSelection>
    {
        public string BaseStatName { get; set; }
        public int RandomFociQuantity { get; set; }
        public string SkillName { get; set; }
        public string Focus { get; set; }

        public override Func<string[], SkillDataSelection> MapTo => Map;
        public override Func<SkillDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 4;

        public SkillDataSelection()
        {
            BaseStatName = string.Empty;
            SkillName = string.Empty;
            Focus = string.Empty;
        }

        public static SkillDataSelection Map(string[] splitData)
        {
            return new SkillDataSelection
            {
                BaseStatName = splitData[DataIndexConstants.SkillSelectionData.BaseStatName],
                SkillName = splitData[DataIndexConstants.SkillSelectionData.SkillName],
                RandomFociQuantity = Convert.ToInt32(splitData[DataIndexConstants.SkillSelectionData.RandomFociQuantity]),
                Focus = splitData[DataIndexConstants.SkillSelectionData.Focus],
            };
        }

        public static string[] Map(SkillDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.SkillSelectionData.BaseStatName] = selection.BaseStatName;
            data[DataIndexConstants.SkillSelectionData.SkillName] = selection.SkillName;
            data[DataIndexConstants.SkillSelectionData.RandomFociQuantity] = selection.RandomFociQuantity.ToString();
            data[DataIndexConstants.SkillSelectionData.Focus] = selection.Focus;

            return data;
        }

        public bool IsEqualTo(Skill skill)
        {
            if (RandomFociQuantity > 0)
                throw new InvalidOperationException("Cannot test equality of a skill selection while random foci quantity is positive");

            return SkillName == skill.Name && Focus == skill.Focus;
        }

        public bool IsEqualTo(SkillDataSelection selection)
        {
            if (RandomFociQuantity > 0 || selection.RandomFociQuantity > 0)
                throw new InvalidOperationException("Cannot test equality of a skill selection while random foci quantity is positive");

            return SkillName == selection.SkillName && Focus == selection.Focus;
        }
    }
}
