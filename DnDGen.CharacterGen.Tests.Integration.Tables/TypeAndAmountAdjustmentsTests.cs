using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class TypeAndAmountAdjustmentsTests : CollectionTests
    {
        public virtual void Adjustment(string name, int adjustment)
        {
            var selection = new TypeAndAmountDataSelection { Type = string.Empty, Roll = adjustment.ToString() };
            AssertCollection(name, DataHelper.Parse(selection));
        }
    }
}
