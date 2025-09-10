using System;
using _Project.Ecs.Components;
using UnityEngine;

namespace _Project.Ecs.Boot.Mono
{
    public class PlayerBoot : MonoBehaviour, IBootCommand
    {
        [SerializeField] private EcsBoot _ecsBoot;

        [SerializeField] private PlayerConfig _playerConfig;
        
        public void Execute()
        {
            _ecsBoot.EcsFactory.Create(_playerConfig);
        }
    }
}