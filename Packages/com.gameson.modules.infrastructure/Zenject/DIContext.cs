using System;
using Zenject;

namespace Gameson
{
    public class DIContext : IDisposable
    {
        private readonly DiContainer _container;
        private DisposableManager _disposeManager;
        private MonoDestructibleManager _monoDestructibleManager;

        public DiContainer Container => _container;

        public DIContext(DiContainer parentContainer = null)
        {
            _container = parentContainer != null ? parentContainer.CreateSubContainer() : new DiContainer();

            _container.Bind(typeof(MonoDestructibleManager)).ToSelf().AsSingle();
        }

        public DIContext Install<TInstaller>(params object[] extraArgs) where TInstaller : Installer
        {
            _container.Install<TInstaller>(extraArgs);

            return this;
        }

        public void Initialize()
        {
            _container.QueueForInject(this);
            _container.ResolveRoots();

            _disposeManager = _container.Resolve<DisposableManager>();
            _monoDestructibleManager = _container.Resolve<MonoDestructibleManager>();
            _container.Resolve<InitializableManager>().Initialize();
        }

        public void Dispose()
        {
            _disposeManager.Dispose();
            _monoDestructibleManager.Dispose();
        }
    }
}