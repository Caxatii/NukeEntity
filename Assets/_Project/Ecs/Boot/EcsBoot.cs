using System.Collections;
using _Project.Core.ECS;
using _Project.Core.ECS.Messages.Handlers;
using _Project.Ecs.Components;
using _Project.Ecs.Systems;
using UnityEngine;

namespace _Project.Ecs.Boot
{
    public class EcsBoot : MonoBehaviour
    {
        [SerializeField] private Vector2 _size;
        [SerializeField] private Sprite _sprite;
        
        private EcsWorld _ecs;
        private EcsMessagesProcessor _messagesProcessor;
        private EcsFactory _ecsFactory;

        private void Awake()
        {
            _ecs = new EcsWorld();
            _messagesProcessor = new EcsMessagesProcessor(_ecs);
            _ecsFactory = new EcsFactory(_messagesProcessor);
            
            BindPools();
            AddSystems();

            RegisterMessages();
            RegisterFactories();
        }
        
        private IEnumerator Start()
        {
            _ecs.Init();

            for (int i = 0; i < _size.x; i++)
            {
                for (int j = 0; j < _size.y; j++)
                {
                    yield return null;
                    
                    ShimmerConfig shimmerConfig = CreateShimmerConfig();
                    shimmerConfig.Position = new Vector2(i, j);
                    _ecsFactory.Create(shimmerConfig);
                }
            }
        }

        private ShimmerConfig CreateShimmerConfig()
        {
            return new ShimmerConfig
            {
                Name = "Shimmer123",
                Sprite = _sprite,
                Position = Vector2.zero,
                Component = new ShimmerComponent
                {
                    Max = 1,
                    Speed = 5,
                }
            };
        }

        private void Update()
        {
            _ecs.Invoke(nameof(Update), Time.deltaTime);
        }

        private void FixedUpdate()
        {
            _ecs.Invoke(nameof(FixedUpdate), Time.fixedDeltaTime);
        }

        private void OnDisable()
        {
            _ecs.Destroy();
        }

        private void RegisterFactories()
        {
            _ecsFactory.Register<ShimmerFactory>();
        }

        private void RegisterMessages()
        {
            _messagesProcessor.Register<AddMessageHandler>();
            _messagesProcessor.Register<RemoveMessageHandler>();
            _messagesProcessor.Register<CreateMessageHandler>();
            _messagesProcessor.Register<SceneLinkHandler>();
        }

        private void AddSystems()
        {
            _ecs.AddSystem<ShimmerSystem>(nameof(Update));
        }

        private void BindPools()
        {
            _ecs.BindPool<SpriteRenderComponent>();
            _ecs.BindPool<SceneObjectComponent>();
            _ecs.BindPool<ShimmerComponent>();
            _ecs.BindPool<ShimmerTimer>();
        }
    }
}