using System.Collections.Generic;

namespace _Project.Core.ECS.Components
{
    public class EcsFilter
    {
        private List<IComponentPool> _includePools;
        private List<IComponentPool> _excludePools;

        public EcsFilter()
        {
            _includePools = new List<IComponentPool>();
            _excludePools = new List<IComponentPool>();
        }

        public EcsFilter Inc(IComponentPool componentPool) => 
            Include(componentPool);
        
        public EcsFilter Exc(IComponentPool componentPool) => 
            Exclude(componentPool);
        
        public EcsFilter Include(IComponentPool componentPool)
        {
            _includePools.Add(componentPool);
            return this;
        }

        public EcsFilter Exclude(IComponentPool componentPool)
        {
            _excludePools.Add(componentPool);
            return this;
        }

        public bool Fit(int id)
        {
            foreach (var includePool in _includePools)
                if (includePool.Has(id) == false)
                    return false;

            foreach (var excludePool in _excludePools)
                if (excludePool.Has(id))
                    return false;

            return true;
        }
    }
}