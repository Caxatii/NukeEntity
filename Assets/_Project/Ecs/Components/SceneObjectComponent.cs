using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public struct SceneObjectComponent : IEntityComponent
    {
        public GameObject SceneObject;
        
        public void Dispose()
        {
            Object.Destroy(SceneObject);
        }
    }
}