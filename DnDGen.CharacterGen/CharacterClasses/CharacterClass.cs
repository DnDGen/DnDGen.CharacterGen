using System.Collections.Generic;

namespace DnDGen.CharacterGen.CharacterClasses
{
    public class CharacterClass
    {
        public int Level { get; set; }
        public int LevelAdjustment { get; set; }
        public int RacialHitDice { get; set; }
        public bool IsNPC { get; set; }
        public int ExperiencePoints { get; set; }
        public string Name { get; set; }
        public IEnumerable<string> SpecialistFields { get; set; }
        public IEnumerable<string> ProhibitedFields { get; set; }

        public double EffectiveLevel => Level + LevelAdjustment + RacialHitDice;

        public int NextLevelExperiencePoints => GetMinimumExperiencePoints((int)EffectiveLevel + 1);

        public string Summary => $"Level {Level} {Name}";

        public CharacterClass()
        {
            Name = string.Empty;
            SpecialistFields = [];
            ProhibitedFields = [];
        }

        public override string ToString() => Summary;

        /// <summary>The experience points at which an effective character level is gained</summary>
        public static int GetMinimumExperiencePoints(int effectiveLevel)
        {
            //INFO: 1,000 times the sum of the numbers from 1 to one below the level
            return 1000 * (effectiveLevel * (effectiveLevel - 1) / 2);
        }
    }
}