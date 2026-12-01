using DnDGen.CharacterGen.Abilities.Selectors;
using DnDGen.CharacterGen.Feats.Selectors;
using DnDGen.CharacterGen.Items.Selectors;
using DnDGen.CharacterGen.Languages.Selectors;
using DnDGen.CharacterGen.Leaders.Selectors;
using DnDGen.CharacterGen.Selectors;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.Infrastructure.IoC.Modules;
using Ninject.Modules;

namespace DnDGen.CharacterGen.IoC.Modules
{
    internal class SelectorsModule : NinjectModule
    {
        public override void Load()
        {
            Kernel.BindDataSelection<CharacterClassFeatDataSelection>();
            Kernel.BindDataSelection<RacialFeatDataSelection>();
            Kernel.BindDataSelection<AdditionalFeatDataSelection>();
            Kernel.BindDataSelection<SkillDataSelection>();

            Bind<ILanguageCollectionsSelector>().To<LanguageCollectionsSelector>();
            Bind<IAdjustmentsSelector>().To<AdjustmentsSelector>();
            Bind<IAbilityAdjustmentsSelector>().To<AbilityAdjustmentsSelector>();
            Bind<ILeadershipSelector>().To<LeadershipSelector>();
            Bind<IFeatsSelector>().To<FeatsSelector>();
            Bind<ITreasureLevelSelector>().To<TreasureLevelSelector>();
        }
    }
}