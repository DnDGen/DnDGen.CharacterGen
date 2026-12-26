using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Selectors;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.RollGen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Combats
{
    internal class HitPointsGenerator : IHitPointsGenerator
    {
        private readonly Dice dice;
        private readonly ICollectionTypeAndAmountSelector typeAndAmountSelector;
        private readonly ICollectionSelector collectionsSelector;

        public HitPointsGenerator(Dice dice, ICollectionTypeAndAmountSelector typeAndAmountSelector, ICollectionSelector collectionsSelector)
        {
            this.dice = dice;
            this.typeAndAmountSelector = typeAndAmountSelector;
            this.collectionsSelector = collectionsSelector;
        }

        public int GenerateWith(CharacterClass characterClass, int constitutionBonus, Race race, IEnumerable<Feat> feats, bool maxFirstHitDie)
        {
            var hitPoints = GetClassHitPoints(characterClass, constitutionBonus, race, maxFirstHitDie);

            var toughness = feats.Where(f => f.Name == FeatConstants.Toughness);
            hitPoints += toughness.Sum(f => f.Power);

            var monsters = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, GroupConstants.Monsters);
            if (monsters.Contains(race.BaseRace) == false)
                return hitPoints;

            var monsterHitPoints = GetAdditionalMonsterHitDice(race, constitutionBonus);
            return hitPoints + monsterHitPoints;
        }

        private int GetClassHitPoints(CharacterClass characterClass, int constitutionBonus, Race race, bool maxFirstHitDie)
        {
            var undead = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, GroupConstants.Undead);
            if (undead.Contains(race.Metarace))
                return GetHitPointsForLevels(characterClass.Level, 12, constitutionBonus, maxFirstHitDie);

            var hitDice = typeAndAmountSelector.SelectOneFrom(Config.Name, TableNameConstants.Set.Adjustments.ClassHitDice, characterClass.Name).Amount;
            return GetHitPointsForLevels(characterClass.Level, hitDice, constitutionBonus, maxFirstHitDie);
        }

        private int GetHitPointsForLevels(int levels, int die, int constitutionBonus, bool maxFirstHitDie)
        {
            if (!maxFirstHitDie)
                return RollHitPoints(levels, die, constitutionBonus);

            var firstLevelHitPoints = Math.Max(die + constitutionBonus, 1);
            if (levels == 1)
                return firstLevelHitPoints;

            var laterHitPoints = RollHitPoints(levels - 1, die, constitutionBonus);
            return firstLevelHitPoints + laterHitPoints;
        }

        private int GetAdditionalMonsterHitDice(Race race, int constitutionBonus)
        {
            var hitDice = typeAndAmountSelector.SelectOneFrom(Config.Name, TableNameConstants.Set.Adjustments.MonsterHitDice, race.BaseRace).Amount;
            if (hitDice == 0)
                return 0;

            if (race.Metarace == RaceConstants.Metaraces.HalfDragon)
                return RollHitPoints(hitDice, 10, constitutionBonus);

            var undead = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, GroupConstants.Undead);
            if (race.BaseRace == RaceConstants.BaseRaces.Mummy || undead.Contains(race.Metarace))
                return RollHitPoints(hitDice, 12, constitutionBonus);

            return RollHitPoints(hitDice, 8, constitutionBonus);
        }

        private int RollHitPoints(int quantity, int die, int constitutionBonus)
        {
            if (constitutionBonus >= 0)
                return dice.Roll(quantity).d(die).Plus(quantity * constitutionBonus).AsSum();

            var rolls = dice.Roll(quantity).d(die).AsIndividualRolls();
            rolls = rolls.Select(r => Math.Max(r + constitutionBonus, 1));

            return rolls.Sum();
        }
    }
}