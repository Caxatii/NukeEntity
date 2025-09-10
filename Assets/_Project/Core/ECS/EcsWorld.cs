using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _Project.Core.ECS.Components;
using _Project.Core.ECS.Systems;
using UnityEngine;

namespace _Project.Core.ECS
{
    public class EcsWorld
    {
        private int _entityLenght;
        
        private int[] _poolEntity;
        private HashSet<int> _entities;
        private Dictionary<int, int> _sceneLink;
        
        private Dictionary<Type, IComponentPool> _componentPools;
        private Dictionary<object, List<ISystem>> _systems;

        public EcsWorld(int entitiesLenght = 128)
        {
            _entityLenght = entitiesLenght;
            
            _poolEntity = new int[_entityLenght];
            _entities = new HashSet<int>(_entityLenght);
            _sceneLink = new Dictionary<int, int>(_entityLenght);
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
        }
        
        public int Create()
        {
            int newEntity = _entities.FirstFree();
            _entities.Add(newEntity);

            if (newEntity >= _entityLenght)
            {
                _entityLenght *= 2;
                Array.Resize(ref _poolEntity, _entityLenght);
                
                foreach (IComponentPool pool in _componentPools.Values) 
                    pool.Resize(_entityLenght);
            }
            
            return newEntity;
        }

        public void Remove(int id)
        {
            if(_entities.Contains(id) == false)
                return;

            foreach (var componentPool in _componentPools.Values) 
                componentPool.Remove(id);

            int sceneKey = _sceneLink.Keys.FirstOrDefault(k => k == id);
            _sceneLink.Remove(sceneKey);
            
            _entities.Remove(id);
        }
        
        public int GetFromScene(int sceneId)
        {
            return _sceneLink[sceneId];
        }

        public void InsertTo(int id, IEntityComponent component)
        {
            _componentPools[component.GetType()].Add(id, component);
        }

        public void RemoveFrom<T>(int id) where T : class, IEntityComponent
        {
            _componentPools[typeof(T)].Remove(id);
        }

        public bool HasFrom<T>(int id)
        {
            return HasFrom(id, typeof(T));
        }

        public bool HasFrom(int id, Type type)
        {
            return _componentPools[type].Has(id);
        }
        
        public void RemoveFrom(int id, Type type)
        {
            _componentPools[type].Remove(id);
        }
        
        public ComponentPool<T> GetPool<T>() where T : class, IEntityComponent
        {
            return _componentPools[typeof(T)] as ComponentPool<T>;
        }

        public IComponentPool GetRawPool<T>()
        {
            return GetRawPool(typeof(T));
        }

        public IComponentPool GetRawPool(Type type)
        {
            return _componentPools[type];
        }

        public void BindFromScene(int id, int sceneId)
        {
            if (_entities.Contains(id) == false)
                throw new ArgumentException($"Id {id} not registry in world");
            
            _sceneLink.Add(sceneId, id);
        }

        public void BindPool<T>() where T : class, IEntityComponent
        {
            _componentPools.Add(typeof(T), new ComponentPool<T>(_entityLenght));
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

        public void Invoke(object key, float deltaTime)
        {
            if(_systems.ContainsKey(key) == false)
                return;
            
            int index = 0;
            
            foreach (int entityId in _entities) 
                _poolEntity[index++] = entityId;
            
            for (var i = 0; i < _systems[key].Count; i++)
            {
                ISystem system = _systems[key][i];

                for (var j = 0; j < _entities.Count; j++) 
                    system.Update(_poolEntity[j], deltaTime);
            }
        }
        
        public void Init()
        {
            foreach (var systems in _systems.Values)
                foreach (ISystem system in systems) 
                    system.Init(this);
        }
    }
}