using System;

namespace _Project.Core.ECS.Factories
{
    public interface IEcsFactory : IDisposable
    {
        public int Create(IConfig config, EcsWorld world);
    }

    public interface IEcsFactory<T> : IEcsFactory where T : IConfig
    {
        public int Create(T config, EcsWorld world);
    }
    
    public abstract class EcsFactoryBase<T> : IEcsFactory<T> where T : IConfig
    {
        protected readonly EntityBuilder Builder = new();
        
        public int Create(IConfig config, EcsWorld world) => 
            Create((T)config, world);
        
        public abstract int Create(T config, EcsWorld world);
        
        public virtual void Dispose() { }
    }
}