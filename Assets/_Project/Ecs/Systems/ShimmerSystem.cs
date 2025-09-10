using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;
using UnityEngine;

namespace _Project.Ecs.Systems
{
    public class ShimmerSystem : ISystem
    {
        private bool _enabled = true;
        
        private EcsFilter _filter;
        
        private EcsPool<ShimmerComponent> _shimmerPool;
        private EcsPool<SpriteRenderComponent> _spritePool;
        
        public void Init(EcsWorld ecs)
        {
            _filter = new EcsFilter();
            
            _shimmerPool = ecs.GetPool<ShimmerComponent>();
            _spritePool = ecs.GetPool<SpriteRenderComponent>();
            
            _filter.
                Inc(_shimmerPool).
                Inc(_spritePool).
                Exc(ecs.GetRawPool<ShimmerTimerComponent>());
        }

        public void Update(int entity, float deltaTime)
        {
            if(_enabled == false || _filter.Fit(entity) == false)
                return;
 
            ref var shimmer = ref _shimmerPool.Get(entity);
            ref var sprite = ref _spritePool.Get(entity);

            Color color = sprite.SpriteRenderer.color;

            float shimmerSpeed = shimmer.Speed * deltaTime;

            if (shimmer.IsForward == false)
                shimmerSpeed = -shimmerSpeed;
            
            color.a += shimmerSpeed;

            UpdateShimmer(color, ref shimmer);
            
            sprite.SpriteRenderer.color = color;
        }

        public void Stop()
        {
            _enabled = false;
        }

        public void Resume()
        {
            _enabled = true;
        }

        private static void UpdateShimmer(Color color, ref ShimmerComponent shimmer)
        {
            if (color.a >= shimmer.Max)
                shimmer.IsForward = false;
            else if (color.a <= shimmer.Min)
                shimmer.IsForward = true;
        }
    }
}