using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Mappers.Collections;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Feats.Data.Racial
{
    [TestFixture]
    public class CrossRaceFeatDataTests : TableTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Set.Collection.BaseRaceGroups;
            }
        }

        private CollectionMapper collectionsMapper;

        [SetUp]
        public void Setup()
        {
            collectionsMapper = GetNewInstanceOf<CollectionMapper>();
        }

        [Test]
        public void AllBaseRacesHaveFeatData()
        {
            var baseRaceGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups);
            var allBaseRaces = baseRaceGroups[GroupConstants.All];

            var featData = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.RacialFeatData);
            Assert.That(featData.Keys, Is.SupersetOf(allBaseRaces));
        }

        [Test]
        public void AllMetaracesHaveFeatData()
        {
            var metaraceGroups = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups);
            var allMetaraces = metaraceGroups[GroupConstants.All];

            var featData = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.RacialFeatData);
            Assert.That(featData.Keys, Is.SupersetOf(allMetaraces));
        }

        [Test]
        public void AllMetaraceSpeciesHaveFeatData()
        {
            var metaraceSpecies = new[]
            {
                RaceConstants.Metaraces.Species.Black,
                RaceConstants.Metaraces.Species.Blue,
                RaceConstants.Metaraces.Species.Brass,
                RaceConstants.Metaraces.Species.Bronze,
                RaceConstants.Metaraces.Species.Copper,
                RaceConstants.Metaraces.Species.Gold,
                RaceConstants.Metaraces.Species.Green,
                RaceConstants.Metaraces.Species.Red,
                RaceConstants.Metaraces.Species.Silver,
                RaceConstants.Metaraces.Species.White,
            };

            var featData = collectionsMapper.Map(Config.Name, TableNameConstants.Set.Collection.RacialFeatData);
            Assert.That(featData.Keys, Is.SupersetOf(metaraceSpecies));
        }
    }
}
