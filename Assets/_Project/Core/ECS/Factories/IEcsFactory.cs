using System;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Factories;
using _Project.Core.ECS.Messages;

namespace _Project.Core.ECS
{
    public interface IEcsFactory : IDisposable
    {
        public void ConnectTo(EcsMessagesProcessor messagesProcessor);
        public int Create(IConfig config);
    }

    public interface IEcsFactory<T> : IEcsFactory where T : IConfig
    {
        public int Create(T config);
    }
    
    public abstract class EcsFactoryBase<T> : IEcsFactory<T> where T : IConfig
    {
        protected EcsMessagesProcessor MessagesProcessor;

        public void ConnectTo(EcsMessagesProcessor messagesProcessor) => 
            MessagesProcessor = messagesProcessor;

        public int Create(IConfig config) => 
            Create((T)config);
        
        public abstract int Create(T config);
        
        public virtual void Dispose() { }
    }
}