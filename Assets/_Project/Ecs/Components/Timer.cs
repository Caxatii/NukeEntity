using _Project.Core.ECS.Components;

namespace _Project.Ecs.Components
{
    public abstract class Timer : IEntityComponent
    {
        public float Left;

        protected Timer(float time)
        {
            Left = time;
        }

        public void Dispose() { }
    }
}