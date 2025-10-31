using _Project.Core.ECS.Components;

namespace _Project.Ecs.Components.Mono
{
    public interface IMonoComponent<T> : IEntityComponent
    {
        public T Component { get; set; }
    }
}