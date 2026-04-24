using CGK.Dispatcher.Service;
using CGK.Snapshot.Factory;
using CGK.Snapshot.Service;
using Game.Module.IoChain;
using VContainer;

namespace Game.Module.Snapshot
{
    public class SnapshotModule : IChainModule
    {
        private const string FILE_SAVED = "authTestServer";
        public void Init(IContainerBuilder builder)
        {
            builder.Register<GameSnapshotFactory>(Lifetime.Singleton).As<SnapshotFactoryAbstraction>();
            builder.Register<EventDispatcher>(Lifetime.Singleton);
            builder.Register<SnapshotService<GameSnapshot>>(resolver =>
            {
                SnapshotFactoryAbstraction snapshotFactory = resolver.Resolve<SnapshotFactoryAbstraction>();
                EventDispatcher eventDispatcher = resolver.Resolve<EventDispatcher>();
                return new SnapshotService<GameSnapshot>(snapshotFactory, eventDispatcher, FILE_SAVED);
            }, Lifetime.Singleton);
        }
    }
}