using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using DnDGen.CharacterGen.Feats;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses.Domains
{
    [TestFixture]
    public class KnowledgeFeatDataTests : CharacterClassFeatDataTests
    {
        protected override string tableName
        {
            get { return string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, CharacterClassConstants.Domains.Knowledge); }
        }

        [Test]
        public override void CollectionNames()
        {
            var names = new[] { FeatConstants.CastSpellBonus };
            AssertCollectionNames(names);
        }

        [TestCase(FeatConstants.CastSpellBonus,
            FeatConstants.CastSpellBonus,
            CharacterClassConstants.Schools.Divination,
            0,
            "",
            "",
            1,
            0,
            0,
            "", true)]
        public void KnowledgeFeatData(string name, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
        {
            AssertClassFeatData(name, feat, focusType, frequencyQuantity, frequencyQuantityStat, frequencyTimePeriod, minimumLevel, maximumLevel, power, sizeRequirement, allowFocusOfAll, requiredFeat, requiredFeatFocus);
        }
    }
}
