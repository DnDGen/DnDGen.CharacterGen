using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Tables;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Skills;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses.Schools
{
    [TestFixture]
    public class TransmutationFeatDataTests : CharacterClassFeatDataTests
    {
        protected override string tableName
        {
            get { return string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, CharacterClassConstants.Schools.Transmutation); }
        }

        [Test]
        public override void CollectionNames()
        {
            var names = new[] { FeatConstants.SkillBonus };
            AssertCollectionNames(names);
        }

        [TestCase(FeatConstants.SkillBonus,
            FeatConstants.SkillBonus,
            SkillConstants.Spellcraft + " (Learn Transmutation spells)",
            0,
            "",
            "",
            1,
            0,
            2,
            "", true)]
        public void TransmutationFeatData(string name, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
        {
            AssertClassFeatData(name, feat, focusType, frequencyQuantity, frequencyQuantityStat, frequencyTimePeriod, minimumLevel, maximumLevel, power, sizeRequirement, allowFocusOfAll, requiredFeat, requiredFeatFocus);
        }
    }
}
