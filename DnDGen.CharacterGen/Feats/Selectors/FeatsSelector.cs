﻿using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Feats.Selectors
{
    internal class FeatsSelector : IFeatsSelector
    {
        private readonly ICollectionDataSelector<CharacterClassFeatDataSelection> classFeatDataSelector;
        private readonly ICollectionDataSelector<RacialFeatDataSelection> racialFeatDataSelector;
        private readonly ICollectionDataSelector<AdditionalFeatDataSelection> additionalFeatDataSelector;

        public FeatsSelector(
            ICollectionDataSelector<CharacterClassFeatDataSelection> classFeatDataSelector,
            ICollectionDataSelector<RacialFeatDataSelection> racialFeatDataSelector,
            ICollectionDataSelector<AdditionalFeatDataSelection> additionalFeatDataSelector)
        {
            this.classFeatDataSelector = classFeatDataSelector;
            this.racialFeatDataSelector = racialFeatDataSelector;
            this.additionalFeatDataSelector = additionalFeatDataSelector;
        }

        public IEnumerable<RacialFeatDataSelection> SelectRacial(string race)
        {
            var tableName = string.Format(TableNameConstants.Formattable.Collection.RACEFeatData, race);
            var racialFeatData = racialFeatDataSelector.SelectAllFrom(Config.Name, tableName);

            return racialFeatData.SelectMany(kvp => kvp.Value);
        }

        public IEnumerable<AdditionalFeatDataSelection> SelectAdditional()
        {
            return additionalFeatDataSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.AdditionalFeatData, GroupConstants.All);
        }

        public IEnumerable<CharacterClassFeatDataSelection> SelectClass(string characterClassName)
        {
            var tableName = string.Format(TableNameConstants.Formattable.Collection.CLASSFeatData, characterClassName);
            var classFeatData = classFeatDataSelector.SelectAllFrom(Config.Name, tableName);

            return classFeatData.SelectMany(kvp => kvp.Value);
        }
    }
}
