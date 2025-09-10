using System;

namespace _Project.Core.ECS.Messages.Handlers
{
    public interface IMessageHandler : IDisposable
    {
        public void ConnectTo(EcsWorld ecs);

        public void Handle(IMessage message);
    }

    public interface IMessageHandler<T> : IMessageHandler where T : IMessage
    {
        public void Handle(T message);
    }

    public abstract class MessageHandlerBase<T> : IMessageHandler<T> where T : IMessage
    {
        protected EcsWorld World;

        public void ConnectTo(EcsWorld ecs)
        {
            World = ecs;
        }

        public void Handle(IMessage message) => 
            Handle((T)message);
        
        public abstract void Handle(T message);

        public virtual void Dispose() { }
    }
}