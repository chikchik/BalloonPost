using Zenject;

namespace Gameson
{
    public static class DIExtensions
    {
        public static T QueueForInject<T>(this DiContainer container, T instance)
        {
            container.QueueForInject(instance);
            return instance;
        }
    }
}