using _Project.Core.ECS;
using _Project.Core.ECS.Factories;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Configs;
using _Project.Ecs.Tags;
using UnityEngine;

namespace _Project.Ecs.Factories
{
    public class PlayerFactory : EcsFactoryBase<PlayerConfig>
    {
        public override int Create(PlayerConfig config, EcsWorld world)
        {
            GameObject player = Object.Instantiate(config.Prefab);
            player.transform.position = config.Position;

            config.Camera.Follow = player.transform;
            config.Camera.LookAt = player.transform;

            Builder.
                Empty(world).
                With(new ColliderComponent {Component = player.GetComponentInChildren<Collider>()}).
                With(new TransformMoveComponent {Speed = config.MoveSpeed}).
                With(new CinemachineComponent{Component = config.Camera}).
                With(new SceneObjectComponent{SceneObject = player}).
                With(new LastPositionComponent()).
                With(new PlayerTag());
            
            return Builder.Result();
        }
    }
}