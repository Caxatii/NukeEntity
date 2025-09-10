using _Project.Core.ECS;
using _Project.Core.ECS.Messages;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public class PlayerFactory : EcsFactoryBase<PlayerConfig>
    {
        public override int Create(PlayerConfig config)
        {
            int entity = -1;
            MessagesProcessor.Send(new CreateMessage {Callback = OnCreated});
            
            void OnCreated(int id)
            {
                entity = id;

                GameObject player = Object.Instantiate(config.Prefab);
                player.transform.position = config.Position;
                
                MessagesProcessor.Send(new AddMessage(entity, new PlayerTag()) );
                MessagesProcessor.Send(new AddMessage(entity, new TransformMoveComponent {Speed = config.MoveSpeed}));
                MessagesProcessor.Send(new AddMessage(entity, new SceneObjectComponent{SceneObject = player}));
            }

            return entity;
        }
    }
}