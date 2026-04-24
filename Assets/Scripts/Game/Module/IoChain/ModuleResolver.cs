using System.Collections.Generic;
using VContainer;

namespace Game.Module.IoChain
{
    public class ModuleResolver
    {
        private readonly List<IChainModule> _chainModules = new List<IChainModule>();
        private readonly IContainerBuilder _containerBuilder;

        public ModuleResolver(IContainerBuilder containerBuilder)
        {
            _containerBuilder = containerBuilder;
        }

        public void AddModule(IChainModule chainModule)
        {
            _chainModules.Add(chainModule);
        }

        public void StartResolve()
        {
            for (var i = 0; i < _chainModules.Count; i++)
            {
                _chainModules[i].Init(_containerBuilder);
            }
        }
    }
}