namespace _Project.Runtime.Timers
{
    public interface IUnityTimer : IUnityEventTimer
    {
        void Enable(float delay);
        void Disable();
    }
}