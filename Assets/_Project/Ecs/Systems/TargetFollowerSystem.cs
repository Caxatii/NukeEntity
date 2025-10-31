using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using Unity.VisualScripting;
using UnityEngine;

namespace _Project.Ecs.Systems
{
    public class TargetFollowerSystem : ISystem
    {
        private EcsFilter _filter;

        private EcsPool<TargetComponent> _targetPool;
        private EcsPool<TransformMoveComponent> _movePool;
        private EcsPool<SceneObjectComponent> _scenePool;
        
        public void Init(EcsWorld ecs)
        {
            _targetPool = ecs.GetPool<TargetComponent>();
            _movePool = ecs.GetPool<TransformMoveComponent>();
            _scenePool = ecs.GetPool<SceneObjectComponent>();

            _filter = new EcsFilter();
            
            _filter
                .Inc(_targetPool)
                .Inc(_movePool)
                .Inc(_scenePool);
        }

        public void Update(int entity, float deltaTime)
        {
            if(_filter.Fit(entity) == false)
                return;

            ref var target = ref _targetPool.Get(entity);
            
            if(target.FollowAt == null)
                return;
            
            ref var move = ref _movePool.Get(entity);
            ref var scene = ref _scenePool.Get(entity);

            move.Direction = target.FollowAt.position - scene.SceneObject.transform.position;
            move.Direction.Normalize();
        }

        public void Dispose() { }
    }
}