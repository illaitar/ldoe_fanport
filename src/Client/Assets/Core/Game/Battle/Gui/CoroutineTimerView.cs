// PORTED_CLASS: Assets.Core.Game.Battle.Gui.CoroutineTimerView
namespace Assets.Core.Game.Battle.Gui
{
    public class CoroutineTimerView : global::Assets.Core.Sync.Views.SimpleView
    {
        private global::UnityEngine.Coroutine _currentCoroutine;

        // PORTED_RVA: 0x4c80924
        public void StartTimer(float secondsDelay, global::System.Action onElapsed)
        {
            Stop();
            _currentCoroutine = StartCoroutine(RunTimer(secondsDelay, onElapsed));
        }

        // PORTED_RVA: 0x4c809c0
        // PORTED_RVA: 0x4c80a8c
        private global::System.Collections.IEnumerator RunTimer(float delay, global::System.Action onElapsed)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            onElapsed();
            _currentCoroutine = null;
        }

        // PORTED_RVA: 0x4c8097c
        public void Stop()
        {
            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
                _currentCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4c80a80
        public CoroutineTimerView()
        {
        }
    }
}
