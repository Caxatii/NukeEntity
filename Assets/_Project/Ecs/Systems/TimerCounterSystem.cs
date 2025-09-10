using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;

namespace _Project.Ecs.Systems
{
    public class TimerCounterSystem : ISystem
    {
        private bool _enabled = true;
        
        private EcsPool<ShimmerTimerComponent> _shimmer;
        
        public void Init(EcsWorld ecs)
        {
            _shimmer = ecs.GetPool<ShimmerTimerComponent>();
        }

        public void Update(int entity, float deltaTime)
        {
            if(_shimmer.Has(entity) == false)
                return;

            ref var timer = ref _shimmer.Get(entity);
            timer.Left -= deltaTime;
            
            if(timer.Left <= 0)
                _shimmer.Remove(entity);
        }

        public void Stop()
        {
            _enabled = false;
        }

        public void Resume()
        {
            _enabled = true;
        }
    }
}