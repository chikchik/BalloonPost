using System.Collections.Generic;

namespace Gameson.Modules.Infrastructure.ObjectFactories
{
    public interface IObjectFactory
    {
        T Instantiate<T>();
        T Instantiate<T>(IEnumerable<object> ctorArgs);
    }
}
