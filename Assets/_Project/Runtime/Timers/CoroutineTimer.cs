using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace _Project.Runtime.Timers
{
    public class CoroutineTimer : MonoBehaviour, IUnityTimer
    {
        [field: SerializeField] public UnityEvent Ticked { get; private set; } = new ();
        [field: SerializeField] public UnityEvent<float> TickedTime { get; private set; } = new ();
        
        private void OnDisable()
        {
            Disable();
            Ticked.RemoveAllListeners();
        }

        public void Enable(float delay)
        {
            StartCoroutine(StartTimer(delay));
        }

        public void Disable()
        {
            StopAllCoroutines();
        }

        private IEnumerator StartTimer(float delayValue)
        {
            WaitForSeconds delay = new WaitForSeconds(delayValue);

            while (enabled)
            {
                Ticked.Invoke();
                TickedTime.Invoke(delayValue);
                yield return delay;
            }
        }
    }
}