namespace _Project.Core.ECS.Messages.Handlers
{
    public class AddMessageHandler : MessageHandlerBase<AddMessage>
    {
        public override void Handle(AddMessage message)
        {
            World.InsertTo(message.Id, message.Component);
        }
    }
}