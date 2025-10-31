using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Core.Сalculations;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using Unity.VisualScripting;
using UnityEngine;

namespace _Project.Ecs.Systems
{
    public class TargetSearcherSystem : ISystem
    {
        private EcsWorld _world;
        
        private EcsPool<TargetComponent> _targetPool;
        private EcsPool<SceneObjectComponent> _scenePool;
        
        public void Init(EcsWorld ecs)
        {
            _world = ecs;
            
            _targetPool = _world.GetPool<TargetComponent>();
            _scenePool = _world.GetPool<SceneObjectComponent>();
        }

        public void Update(int entity, float deltaTime)
        {
            if(_targetPool.Has(entity) == false)
                return;

            ref var target = ref _targetPool.Get(entity);
            
            if(target.FollowAt != null)
                return;

            ref var self = ref _scenePool.Get(entity);

            Transform closest = null;
            float closestDistance = float.MaxValue;
            
            foreach (int i in _scenePool.Enumerate())
            {
                if(i == entity)
                    continue;

                ref var other = ref _scenePool.Get(i);
                
                if(LayerComparator.Has(target.Flags, other.SceneObject.layer) == false)
                    continue;

                float distance = Vector3.Distance(self.SceneObject.transform.position, other.SceneObject.transform.position);
                
                if(distance > target.Radius || distance > closestDistance)
                    continue;
                
                closestDistance = distance;
                closest = other.SceneObject.transform;
            }

            target.FollowAt = closest;
        }

        public void Dispose() { }
    }
}