// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.SignalisationObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation
{
    public class SignalisationObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshRenderer _meshRenderer;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.RangeAttribute(0f, 10f)]
        public int _speedMultiply;
        [global::UnityEngine.RangeAttribute(0f, 2f)]
        public int _intensivityMultiply;
        public float _timeToTurnOff;
        [global::UnityEngine.SpaceAttribute]
        public string AlarmSound;
        private float _currTime;
        private static global::UnityEngine.MaterialPropertyBlock _matBlock;
        private bool _isInitiated;

        // PORTED_RVA: 0x4b02fe4
        public void InitTrigger(bool state)
        {
            if (_matBlock == null)
            {
                _matBlock = new global::UnityEngine.MaterialPropertyBlock();
            }
        }

        // PORTED_RVA: 0x4b0307c
        public void UpdateTrigger(bool state)
        {
            if (!state || _isInitiated)
            {
                return;
            }
            _currTime = global::UnityEngine.Time.time;
            StartCoroutine(Signalisation());
            ViewContext.SoundManager.PlaySound(AlarmSound);
        }

        // PORTED_RVA: 0x4b031e0
        private global::System.Collections.IEnumerator Signalisation()
        {
            while (global::UnityEngine.Time.time - _currTime < _timeToTurnOff)
            {
                _matBlock.SetFloat("_EmitValue", global::UnityEngine.Mathf.Abs((float)global::System.Math.Sin(global::UnityEngine.Time.time * _speedMultiply)) * _intensivityMultiply);
                _meshRenderer.SetPropertyBlock(_matBlock);
                yield return null;
            }
            _matBlock.SetFloat("_EmitValue", 0f);
            _meshRenderer.SetPropertyBlock(_matBlock);
            _isInitiated = true;
        }

        // PORTED_RVA: 0x4b03274
        private static void ResetStatics()
        {
            _matBlock = null;
        }

        // PORTED_RVA: 0x4b032c8
        public SignalisationObjectContainer()
        {
            _speedMultiply = 3;
            _intensivityMultiply = 1;
            _timeToTurnOff = 5f;
            AlarmSound = "sounds_gasstation_car_alarm";
        }
    }
}
