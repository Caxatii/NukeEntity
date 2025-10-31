using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using UnityEngine;

namespace _Project.Ecs.Systems
{
    public class TransformMoveSystem : ISystem
    {
        private EcsFilter _filter;

        private EcsPool<TransformMoveComponent> _movePool;
        private EcsPool<SceneObjectComponent> _objectPool;
        
        public void Init(EcsWorld ecs)
        {
            _filter = new EcsFilter();

            _movePool = ecs.GetPool<TransformMoveComponent>();
            _objectPool = ecs.GetPool<SceneObjectComponent>();

            _filter.
                Inc(_movePool).
                Inc(_objectPool);
        }

        public void Update(int entity, float deltaTime)
        {
            if(_filter.Fit(entity) == false)
                return;

            ref var @object = ref _objectPool.Get(entity);
            ref var move = ref _movePool.Get(entity);

            @object.SceneObject.transform.position += (Vector3)move.Direction * (move.Speed * deltaTime);
        }

        public void Dispose() { }
    }
}