using _Project.Core.ECS;
using _Project.Core.ECS.Factories;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Configs;
using UnityEngine;

namespace _Project.Ecs.Factories
{
    public class EnemyFactory : EcsFactoryBase<EnemyConfig>
    {
        public override int Create(EnemyConfig config, EcsWorld world)
        {
            GameObject player = Object.Instantiate(config.Prefab);
            player.transform.position = config.Position;
            
            Builder.
                Empty(world).
                With(new TransformMoveComponent {Speed = config.MoveSpeed}).
                With(new LastPositionComponent()).
                With(config.Target).
                With(new SceneObjectComponent{SceneObject = player});
            
            return Builder.Result();
        }
    }
}