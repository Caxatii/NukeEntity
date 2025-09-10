using System;

namespace _Project.Core.ECS.Messages
{
    public struct RemoveMessage : IMessage
    {
        public int Id;
        public Type Type;
    }
}