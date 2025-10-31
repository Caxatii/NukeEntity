using _Project.Ecs.Configs;
using UnityEngine;

namespace _Project.Ecs.Boot.Mono
{
    public class PlayerBoot : MonoBehaviour, IBootCommand
    {
        [SerializeField] private EcsBoot _ecsBoot;

        [SerializeField] private PlayerConfig _playerConfig;

        public int Id { get; private set; }
        
        public void Execute()
        {
            Id = _ecsBoot.EcsFactory.Create(_playerConfig, _ecsBoot.Main);
        }
    }
}