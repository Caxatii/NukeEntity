namespace _Project.Core.ECS.Messages.Handlers
{
    public class CreateMessageHandler : MessageHandlerBase<CreateMessage>
    {
        public override void Handle(CreateMessage message)
        {
            message.Callback(World.Create());
        }
    }
}