using _Project.Core.ECS.Components;

namespace _Project.Ecs.Components
{
    public struct ShimmerComponent : IEntityComponent
    {
        public float Min;
        public float Max;
        public float Speed;
        public bool IsForward;

        public void Dispose() { }
    }
}