using System;

namespace _Project.Core.ECS
{
    public class WorldMaster
    {
        private EcsWorld[] _worlds;

        public WorldMaster(int worldsCapacity = 8)
        {
            _worlds = new EcsWorld[worldsCapacity];
        }
        
        public EcsWorld Create(int entitiesLenght = 128)
        {
            for (var i = 0; i < _worlds.Length; i++)
            {
                if (_worlds[i] == null)
                {
                    // EcsWorld world = new EcsWorld(i, entitiesLenght);
                    // _worlds[i] = world;
                    // return world;
                }
            }

            EcsWorld world = new EcsWorld(entitiesLenght);

            
            return world;
            
            Array.Resize(ref _worlds, _worlds.Length * 2);
            return Create(entitiesLenght);
        }

        public EcsWorld Clone(int fromLayer)
        {
            if (fromLayer >= _worlds.Length)
                throw new ArgumentOutOfRangeException("");
            
            EcsWorld fromWorld = _worlds[fromLayer];
            EcsWorld world = Create();

            // _worlds.
            
            return world;
        }
        
        public void Destroy()
        {
            for (var i = 0; i < _worlds.Length; i++) 
                _worlds[i]?.Destroy();

            _worlds = new EcsWorld[_worlds.Length];
        }

        public void Destroy(int layer)
        {
            _worlds[layer].Destroy();
            _worlds[layer] = null;
        }

        public EcsWorld Get(int layer)
        {
            return _worlds[layer];
        }

        public bool Has(int layer)
        {
            return _worlds.Length > layer && _worlds[layer] != null;
        }

        private int GetFirstFree()
        {
            for (var i = 0; i < _worlds.Length; i++)
                if (_worlds[i] == null)
                    return i;
            
            Array.Resize(ref _worlds, _worlds.Length * 2);
            return GetFirstFree();
        }
    }
}