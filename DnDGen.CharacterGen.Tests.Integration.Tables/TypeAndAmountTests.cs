using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class TypeAndAmountTests : CollectionTests
    {
        public void AssertTypeAndAmount(string name, string type, int amount)
        {
            var selection = new TypeAndAmountDataSelection { Type = type, Roll = amount.ToString() };
            AssertCollection(name, DataHelper.Parse(selection));
        }

        public void AssertAdjustment(string name, int adjustment) => AssertTypeAndAmount(name, string.Empty, adjustment);
    }
}
