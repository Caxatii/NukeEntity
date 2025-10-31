using System;
using _Project.Core.ECS.Factories;
using Cinemachine;
using UnityEngine;

namespace _Project.Ecs.Configs
{
    [Serializable]
    public struct PlayerConfig : IConfig
    {
        public float MoveSpeed;
        public Vector2 Position;
        public GameObject Prefab;
        public CinemachineVirtualCamera Camera;
    }
}