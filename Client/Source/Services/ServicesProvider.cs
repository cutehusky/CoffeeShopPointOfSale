using System;
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.Services;

public class ServicesProvider
{
    private static Dictionary<Type, object> _instances = new();

    public static object? GetService(Type type)
    {
        return _instances.GetValueOrDefault(type);
    }
    
    public static T? GetService<T>()
    {
        return (T?)GetService(typeof(T));
    }

    public static void AddSingletonService(object instance)
    {
        _instances.TryAdd(instance.GetType(), instance);
    }
    
    public static void AddSingletonService<T>()
    {
        AddSingletonService(typeof(T), typeof(T));
    }
    
    public static void AddSingletonService<TBase>(object instance)
    {
        AddSingletonService(typeof(TBase), instance);
    }
    
    public static void AddSingletonService(Type baseType, object instance)
    {
        if (!baseType.IsInstanceOfType(instance))
            throw new InvalidOperationException($"{instance.GetType()} is not assignable to {baseType.FullName}");
        _instances.TryAdd(baseType, instance);
    }
    
    public static void AddSingletonService<TBase, T>() where T : TBase
    {
        AddSingletonService(typeof(TBase), typeof(T));
    }
    
    public static void AddSingletonService(Type baseType, Type type)
    {
        var instance = Activator.CreateInstance(type);
        if (instance == null)
            throw new InvalidOperationException($"Can't add singleton of type: {type.FullName}");
        _instances.TryAdd(baseType, instance);
    }
}