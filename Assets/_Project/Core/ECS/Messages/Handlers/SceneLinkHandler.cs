namespace _Project.Core.ECS.Messages.Handlers
{
    public class SceneLinkHandler : MessageHandlerBase<SceneLinkMessage>
    {
        public override void Handle(SceneLinkMessage message)
        {
            World.BindFromScene(message.Id, message.SceneId);
        }
    }
}