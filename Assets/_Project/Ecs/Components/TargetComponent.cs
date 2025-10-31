using System;
using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components
{
    [Serializable]
    public struct TargetComponent : IEntityComponent
    {
        public Transform FollowAt;
        public LayerMask Flags;
        public float Radius;
    }
}