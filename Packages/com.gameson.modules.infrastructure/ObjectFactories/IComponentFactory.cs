using System.Collections.Generic;
using UnityEngine;

namespace Gameson.Modules.Infrastructure.ObjectFactories
{
    public interface IComponentFactory
    {
        T Instantiate<T>(GameObject target) where T : Component;

        T Instantiate<T>(GameObject target, IEnumerable<object> ctorArgs) where T : Component;
    }
}