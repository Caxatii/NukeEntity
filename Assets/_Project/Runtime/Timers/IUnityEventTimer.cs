using UnityEngine.Events;

namespace _Project.Runtime.Timers
{
    public interface IUnityEventTimer
    {
        public UnityEvent Ticked { get; }
        public UnityEvent<float> TickedTime { get; }
    }
}