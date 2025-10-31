using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;

namespace _Project.Core.ECS
{
    public class EcsWorld
    {
        public readonly int Layer;
        
        private int _entityLenght;
        
        private int[] _poolEntity;

        private Entity[] _entitiesObjects;
        private HashSet<int> _entities;
        private HashSet<int> _entitiesToDestroy;
        private List<IDisposeSystem> _disposeSystems;
        
        private Dictionary<Type, IComponentPool> _componentPools;
        private Dictionary<object, List<ISystem>> _systems;

        public Action<int> DeletedEntity;
        
        public EcsWorld(int layer, int entitiesLenght = 128)
        {
            Layer = layer;
            _entityLenght = entitiesLenght;
            
            _poolEntity = new int[_entityLenght];
            _entitiesObjects = new Entity[_entityLenght];
            _entities = new HashSet<int>(_entityLenght);
            _entitiesToDestroy = new HashSet<int>(_entityLenght);
            _disposeSystems = new List<IDisposeSystem>();
            _systems = new Dictionary<object, List<ISystem>>(_entityLenght);
            _componentPools = new Dictionary<Type, IComponentPool>(_entityLenght);
        }

        public void Destroy()
        {
            int index = 0;
            
            foreach (int entityId in _entities) 
                _poolEntity[index++] = entityId;

            for (int i = 0; i < _entities.Count; i++) 
                Remove(_poolEntity[i]);

            foreach (List<ISystem> systems in _systems.Values) 
                systems.Clear();
            
            _componentPools.Clear();

            _systems = null;
            _entities = null;
            _disposeSystems = null;
            _componentPools = null;
        }
        
        public int Create()
        {
            int newEntity = _entities.FirstFree();
            _entities.Add(newEntity);

            if (newEntity >= _entityLenght)
            {
                _entityLenght *= 2;
                Array.Resize(ref _poolEntity, _entityLenght);
                Array.Resize(ref _entitiesObjects, _entityLenght);
                
                foreach (IComponentPool pool in _componentPools.Values) 
                    pool.Resize(_entityLenght);
            }
            
            return newEntity;
        }

        public ref Entity GetAsEntity(int id)
        {
            if (_entities.Contains(id) == false)
                throw new Exception($"Entity {id} not registered");

            if(_entitiesObjects[id] == null)
                _entitiesObjects[id] = new Entity(id, this);
            
            return ref _entitiesObjects[id];
        }
        
        public void Remove(int id)
        {
            if(_entities.Contains(id) == false)
                return;

            _entitiesToDestroy.Add(id);
        }

        public void InsertTo<T>(int id, T component) where T : IEntityComponent
        {
            _componentPools[typeof(T)].Add(id, component);
        }

        public IEnumerable<IEntityComponent> Enumerate(int entity)
        {
            foreach (IComponentPool componentPool in _componentPools.Values)
                if (componentPool.Has(entity))
                    yield return componentPool.Get(entity);
        }
        
        public void RemoveFrom<T>(int id) where T : struct, IEntityComponent
        {
            RemoveFrom(id, typeof(T));
        }

        public void RemoveFrom(int id, Type type)
        {
            _componentPools[type].Remove(id);
        }

        public bool HasFrom<T>(int id)
        {
            return HasFrom(id, typeof(T));
        }

        public bool HasFrom(int id, Type type)
        {
            return _componentPools[type].Has(id);
        }

        public EcsPool<T> GetPool<T>() where T : struct, IEntityComponent
        {
            return _componentPools[typeof(T)] as EcsPool<T>;
        }

        public IComponentPool GetRawPool<T>()
        {
            return GetRawPool(typeof(T));
        }

        public IComponentPool GetRawPool(Type type)
        {
            return _componentPools[type];
        }

