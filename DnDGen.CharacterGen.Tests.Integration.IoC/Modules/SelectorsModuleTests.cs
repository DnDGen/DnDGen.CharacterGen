using DnDGen.CharacterGen.Abilities.Selectors;
using DnDGen.CharacterGen.Feats.Selectors;
using DnDGen.CharacterGen.Items.Selectors;
using DnDGen.CharacterGen.Languages.Selectors;
using DnDGen.CharacterGen.Leaders.Selectors;
using DnDGen.CharacterGen.Selectors;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Collections;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.IoC.Modules
{
    [TestFixture]
    public class SelectorsModuleTests : IoCTests
    {
        [Test]
        public void LanguageSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<ILanguageCollectionsSelector>();
        }

        [Test]
        public void LevelAdjustmentsSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<IAdjustmentsSelector>();
        }

        [Test]
        public void StatAdjustmentsSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<IAbilityAdjustmentsSelector>();
        }

        [Test]
        public void SkillSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<ICollectionDataSelector<SkillDataSelection>>();
        }

        [Test]
        public void ClassFeatDataSelectorIsNotGeneratedAsSingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<CharacterClassFeatDataSelection>>();
        }

        [Test]
        public void RacialFeatDataSelectorIsNotGeneratedAsSingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<RacialFeatDataSelection>>();
        }

        [Test]
        public void AdditionalFeatDataSelectorIsNotGeneratedAsSingleton()
        {
            AssertNotSingleton<ICollectionDataSelector<AdditionalFeatDataSelection>>();
        }

        [Test]
        public void FeatsSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<IFeatsSelector>();
        }

        [Test]
        public void LeadershipSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<ILeadershipSelector>();
        }

        [Test]
        public void TreasureLevelSelectorsAreNotGeneratedAsSingletons()
        {
            AssertNotSingleton<ITreasureLevelSelector>();
        }
    }
}