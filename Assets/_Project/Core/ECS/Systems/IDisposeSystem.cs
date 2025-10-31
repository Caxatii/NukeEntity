namespace _Project.Core.ECS.Systems
{
    public interface IDisposeSystem
    {
        public void Init(EcsWorld ecs);

        public void Dispose(int entity);
    }
}