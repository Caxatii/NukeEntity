using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public struct LastPositionComponent : IEntityComponent
    {
        public Vector3 Position;
    }
}