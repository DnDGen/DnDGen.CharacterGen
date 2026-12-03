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

        public static TypeAndAmountDataSelection Build(string type, int amount)
        {
            var selection = Build(amount);
            selection.Type = type;
            return selection;
        }

        public static IEnumerable<TypeAndAmountDataSelection> BuildTypes(Dictionary<string, int> typesAndAmounts)
        {
            return typesAndAmounts.Select(kvp => Build(kvp.Key, kvp.Value)).ToArray();
        }

        public static Dictionary<string, IEnumerable<TypeAndAmountDataSelection>> Build(Dictionary<string, int> amounts)
        {
            return amounts.ToDictionary(kvp => kvp.Key, kvp => (IEnumerable<TypeAndAmountDataSelection>)[Build(kvp.Value)]);
        }
    }
}
