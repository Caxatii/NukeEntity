using _Project.Core.ECS.Components;

namespace _Project.Ecs.Components
{
    public interface ITimerComponent : IEntityComponent
    {
        public float Left { get; set; }
    }
}