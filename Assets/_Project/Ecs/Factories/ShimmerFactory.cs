using _Project.Core.ECS;
using _Project.Core.ECS.Messages;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public class ShimmerFactory : EcsFactoryBase<ShimmerConfig>
    {
        public override int Create(ShimmerConfig config)
        {
            int entity = -1;
            MessagesProcessor.Send(new CreateMessage { Callback = OnCreate});

            void OnCreate(int id)
            {
                entity = id;

                GameObject shimmerObject = new GameObject(config.Name);
                shimmerObject.transform.position = config.Position;
                
                SpriteRenderer spriteRenderer = shimmerObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = config.Sprite;
                
                MessagesProcessor.Send(new AddMessage { Id = id, Component = config.Component } );
                MessagesProcessor.Send(new AddMessage { Id = id, Component = new SpriteRenderComponent(spriteRenderer) } );
                MessagesProcessor.Send(new AddMessage { Id = id, Component = new SceneObjectComponent {SceneObject = shimmerObject} });
                MessagesProcessor.Send(new SceneLinkMessage { Id = id, SceneId = spriteRenderer.GetInstanceID() } );
            }
            
            return entity;
        }
    }
}