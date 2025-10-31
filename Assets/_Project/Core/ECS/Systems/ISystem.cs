using System;

namespace _Project.Core.ECS.Systems
{
    public interface ISystem : IDisposable
    {
        public void Init(EcsWorld ecs);
        public void Update(int entity, float deltaTime); 
    }
}