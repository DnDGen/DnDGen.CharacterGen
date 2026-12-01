using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.Racial
{
    public abstract class RacialFeatDataTests : CollectionTests
    {
        protected void AssertRacialFeatData(
            string name,
            string feat,
            string focus,
            int frequencyQuantity,
            string frequencyTimePeriod,
            int minimumHitDiceRequirement,
            string sizeRequirement,
            int power,
            int maximumHitDiceRequirement,
            int requiredStatMinimumValue,
            string[] minimumAbilities = null,
            string randomFociQuantity = "",
            string requiredFeat = "",
            string requiredFeatFocus = "")
        {
            var selection = new RacialFeatDataSelection
            {
                Feat = feat,
                FocusType = focus,
                Frequency = new Frequency { Quantity = frequencyQuantity, TimePeriod = frequencyTimePeriod },
                MinimumHitDieRequirement = minimumHitDiceRequirement,
                SizeRequirement = sizeRequirement,
                Power = power,
                MaximumHitDieRequirement = maximumHitDiceRequirement,
                MinimumAbilities = (minimumAbilities ?? []).ToDictionary(a => a, a => requiredStatMinimumValue),
                RandomFociQuantity = randomFociQuantity,
            };

            if (!string.IsNullOrEmpty(requiredFeat))
                selection.RequiredFeats = [new RequiredFeatDataSelection { Feat = requiredFeat, Focus = requiredFeatFocus }];

            AssertCollection(name, DataHelper.Parse(selection));
        }
    }
}
