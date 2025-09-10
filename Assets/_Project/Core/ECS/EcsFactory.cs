using System;
using System.Collections.Generic;
using _Project.Core.ECS.Factories;

namespace _Project.Core.ECS
{
    public class EcsFactory
    {
        private EcsMessagesProcessor _messagesProcessor;
        
        private Dictionary<Type, IEcsFactory> _factories;

        public EcsFactory(EcsMessagesProcessor messagesProcessor)
        {
            _messagesProcessor = messagesProcessor;
            _factories = new Dictionary<Type, IEcsFactory>();
        }

        public void Register<T>() where T : IEcsFactory, new()
        {
            T factory = new T();
            factory.ConnectTo(_messagesProcessor);
            Type asFactory = GenericConverter.AsFactory<T>();
            _factories[asFactory] = factory;
        }

        public void Deregister<T>() where T : IEcsFactory
        {
            Type key = GenericConverter.AsFactory<T>();
            _factories[key].Dispose();
            _factories[key] = null;
        }

        public int Create<T>(T config) where T : IConfig
        {
            return _factories[typeof(T)].Create(config);
        }
    }
}