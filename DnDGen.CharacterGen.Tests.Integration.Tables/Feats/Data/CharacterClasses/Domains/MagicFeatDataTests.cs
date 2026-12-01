using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using DnDGen.CharacterGen.Feats;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses.Domains
{
    [TestFixture]
    public class MagicFeatDataTests : CharacterClassFeatDataTests
    {
        protected override string tableName
        {
            get { return string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, CharacterClassConstants.Domains.Magic); }
        }

        [Test]
        public override void CollectionNames()
        {
            var names = new[] { FeatConstants.UseMagicDeviceAsWizard };
            AssertCollectionNames(names);
        }

        [TestCase(FeatConstants.UseMagicDeviceAsWizard,
            FeatConstants.UseMagicDeviceAsWizard,
            "Use as if a Wizard of half your Cleric level",
            0,
            "",
            "",
            0,
            0,
            0,
            "", true)]
        public void MagicFeatData(string name, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
        {
            AssertClassFeatData(name, feat, focusType, frequencyQuantity, frequencyQuantityStat, frequencyTimePeriod, minimumLevel, maximumLevel, power, sizeRequirement, allowFocusOfAll, requiredFeat, requiredFeatFocus);
        }
    }
}
