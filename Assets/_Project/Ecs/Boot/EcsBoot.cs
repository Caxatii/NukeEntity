using System.Collections;
using System.Collections.Generic;
using _Project.Core.ECS;
using _Project.Core.ECS.Messages.Handlers;
using _Project.Ecs.Boot.Mono;
using _Project.Ecs.Components;
using _Project.Ecs.Systems;
using UnityEngine;

namespace _Project.Ecs.Boot
{
    public class EcsBoot : MonoBehaviour
    {
        public EcsWorld Ecs { get; private set; }
        public EcsMessagesProcessor MessagesProcessor { get; private set; }
        public EcsFactory EcsFactory { get; private set; }

        private void Awake()
        {
            Ecs = new EcsWorld();
            MessagesProcessor = new EcsMessagesProcessor(Ecs);
            EcsFactory = new EcsFactory(MessagesProcessor);
            
            BindPools();
            AddSystems();

            RegisterMessages();
            RegisterFactories();
        }
        
        private void Start()
        {
            Ecs.Init();

            HashSet<IBootCommand> commands = new();
            AddCommands(commands);

            foreach (IBootCommand bootCommand in commands) 
                bootCommand.Execute();
        }

        private void Update()
        {
            Ecs.Invoke(nameof(Update), Time.deltaTime);
        }

        private void FixedUpdate()
        {
            Ecs.Invoke(nameof(FixedUpdate), Time.fixedDeltaTime);
        }

        private void OnDisable()
        {
            Ecs.Destroy();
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
        }

        private void RegisterMessages()
        {
            MessagesProcessor.Register<AddMessageHandler>();
            MessagesProcessor.Register<RemoveMessageHandler>();
            MessagesProcessor.Register<CreateMessageHandler>();
            MessagesProcessor.Register<SceneLinkHandler>();
        }

        private void AddSystems()
        {
            Ecs.AddSystem<ShimmerSystem>(nameof(FixedUpdate));
            Ecs.AddSystem<TransformMoveSystem>(nameof(FixedUpdate));
            Ecs.AddSystem<PlayerInputReaderSystem>(nameof(Update));
        }

        private void BindPools()
        {
            Ecs.BindPool<SpriteRenderComponent>();
            Ecs.BindPool<SceneObjectComponent>();
            Ecs.BindPool<ShimmerComponent>();
            Ecs.BindPool<ShimmerTimerComponent>();
            Ecs.BindPool<TransformMoveComponent>();
            Ecs.BindPool<PlayerTag>();
        }
    }
}