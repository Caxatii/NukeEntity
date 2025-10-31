using UnityEngine;

namespace _Project.Ecs.Components.Mono
{
    public struct ColliderComponent : IMonoComponent<Collider>
    {
        public Collider Component { get; set; }
    }
}