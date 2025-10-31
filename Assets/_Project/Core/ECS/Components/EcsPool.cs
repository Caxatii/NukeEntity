using System;
using System.Collections.Generic;

namespace _Project.Core.ECS.Components
{
    public class EcsPool<T> : IComponentPool where T : struct, IEntityComponent
    {
        private bool[] _cash;
        private T[] _components;

        public EcsPool(int capacity = 128)
        {
            _components = new T[capacity];
            _cash = new bool[capacity];
        }

        public void Resize(int newSize)
        {
            Array.Resize(ref _components, newSize);
            Array.Resize(ref _cash, newSize);
        }
        
        public bool Has(int id)
        {
            return _cash[id];
        }

        IEntityComponent IComponentPool.Get(int id)
        {
            return Get(id);
        }

        public ref T Get(int id)
        {
            return ref _components[id];
        }

        public IEnumerable<int> Enumerate()
        {
            for (var i = 0; i < _cash.Length; i++)
                if (_cash[i])
                    yield return i;
        }

        public void Add(int id, IEntityComponent component)
        {
            if (component.GetType() != typeof(T))
                throw new ArgumentException($"Component {component} is not {typeof(T)}");
            
            Add(id, (T)component);
        }

        public void Add(int id, T component)
        {
            _cash[id] = true;
            _components[id] = component;
        }

        public void Remove(int id)
        {
            if (Has(id) == false) 
                return;
            
            _components[id] = default;
            _cash[id] = false;
        }
    }
}