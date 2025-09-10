using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public class SceneObjectComponent : IEntityComponent
    {
        public GameObject SceneObject;
        
        public void Dispose()
        {
            Object.Destroy(SceneObject);
        }
    }
}