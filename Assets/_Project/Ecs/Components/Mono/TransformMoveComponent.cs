using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components.Mono
{
    public struct TransformMoveComponent : IEntityComponent
    {
        public Vector2 Direction;

        public float Speed;
    }
}