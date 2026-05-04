namespace Comharte.Core.Reflection;

public static class AssemblyScanExtensions
{
    private static Func<Type, bool> _nonAbstractClassTypePredicate = t => t.IsClass && !t.IsAbstract;

    public static IEnumerable<Type> GetNonAbstractClassTypes(this IEnumerable<Assembly> assemblies)
        => assemblies.SelectMany(a => a.GetTypes().Where(_nonAbstractClassTypePredicate));

    public static IEnumerable<Type> GetNonAbstractClassTypes(this Assembly assembly)
        => assembly.GetTypes().Where(_nonAbstractClassTypePredicate);

    public static bool ImplementsInterface(this Type type, Type interfaceType)
    {
        if (!interfaceType.IsInterface)
            throw new InternalServiceCriticalException($"The provided type ({interfaceType.FullName}) must be an interface.");
        return type.GetInterfaces().Any(i => i == interfaceType || (i.IsGenericType && i.GetGenericTypeDefinition() == interfaceType));
    }

    public static bool ImplementsInterface<InterfaceType>(this Type type)
        => ImplementsInterface(type, typeof(InterfaceType));

    public static bool ImplementsGenericInterface(this Type type, Type genericInterfaceType)
    {
        if (!genericInterfaceType.IsInterface)
            throw new InternalServiceCriticalException($"The provided type ({genericInterfaceType.FullName}) must be a generic interface definition.");
        return type.GetInterfaces().Any(i => genericInterfaceType.IsGenericTypeDefinition && i.IsGenericType && i.GetGenericTypeDefinition() == genericInterfaceType);
    }

    public static bool ImplementsGenericInterface<GenericInterfaceType>(this Type type)
        => ImplementsGenericInterface(type, typeof(GenericInterfaceType));

    public static IEnumerable<Type> GetTypesWithInterfaceImplementation(this IEnumerable<Assembly> assemblies, Type interfaceType)
        => assemblies.SelectMany(a => a.GetTypes().Where(t => t.ImplementsInterface(interfaceType)));

    public static IEnumerable<Type> GetTypesWithInterfaceImplementation<InterfaceType>(this IEnumerable<Assembly> assemblies)
        => GetTypesWithInterfaceImplementation(assemblies, typeof(InterfaceType));

}