using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using DnDGen.CharacterGen.Feats;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses.Domains
{
    [TestFixture]
    public class SunFeatDataTests : CharacterClassFeatDataTests
    {
        protected override string tableName
        {
            get { return string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, CharacterClassConstants.Domains.Sun); }
        }

        [Test]
        public override void CollectionNames()
        {
            var names = new[] { FeatConstants.GreaterTurning };
            AssertCollectionNames(names);
        }

        [TestCase(FeatConstants.GreaterTurning,
            FeatConstants.GreaterTurning,
            "Undead",
            1,
            "",
            FeatConstants.Frequencies.Day,
            0,
            0,
            0,
            "", true)]
        public void SunFeatData(string name, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
        {
            AssertClassFeatData(name, feat, focusType, frequencyQuantity, frequencyQuantityStat, frequencyTimePeriod, minimumLevel, maximumLevel, power, sizeRequirement, allowFocusOfAll, requiredFeat, requiredFeatFocus);
        }
    }
}
