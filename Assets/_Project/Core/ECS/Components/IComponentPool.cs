namespace _Project.Core.ECS.Components
{
    public interface IComponentPool
    {
        public void Resize(int newSize);
        public bool Has(int id);
        public IEntityComponent Get(int id);
        public void Add(int id, IEntityComponent component);
        public void Remove(int id);
    }
}