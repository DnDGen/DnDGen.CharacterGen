﻿using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.CharacterGen.Selectors.Selections
{
    internal class RequiredClassDataSelection : DataSelection<RequiredClassDataSelection>
    {
        public string CharacterClass { get; set; }
        public int Level { get; set; }

        public override Func<string[], RequiredClassDataSelection> MapTo => Map;
        public override Func<RequiredClassDataSelection, string[]> MapFrom => Map;

        public override int SectionCount => 2;
        public override char Separator => '#';
        public static char Delimiter => '|';

        public RequiredClassDataSelection()
        {
            CharacterClass = string.Empty;
        }

        public static RequiredClassDataSelection Map(string[] splitData)
        {
            return new RequiredClassDataSelection
            {
                CharacterClass = splitData[DataIndexConstants.RequiredClassData.CharacterClassIndex],
                Level = Convert.ToInt32(splitData[DataIndexConstants.RequiredClassData.LevelIndex]),
            };
        }

        public static string[] Map(RequiredClassDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RequiredClassData.CharacterClassIndex] = selection.CharacterClass;
            data[DataIndexConstants.RequiredClassData.LevelIndex] = selection.Level.ToString();

            return data;
        }
    }
}
