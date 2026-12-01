using DnDGen.CharacterGen.Selectors.Selections;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Feats.Selectors
{
    internal interface IFeatsSelector
    {
        IEnumerable<RacialFeatDataSelection> SelectRacial(string race);
        IEnumerable<AdditionalFeatSelection> SelectAdditional();
        IEnumerable<CharacterClassFeatDataSelection> SelectClass(string characterClassName);
    }
}