using System;
using _Project.Core.ECS.Components;

namespace _Project.Core.ECS
{
    public class Entity : IDisposable
    {
        public readonly int Id;
        private readonly EcsWorld _world;

        public Entity(int id, EcsWorld world)
        {
            Id = id;
            _world = world;
        }

        public bool Has<T>() => 
            Has(typeof(T));

        public bool Has(Type type) => 
            _world.HasFrom(Id, type);

        public T Get<T>() where T : IEntityComponent => 
            (T)Get(typeof(T));

        public IEntityComponent Get(Type type) => 
            _world.GetRawPool(type).Get(Id);

        public void Put(IEntityComponent component) => 
            _world.InsertTo(Id, component);

        public void Dispose()
        {
            
        }
    }
}