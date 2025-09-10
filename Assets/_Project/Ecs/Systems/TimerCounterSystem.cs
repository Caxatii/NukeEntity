using _Project.Core.ECS;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using _Project.Ecs.Components;

namespace _Project.Ecs.Systems
{
    public class TimerCounterSystem : ISystem
    {
        private bool _enabled = true;
        
        private ComponentFilter _filter;

        private ComponentPool<ShimmerTimer> _shimmer;
        
        public void Init(EcsWorld ecs)
        {
            _filter = new ComponentFilter();

            _shimmer = ecs.GetPool<ShimmerTimer>();

            _filter.Inc(_shimmer);
        }

        public void Update(int entity, float deltaTime)
        {
            if(_enabled == false || _filter.Fit(entity) == false)
                return;

            var timer = _shimmer.Get(entity);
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