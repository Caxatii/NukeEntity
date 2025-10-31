using _Project.Core.ECS;
using _Project.Core.ECS.Factories;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Configs;
using UnityEngine;

namespace _Project.Ecs.Factories
{
    public class ShimmerFactory : EcsFactoryBase<ShimmerConfig>
    {
        public override int Create(ShimmerConfig config, EcsWorld world)
        {
            int entity = world.Create();
            
            GameObject shimmerObject = new GameObject(config.Name);
            shimmerObject.transform.position = config.Position;
            
            SpriteRenderer spriteRenderer = shimmerObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = config.Sprite;
            
            world.InsertTo(entity, config.Component);    
            world.InsertTo(entity, new SpriteRenderComponent {Component = spriteRenderer});    
            world.InsertTo(entity, new SceneObjectComponent {SceneObject = shimmerObject});
            
            return entity;
        }
    }
}