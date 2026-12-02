using DnDGen.Infrastructure.Models;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit
{
    internal static class TypesAndAmounts
    {
        public static TypeAndAmountDataSelection Build(int amount)
        {
            return new TypeAndAmountDataSelection
            {
                Type = string.Empty,
                Roll = amount.ToString(),
                AmountAsDouble = amount,
            };
        }

        public static Dictionary<string, IEnumerable<TypeAndAmountDataSelection>> Build(Dictionary<string, int> amounts)
        {
            return amounts.ToDictionary(kvp => kvp.Key, kvp => (IEnumerable<TypeAndAmountDataSelection>)[Build(kvp.Value)]);
        }
    }
}
