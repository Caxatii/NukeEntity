using System;
using _Project.Core.ECS.Factories;
using _Project.Ecs.Components;
using UnityEngine;

namespace _Project.Ecs.Configs
{
    [Serializable]
    public struct EnemyConfig : IConfig
    {
        public float MoveSpeed;
        public Vector2 Position;
        public GameObject Prefab;
        public TargetComponent Target;
    }
}