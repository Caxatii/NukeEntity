namespace _Project.Core.ECS.Systems
{
    public interface ISystem
    {
        public void Init(EcsWorld ecs);
        public void Update(int entity, float deltaTime);

        public void Stop();
        public void Resume();
    }
}