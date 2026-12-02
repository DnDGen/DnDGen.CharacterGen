using DnDGen.CharacterGen.Tables;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Magics.Spells.Known
{
    public abstract class SpellLevelCollectionTests : CollectionTests
    {
        protected abstract string spellcastingFocus { get; }

        protected override string tableName => TableNameConstants.Set.Collection.SpellLevels;
        protected override string collectionNamePrefix => $"{spellcastingFocus}:";
    }
}
