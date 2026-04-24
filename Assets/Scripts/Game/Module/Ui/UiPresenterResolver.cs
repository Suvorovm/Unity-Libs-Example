using UiKit.Factory;
using UiKit.Presenter;
using VContainer;

namespace Game.Module.Ui
{
    public class UiPresenterResolver : IUiPresenterFactory
    {
        private readonly IObjectResolver _container;

        public UiPresenterResolver(IObjectResolver container)
        {
            _container = container;
        }

        public T GetPresenter<T>()
            where T : IUiPresenter
        {
            return _container.Resolve<T>();
        }
    }
}