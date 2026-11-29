using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace Gameson
{
    public static partial class ReflectionUtils
    {
        public static IEnumerable<Type> FindTypes<T>()
        {
            Type targetType = typeof(T);
            return FindTypes(targetType);
        }

        public static IEnumerable<Type> FindTypes(Type targetType)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Where(assembly => !assembly.IsDynamic)
                .SelectMany(assembly => assembly.GetTypes())
                .Where(t => targetType.IsAssignableFrom(t) && t != targetType);
        }

        public static object CreateInstance(Type type, params object[] args)
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            return Activator.CreateInstance(type, flags, default(Binder), args, default(CultureInfo));
        }

        public static PropertyInfo[] GetProperties(object obj, Type valueType)
        {
            BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public |
                                 BindingFlags.SetProperty;
            return obj.GetType()
                .GetProperties(flags)
                .Where(p => p.PropertyType.IsAssignableFrom(valueType))
                .ToArray();
        }
    }
}