using Cinemachine;

namespace _Project.Ecs.Components.Mono
{
    public struct CinemachineComponent : IMonoComponent<CinemachineVirtualCamera>
    {
        public CinemachineVirtualCamera Component { get; set; }
    }
}