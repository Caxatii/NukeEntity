using System;

namespace _Project.Core.ECS.Messages.Handlers
{
    public class RemoveMessageHandler : MessageHandlerBase<RemoveMessage>
    {
        public override void Handle(RemoveMessage message)
        {
            World.RemoveFrom(message.Id, message.Type);
        }
    }
}