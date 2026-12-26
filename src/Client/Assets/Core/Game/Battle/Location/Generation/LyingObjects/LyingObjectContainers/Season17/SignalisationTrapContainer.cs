// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season17.SignalisationTrapContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season17
{
    public class SignalisationTrapContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator SignalisationAnimator;
        public float TimeToTurnOff;
        [global::UnityEngine.SpaceAttribute]
        public string AlarmSound;
        private readonly int _startKey;
        private readonly int _stopKey;
        private float _currTime;
        private static global::UnityEngine.MaterialPropertyBlock _matBlock;
        private bool _isInitiated;

        // PORTED_RVA: 0x4afaa1c
        public void InitTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4afaa20
        public void UpdateTrigger(bool state)
        {
            if (!state || _isInitiated)
            {
                return;
            }
            _currTime = global::UnityEngine.Time.time;
            StartCoroutine(Signalisation());
            ViewContext.SoundManager.PlaySound(AlarmSound);
            SignalisationAnimator.SetTrigger(_startKey);
        }

        // PORTED_RVA: 0x4afab98
        private global::System.Collections.IEnumerator Signalisation()
        {
            while (global::UnityEngine.Time.time - _currTime < TimeToTurnOff)
            {
                yield return null;
            }
            SignalisationAnimator.SetTrigger(_stopKey);
            _isInitiated = true;
        }

        // PORTED_RVA: 0x4afac2c
        public SignalisationTrapContainer()
        {
            TimeToTurnOff = 5f;
            AlarmSound = "sounds_gasstation_car_alarm";
            _startKey = global::UnityEngine.Animator.StringToHash("Start");
            _stopKey = global::UnityEngine.Animator.StringToHash("Stop");
        }
    }
}
