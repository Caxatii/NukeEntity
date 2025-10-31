using _Project.Core.ECS.Components;

namespace _Project.Core.ECS.Factories
{
    public class EntityBuilder
    {
        private int _id;
        private EcsWorld _world;

        public EntityBuilder Empty(EcsWorld world)
        {
            _id = world.Create();
            _world = world;
            return this;
        }

        public EntityBuilder With<T>(T component) where T : IEntityComponent
        {
            _world.InsertTo(_id, component);
            return this;
        }
        
        public int Result()
        {
            int result = _id;
            _id = 0;
            _world = null;
            return result;
        }
    }
}