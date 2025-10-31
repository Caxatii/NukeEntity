using _Project.Core.ECS.Factories;
using _Project.Ecs.Components;
using UnityEngine;

namespace _Project.Ecs.Configs
{
    public struct ShimmerConfig : IConfig
    {
        public string Name;
        public Vector2 Position;
        public Sprite Sprite;
        public ShimmerComponent Component;
    }
}