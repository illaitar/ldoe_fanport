// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.IceCreamBikeAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class IceCreamBikeAnimationController : global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcycleAnimationController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Ice Cream Animation")]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.TweenAnimation _animation;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _transform;
        [global::UnityEngine.SerializeField]
        private bool _saveParameters;
        [global::UnityEngine.SerializeField]
        private bool _takeParameters;
        [global::UnityEngine.SerializeField]
        private string _sharingKey;
        [global::UnityEngine.SerializeField]
        private float _savePeriodInSeconds;
        private static readonly global::System.Collections.Generic.Dictionary<string, object> _sharedData;
        private readonly global::System.Collections.Generic.Dictionary<string, object> _parametersToSave;
        private float _timesToSave;

        // PORTED_RVA: 0x4a5c8e4
        protected override void OnInit()
        {
            base.OnInit();
            if (_takeParameters)
            {
                GetParameters();
            }

            StartAnimation();
        }

        // PORTED_RVA: 0x4a5cee4
        protected override void OnUpdateAnimation()
        {
            base.OnUpdateAnimation();
            if (!_saveParameters)
            {
                return;
            }

            _timesToSave -= global::UnityEngine.Time.deltaTime;
            if (_timesToSave <= 0f)
            {
                _timesToSave = _savePeriodInSeconds;
                SetParameters();
            }
        }

        // PORTED_RVA: 0x4a5ce2c
        private void StartAnimation()
        {
            if (_animation != null)
            {
                _animation.Play();
                _animation.SetCurrentAnimationTimeStamp(_transform.localEulerAngles.y * _animation.Duration / 360f);
            }
        }

        // PORTED_RVA: 0x4a5d0b0
        private void StopAnimation()
        {
            if (_animation != null)
            {
                _animation.Stop();
            }
        }

        // PORTED_RVA: 0x4a5cb94
        private void GetParameters()
        {
            global::System.Collections.Generic.IDictionary<string, object> parameters = _sharedData.TryGetNode(_sharingKey);
            if (parameters != null && parameters.Count > 0)
            {
                _transform.localPosition = (global::UnityEngine.Vector3)parameters["position"];
                _transform.localEulerAngles = (global::UnityEngine.Vector3)parameters["rotation"];
            }
        }

        // PORTED_RVA: 0x4a5cf5c
        private void SetParameters()
        {
            _parametersToSave["position"] = _transform.localPosition;
            _parametersToSave["rotation"] = _transform.localEulerAngles;
            _sharedData[_sharingKey] = _parametersToSave;
        }

        // PORTED_RVA: 0x4a5d134
        public override void Dispose()
        {
            base.Dispose();
            StopAnimation();
            if (_saveParameters)
            {
                SetParameters();
            }
        }

        // PORTED_RVA: 0x4a5d184
        private static void ResetStatics()
        {
            _sharedData.Clear();
        }

        // PORTED_RVA: 0x4a5d1fc
        public IceCreamBikeAnimationController()
        {
            _savePeriodInSeconds = 0.1f;
            _parametersToSave = new global::System.Collections.Generic.Dictionary<string, object>();
        }

        // PORTED_RVA: 0x4a5d2b8
        static IceCreamBikeAnimationController()
        {
            _sharedData = new global::System.Collections.Generic.Dictionary<string, object>();
        }
    }
}
