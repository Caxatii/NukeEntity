namespace _Project.Ecs.Components
{
    public struct ShimmerTimerComponent : ITimerComponent
    {
        public float Left { get; set; }

        public void Dispose() { }
    }
}