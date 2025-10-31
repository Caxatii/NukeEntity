using UnityEngine;

namespace _Project.Ecs.Components.Mono
{
    public struct SpriteRenderComponent : IMonoComponent<SpriteRenderer>
    {
        public SpriteRenderer Component { get; set; }
    }
}