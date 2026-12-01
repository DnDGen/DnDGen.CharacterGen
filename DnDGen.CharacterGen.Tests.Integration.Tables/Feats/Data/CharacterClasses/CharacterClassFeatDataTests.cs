using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.CharacterClasses
{
    public abstract class CharacterClassFeatDataTests : CollectionTests
    {
        protected void AssertClassFeatData(string name, string feat, string focusType, int frequencyQuantity, string frequencyQuantityStat, string frequencyTimePeriod, int minimumLevel, int maximumLevel, int power, string sizeRequirement, bool allowFocusOfAll, string requiredFeat = "", string requiredFeatFocus = "")
        {
            var selection = new CharacterClassFeatDataSelection
            {
                Feat = feat,
                FocusType = focusType,
                Frequency = new Frequency { Quantity = frequencyQuantity, TimePeriod = frequencyTimePeriod },
                FrequencyQuantityAbility = frequencyQuantityStat,
                MinimumLevel = minimumLevel,
                MaximumLevel = maximumLevel,
                Power = power,
                SizeRequirement = sizeRequirement,
                AllowFocusOfAll = allowFocusOfAll,
            };

            if (!string.IsNullOrEmpty(requiredFeat))
                selection.RequiredFeats = [new RequiredFeatDataSelection { Feat = requiredFeat, Focus = requiredFeatFocus }];

            AssertCollection(name, DataHelper.Parse(selection));
        }
    }
}
