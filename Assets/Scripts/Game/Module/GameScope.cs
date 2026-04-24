using Game.Module.Auth;
using Game.Module.Descriptor;
using Game.Module.IoChain;
using Game.Module.Snapshot;
using Game.Module.Ui;
using Game.Module.WebKit;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Module
{
    public class GameScope : LifetimeScope
    {
        [SerializeField]
        private UiModule _uiModule = null!;

        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);

            var moduleResolver = new ModuleResolver(builder);
            moduleResolver.AddModule(new WebKitModule());
            moduleResolver.AddModule(new AuthModule());
            moduleResolver.AddModule(new DescriptorModule());
            moduleResolver.AddModule(new SnapshotModule());
            moduleResolver.AddModule(_uiModule);
            moduleResolver.StartResolve();

            builder.RegisterEntryPoint<StartGamePoint>();
        }
    }
}