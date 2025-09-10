using System;
using System.Collections.Generic;
using _Project.Core.ECS.Messages;
using _Project.Core.ECS.Messages.Handlers;

namespace _Project.Core.ECS
{
    public class EcsMessagesProcessor
    {
        private EcsWorld _world;

        private Dictionary<Type, IMessageHandler> _handlers;

        public EcsMessagesProcessor(EcsWorld world)
        {
            _world = world;
            _handlers = new Dictionary<Type, IMessageHandler>();
        }
        
        public void Register<T>() where T : IMessageHandler, new()
        {
            T handler = new T();
            handler.ConnectTo(_world);
            _handlers[GenericConverter.AsMessage<T>()] = handler;
        }

        public void Deregister<T>() where T : IMessageHandler
        {
            Type key = GenericConverter.AsMessage<T>();
            _handlers[key].Dispose();
            _handlers.Remove(key);
        }
        
        public void Send<T>(T message) where T : IMessage
        {
            _handlers[typeof(T)].Handle(message);
        }
    }
}