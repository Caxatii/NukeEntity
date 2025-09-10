using System;

namespace _Project.Core.ECS.Messages
{
    public struct CreateMessage : IMessage
    {
        public Action<int> Callback;
    }
}