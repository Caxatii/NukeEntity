using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Tags;
using UnityEngine;

namespace _Project.Ecs.Systems
{
    public class PlayerInputReaderSystem : ISystem
    {
        private const string Horizontal = nameof(Horizontal);
        private const string Vertical = nameof(Vertical);
        
        private EcsFilter _filter;

        private EcsPool<TransformMoveComponent> _movePool;
        
        public void Init(EcsWorld ecs)
        {
            _filter = new EcsFilter();
            
            _movePool = ecs.GetPool<TransformMoveComponent>();

            _filter.
                Inc(_movePool).
                Inc(ecs.GetRawPool(typeof(PlayerTag)));
        }

        public void Update(int entity, float deltaTime)
        {
            if(_filter.Fit(entity) == false)
                return;

            ref var move = ref _movePool.Get(entity);

            move.Direction = ReadInput();
        }

        private Vector2 ReadInput()
        {
            float x = Input.GetAxisRaw(Horizontal);
            float y = Input.GetAxisRaw(Vertical);

            return new Vector2(x, y);
        }

        public void Dispose() { }
    }
}