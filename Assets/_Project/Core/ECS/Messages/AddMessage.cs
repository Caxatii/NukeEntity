using _Project.Core.ECS.Components;

namespace _Project.Core.ECS.Messages
{
    public struct AddMessage : IMessage
    {
        public int Id;
        public IEntityComponent Component;
    }
}