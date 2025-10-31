using System;
using System.Collections.Generic;
using _Project.Core.ECS.Components;

namespace _Project.Core.ECS
{
    public class Entity : IDisposable
    {
        public readonly int Id;
        public readonly EcsWorld World;

        public event Action Destroyed;

        public readonly IEntityComponent[] Components;
        
        public Entity(int id, EcsWorld world)
        {
            World = world;
            Id = id;

            Components = World.GetAllComponents(id);
        }
        
        public void Dispose()
        {
            World.Remove(Id);
            Destroyed?.Invoke();
        }
    }
}