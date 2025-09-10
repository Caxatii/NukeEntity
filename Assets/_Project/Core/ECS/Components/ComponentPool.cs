using System;

namespace _Project.Core.ECS.Components
{
    public class ComponentPool<T> : IComponentPool where T : class, IEntityComponent
    {
        private T[] _components;

        public ComponentPool(int capacity = 128)
        {
            _components = new T[capacity];
        }

        public void Resize(int newSize)
        {
            Array.Resize(ref _components, newSize);
        }
        
        public bool Has(int id)
        {
            return _components[id] != null;
        }

        IEntityComponent IComponentPool.Get(int id)
        {
            return Get(id);
        }

        public void Add(int id, IEntityComponent component)
        {
            if (component.GetType() != typeof(T))
                throw new ArgumentException($"Component {component} is not {typeof(T)}");
            
            Add(id, (T)component);
        }

        public T Get(int id)
        {
            return _components[id];
        }

        public void Add(int id, T component) => 
            _components[id] = component;

        public void Remove(int id)
        {
            if (Has(id) == false) 
                return;
            
            _components[id].Dispose();
            _components[id] = null;
        }
    }
}