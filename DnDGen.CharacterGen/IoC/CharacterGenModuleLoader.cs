using DnDGen.CharacterGen.IoC.Modules;
using DnDGen.Infrastructure.IoC;
using DnDGen.RollGen.IoC;
using DnDGen.TreasureGen.IoC;
using Ninject;
using System.Linq;

namespace DnDGen.CharacterGen.IoC
{
    public class CharacterGenModuleLoader
    {
        public static void LoadModules(IKernel kernel)
        {
            //Dependencies
            var rollGenLoader = new RollGenModuleLoader();
            rollGenLoader.LoadModules(kernel);

            InfrastructureModuleLoader.LoadModules(kernel);
            TreasureGenModuleLoader.LoadModules(kernel);

            //CharacterGen
            var modules = kernel.GetModules();

            if (!modules.Any(m => m is GeneratorsModule))
                kernel.Load<GeneratorsModule>();

            if (!modules.Any(m => m is SelectorsModule))
                kernel.Load<SelectorsModule>();
        }
    }
}