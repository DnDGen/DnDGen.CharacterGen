using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Abilities.Selectors
{
    internal class AbilityAdjustmentsSelector : IAbilityAdjustmentsSelector
    {
        private readonly ICollectionTypeAndAmountSelector typeAndAmountSelector;
        private readonly ICollectionSelector collectionsSelector;

        public AbilityAdjustmentsSelector(ICollectionTypeAndAmountSelector typeAndAmountSelector, ICollectionSelector collectionsSelector)
        {
            this.typeAndAmountSelector = typeAndAmountSelector;
            this.collectionsSelector = collectionsSelector;
        }

        public Dictionary<string, int> SelectFor(Race race)
        {
            var adjustments = new Dictionary<string, int>();
            var abilities = collectionsSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.AbilityGroups, GroupConstants.All);

            var agingEffects = GetAdjustments(race.Age.Description);
            var baseRaceAdjustments = GetAdjustments(race.BaseRace);
            var metaraceAdjustments = GetAdjustments(race.Metarace);

            foreach (var ability in abilities)
            {
                adjustments[ability] = baseRaceAdjustments[ability];
                adjustments[ability] += metaraceAdjustments[ability];
                adjustments[ability] += agingEffects[ability];
            }

            return adjustments;
        }

        private Dictionary<string, int> GetAdjustments(string name)
        {
            return typeAndAmountSelector
                .SelectFrom(Config.Name, TableNameConstants.Set.Adjustments.AbilityAdjustments, name)
                .ToDictionary(a => a.Type, a => a.Amount);
        }
    }
}