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
        
        private ComponentFilter _filter;
        
        private ComponentPool<ShimmerComponent> _shimmerPool;
        private ComponentPool<SpriteRenderComponent> _spritePool;
        
        public void Init(EcsWorld ecs)
        {
            _filter = new ComponentFilter();
            
            _shimmerPool = ecs.GetPool<ShimmerComponent>();
            _spritePool = ecs.GetPool<SpriteRenderComponent>();
            
            _filter.
                Inc(_shimmerPool).
                Inc(_spritePool).
                Exc(ecs.GetRawPool<ShimmerTimer>());
        }

        public void Update(int entity, float deltaTime)
        {
            if(_enabled == false || _filter.Fit(entity) == false)
                return;
 
            var shimmer = _shimmerPool.Get(entity);
            var sprite = _spritePool.Get(entity);

            Color color = sprite.SpriteRenderer.color;

            float shimmerSpeed = shimmer.Speed * deltaTime;

            if (shimmer.IsForward == false)
                shimmerSpeed = -shimmerSpeed;
            
            color.a += shimmerSpeed;

            UpdateShimmer(color, shimmer);
            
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

        private static void UpdateShimmer(Color color, ShimmerComponent shimmer)
        {
            if (color.a >= shimmer.Max)
                shimmer.IsForward = false;
            else if (color.a <= shimmer.Min)
                shimmer.IsForward = true;
        }
    }
}