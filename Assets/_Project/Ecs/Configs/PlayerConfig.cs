using System;
using _Project.Core.ECS.Factories;
using UnityEngine;

namespace _Project.Ecs.Components
{
    [Serializable]
    public struct PlayerConfig : IConfig
    {
        public Vector2 Position;
        public GameObject Prefab;
        public float MoveSpeed;
    }
}