using System.Collections;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Configs;
using UnityEngine;

namespace _Project.Ecs.Boot.Mono
{
    public class EnemyBoot : MonoBehaviour, IBootCommand
    {
        [SerializeField] private EcsBoot _ecsBoot;

        [SerializeField] private float _spawnDelay;
        
        [SerializeField] private PlayerBoot _playerBoot;
        [SerializeField] private EnemyConfig _config;

        private Transform _player;
        
        public void Execute()
        {
            _player = _ecsBoot.Main.GetPool<SceneObjectComponent>().Get(_playerBoot.Id).SceneObject.transform;

            StartCoroutine(Spawn());
        }

        private IEnumerator Spawn()
        {
            WaitForSeconds delay = new WaitForSeconds(_spawnDelay);
            
            for (int i = 0; i < int.MaxValue; i++)
            {
                yield return delay;
                
                EnemyConfig config = _config;

                config.Position = GetPosition();
            
                _ecsBoot.EcsFactory.Create(config, _ecsBoot.Main);
            }
        }

        private Vector3 GetPosition()
        {
            return _player.position + (Vector3)Random.insideUnitCircle * 10f;
        }
    }
}