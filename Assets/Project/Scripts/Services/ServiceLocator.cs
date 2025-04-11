using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Services
{
    public class ServiceLocator
    {
        [SerializeField] bool debug;
        private static ServiceLocator instance;
        public static ServiceLocator Instance => instance ??= new ServiceLocator();

        private readonly Dictionary<Type, object> services = new();

        public void Register<T>(T service)
        {
            var type = typeof(T);
            if (services.ContainsKey(type))
            {
                if (debug) Debug.LogWarning($"Service {type.Name} ist bereits registriert!");
                return;
            }
            services[type] = service;
        }

        public bool HasRegistered<T>()
        {
            return services.ContainsKey(typeof(T));
        }

        public T Get<T>()
        {
            if (services.TryGetValue(typeof(T), out var service))
            {
                return (T)service;
            }
            throw new Exception($"Service {typeof(T).Name} nicht gefunden!");
        }

        public void Unregister<T>()
        {
            services.Remove(typeof(T));
        }
    }
}
