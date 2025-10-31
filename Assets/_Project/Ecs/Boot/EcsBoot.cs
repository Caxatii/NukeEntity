using System.Collections.Generic;
using _Project.Core.ECS;
using _Project.Ecs.Boot.Mono;
using _Project.Ecs.Components;
using _Project.Ecs.Components.Mono;
using _Project.Ecs.Factories;
using _Project.Ecs.Systems;
using _Project.Ecs.Tags;
using _Project.Runtime.Timers;
using UnityEngine;

namespace _Project.Ecs.Boot
{
    public class EcsBoot : MonoBehaviour
    {
        private CoroutineTimer _timer;
        
        public WorldMaster WorldMaster { get; private set; }
        
        public EcsWorld Main { get; private set; }
        
        public EcsFactory EcsFactory { get; private set; }
        
        private void Awake()
        {
            WorldMaster = new WorldMaster();
            EcsFactory = new EcsFactory();
            
            Main = WorldMaster.Create();
            
            _timer = gameObject.AddComponent<CoroutineTimer>();
            _timer.TickedTime.AddListener(UpdateTargets);
            _timer.Enable(1);
            
            BindPools();
            AddSystems();

            RegisterFactories();
        }

        private void Start()
        {
            Main.Init();

            HashSet<IBootCommand> commands = new();
            AddCommands(commands);

            foreach (IBootCommand bootCommand in commands) 
                bootCommand.Execute();
        }

        private void Update()
        {
            Main.Invoke(nameof(Update), Time.deltaTime);
        }

        private void FixedUpdate()
        {
            Main.Invoke(nameof(FixedUpdate), Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            Main.InvokeDispose();
        }

        private void OnDisable()
        {
            WorldMaster.Destroy();
        }

        private void UpdateTargets(float deltaTime)
        {
            Main.Invoke(nameof(UpdateTargets), deltaTime);
        }

        private void AddCommands(HashSet<IBootCommand> commands)
        {
            foreach (IBootCommand bootCommand in GetComponents<IBootCommand>()) 
                commands.Add(bootCommand);

            foreach (IBootCommand bootCommand in GetComponentsInChildren<IBootCommand>()) 
                commands.Add(bootCommand);
        }

        private void RegisterFactories()
        {
            EcsFactory.Register<ShimmerFactory>();
            EcsFactory.Register<PlayerFactory>();
            EcsFactory.Register<EnemyFactory>();
        }

        private void AddSystems()
        {
            Main.AddSystem<ShimmerSystem>(nameof(FixedUpdate));
            Main.AddSystem<TransformMoveSystem>(nameof(Update));
            Main.AddSystem<PlayerInputReaderSystem>(nameof(Update));
            Main.AddSystem<TargetSearcherSystem>(nameof(UpdateTargets));
            Main.AddSystem<TargetFollowerSystem>(nameof(Update));
        }

        private void BindPools()
        {
            Main.BindPool<SpriteRenderComponent>();
            Main.BindPool<SceneObjectComponent>();
            Main.BindPool<ShimmerComponent>();
            Main.BindPool<ShimmerTimerComponent>();
            Main.BindPool<TransformMoveComponent>();
            Main.BindPool<CinemachineComponent>();
            Main.BindPool<LastPositionComponent>();
            Main.BindPool<TargetComponent>();
            Main.BindPool<ColliderComponent>();
            Main.BindPool<PlayerTag>();
        }
    }
}