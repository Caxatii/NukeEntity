using _Project.Core.ECS.Factories;
using UnityEngine;

namespace _Project.Ecs.Components
{
    public struct ShimmerConfig : IConfig
    {
        public string Name;
        public Vector2 Position;
        public Sprite Sprite;
        public ShimmerComponent Component;
    }
}