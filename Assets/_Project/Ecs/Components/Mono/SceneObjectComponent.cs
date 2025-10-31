using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components.Mono
{
    public struct SceneObjectComponent : IEntityComponent
    {
        public GameObject SceneObject;
    }
}