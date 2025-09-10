using System.Collections.Generic;

namespace _Project.Core.ECS.Components
{
    public class ComponentFilter
    {
        private List<IComponentPool> _includePools;
        private List<IComponentPool> _excludePools;

        public ComponentFilter()
        {
            _includePools = new List<IComponentPool>();
            _excludePools = new List<IComponentPool>();
        }

        public ComponentFilter Inc(IComponentPool componentPool) => 
            Include(componentPool);
        
        public ComponentFilter Exc(IComponentPool componentPool) => 
            Exclude(componentPool);
        
        public ComponentFilter Include(IComponentPool componentPool)
        {
            _includePools.Add(componentPool);
            return this;
        }

        public ComponentFilter Exclude(IComponentPool componentPool)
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