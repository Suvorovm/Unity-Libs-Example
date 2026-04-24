using Auth.Descriptor;
using CGK.Descriptor.Service;
using Game.Module.IoChain;
using VContainer;

namespace Game.Module.Descriptor
{
    public class DescriptorModule : IChainModule
    {
        public void Init(IContainerBuilder builder)
        {
            builder.Register<DescriptorFileLoader>(Lifetime.Singleton);
            builder.Register(CreateDescriptorHolder, Lifetime.Singleton);
        }
        private DescriptorHolder CreateDescriptorHolder(IObjectResolver resolver)
        {
            DescriptorFileLoader descriptorFileLoader = resolver.Resolve<DescriptorFileLoader>();
            DescriptorHolder descriptorHolder = new DescriptorHolder();
            descriptorHolder.Register(descriptorFileLoader.LoadDescriptor<AuthDescriptor>("Config/Auth"));
            return descriptorHolder;
        }
    }
}