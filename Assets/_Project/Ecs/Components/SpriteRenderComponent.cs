using _Project.Core.ECS.Components;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public struct SpriteRenderComponent : IEntityComponent
    {
        public SpriteRenderComponent(SpriteRenderer spriteRenderer)
        {
            SpriteRenderer = spriteRenderer;
        }
        
        public SpriteRenderer SpriteRenderer { get; private set; }

        public void Dispose()
        {
            SpriteRenderer = null;
        }
    }
}