        public IEntityComponent[] GetAllComponents(int id)
        {
            IEntityComponent[] components = new IEntityComponent[_componentPools.Count];

            int index = 0;
            
            foreach (IComponentPool pool in _componentPools.Values)
            {
                components[index++] = pool.Get(id);
            }

            return components;
        }

        public void BindPool<T>() where T : struct, IEntityComponent
        {
            _componentPools.Add(typeof(T), new EcsPool<T>(_entityLenght));
        }

        public void AddSystem<T>(object key) where T : ISystem, new()
        {
            if(_systems.TryGetValue(key, out var systems))
                if (systems == null)
                    _systems[key] = new List<ISystem>() { new T() };
                else
                    systems.Add(new T());
            else
                _systems.Add(key, new List<ISystem>() { new T() });
        }

        public void AddDispose<T>() where T : IDisposeSystem, new()
        {
            _disposeSystems.Add(new T());
        }

        public void RemoveSystem<T>()
        {
            RemoveSystem(typeof(T));
        }

        public void RemoveSystem(Type type)
        {
            if (TryGetSystem(type, out ISystem system) == false) 
                return;
            
            foreach (List<ISystem> systems in _systems.Values)
                if(systems.Remove(system))
                    return;
        }

        public bool TryGetSystem<T>(out ISystem equalSystem)
        {
            return TryGetSystem(typeof(T), out equalSystem);
        }

        public bool TryGetSystem(Type type, out ISystem equalSystem)
        {
            foreach (List<ISystem> systems in _systems.Values)
                foreach (ISystem system in systems)
                    if (system.GetType() == type)
                    {
                        equalSystem = system;
                        return true;
                    }

            equalSystem = null;
            return false;
        }

        public void Invoke(object key, float deltaTime)
        {
            if(_systems.ContainsKey(key) == false)
                return;
            
            AddEntityToPool();

            for (var i = 0; i < _systems[key].Count; i++)
            {
                ISystem system = _systems[key][i];

                for (var j = 0; j < _entities.Count; j++) 
                    system.Update(_poolEntity[j], deltaTime);
            }
        }

        public void InvokeDispose()
        {
            if(_entitiesToDestroy.Count == 1)
                return;
            
            foreach (int id in _entitiesToDestroy)
            {
                foreach (IDisposeSystem disposeSystem in _disposeSystems) 
                    disposeSystem.Dispose(id);

                foreach (var componentPool in _componentPools.Values) 
                    componentPool.Remove(id);
                
                if (_entitiesObjects[id] != null)
                {
                    _entitiesObjects[id].Dispose();
                    _entitiesObjects[id] = null;
                }

                _entities.Remove(id);
            }
            
            _entitiesToDestroy.Clear();
        }

        public void Init()
        {
            foreach (var systems in _systems.Values)
                foreach (ISystem system in systems) 
                    system.Init(this);

            foreach (IDisposeSystem system in _disposeSystems) 
                system.Init(this);
        }

        public EcsWorld Clone(int layer)
        {
            EcsWorld world = new EcsWorld(layer, _entityLenght);

            foreach (IComponentPool pool in _componentPools.Values)
            {
                var poolClone = Activator.CreateInstance(pool.GetType());
                world._componentPools.Add(poolClone.GetType(), (IComponentPool)poolClone);
            }

            foreach (var keyValuePair in _systems)
            {
                List<ISystem> systemsClone = new List<ISystem>();
                
                foreach (ISystem system in keyValuePair.Value) 
                    systemsClone.Add((ISystem)Activator.CreateInstance(system.GetType()));
                
                world._systems.Add(keyValuePair.Key, systemsClone);
            }
             
            foreach (IDisposeSystem disposeSystem in _disposeSystems) 
                world._disposeSystems.Add((IDisposeSystem)Activator.CreateInstance(disposeSystem.GetType()));
            
            return world;
        }
        
        private void AddEntityToPool()
        {
            int index = 0;
            
            foreach (int entityId in _entities) 
                _poolEntity[index++] = entityId;
        }
    }
}