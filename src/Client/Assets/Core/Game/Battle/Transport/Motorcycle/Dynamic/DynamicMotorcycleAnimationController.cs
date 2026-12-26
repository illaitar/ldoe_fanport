// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcycleAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public class DynamicMotorcycleAnimationController : global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleAnimationController
    {
        [global::UnityEngine.HeaderAttribute("Animation Parameters")]
        [global::UnityEngine.SerializeField]
        private bool _randomStartBackFire;
        [global::UnityEngine.SerializeField]
        private float _startBackFireTorque;
        [global::UnityEngine.SerializeField]
        private float _minBackFireTorque;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Rigidbody _rigidbody;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Wheels")]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.BikeWheelContainer> _wheels;
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.WheelsAnimator _wheelsAnimator;
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.EngineSfxContainer _engineSfxContainer;
        private global::Assets.Core.Models.State.IState _nitroState;
        private bool _nitroPlaying;
        private float _inputTorqueOld;

        // PORTED_RVA: 0x4a5c90c
        protected override void OnInit()
        {
            base.OnInit();
            if (_rigidbody == null)
            {
                _rigidbody = GetComponent<global::UnityEngine.Rigidbody>();
            }

            _wheelsAnimator = new global::Assets.Core.Game.Battle.Transport.Motorcycle.WheelsAnimator(_model, _wheels, _rigidbody, CachedTransform);
            _nitroState = _model.Driver.States["nitro"];
            _nitroState.Changed += OnNitroStateChanged;
        }

        // PORTED_RVA: 0x4a5cf3c
        protected override void OnUpdateAnimation()
        {
            UpdateBackfireSfx();
            _wheelsAnimator.UpdateWheels();
        }

        // PORTED_RVA: 0x4a63264
        public override void BackfireEnable(bool enable)
        {
            if (_engineSfxContainer != null && _engineSfxContainer.gameObject.activeSelf != enable)
            {
                _engineSfxContainer.gameObject.SetActive(enable);
            }
        }

        // PORTED_RVA: 0x4a63304
        public override void GenerateBackfireSfx(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            if (_engineSfxContainer != null)
            {
                global::UnityEngine.Object.Destroy(_engineSfxContainer.gameObject);
            }

            if (view.SfxPrefab != null)
            {
                _engineSfxContainer = global::UnityEngine.Object.Instantiate(view.SfxPrefab).GetComponent<global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.EngineSfxContainer>();
                _engineSfxContainer.transform.SetParent(CachedTransform, false);
            }
        }

        // PORTED_RVA: 0x4a630d0
        private void UpdateBackfireSfx()
        {
            if (_engineSfxContainer == null || _engineSfxContainer.BackfireSfx == null)
            {
                return;
            }

            if (_model.InputTorque >= _startBackFireTorque && _inputTorqueOld < _startBackFireTorque)
            {
                if (!_randomStartBackFire || global::UnityEngine.Random.value > 0.5f)
                {
                    if (!_engineSfxContainer.BackfireSfx.isPlaying)
                    {
                        _engineSfxContainer.BackfireSfx.Play();
                    }

                    if (_engineSfxContainer.BackfireSfx.gameObject.activeInHierarchy && _model.HasFuel())
                    {
                        _model.ExhaustShot();
                    }
                }
            }
            else if (_model.InputTorque < _minBackFireTorque)
            {
                _engineSfxContainer.BackfireSfx.Stop();
            }

            _inputTorqueOld = _model.InputTorque;
        }

        // PORTED_RVA: 0x4a63488
        public void UpdatePhysicsBasedParams(float steerAngleLerp)
        {
            double steerAngle = _model.Resources["steer_angle"].GetAmount();
            double steerAngleViewAmount = _model.Resources["steer_angle_view"].GetAmount();
            global::UnityEngine.Vector3 velocity = _rigidbody.linearVelocity;
            global::UnityEngine.Vector3 forward = _rigidbody.rotation * global::UnityEngine.Vector3.forward;
            double forwardSpeed = _model.Resources["forward_speed"].GetAmount();
            float steerAngleNormalized = steerAngleLerp / (float)steerAngle;
            float steerAngleView = steerAngleNormalized * (float)steerAngleViewAmount;
            float driveSpeedNormalized = global::UnityEngine.Mathf.Abs(velocity.magnitude * global::UnityEngine.Vector3.Dot(velocity, forward)) / (float)forwardSpeed;
            _wheelsAnimator.UpdatePhysicsParams(steerAngleNormalized, steerAngleView, driveSpeedNormalized);
        }

        // PORTED_RVA: 0x4a63910
        private void OnNitroStateChanged(global::Assets.Core.Models.State.IState state)
        {
            if (_nitroState.Activated && !_nitroPlaying)
            {
                PlayNitroSfx();
            }
            else if (!_nitroState.Activated && _nitroPlaying)
            {
                StopNitroSfx();
            }
        }

        // PORTED_RVA: 0x4a63a54
        private void PlayNitroSfx()
        {
            if (_engineSfxContainer == null)
            {
                return;
            }

            _nitroPlaying = true;
            foreach (global::UnityEngine.ParticleSystem particleSystem in _engineSfxContainer.NitroSfx)
            {
                particleSystem.Play();
            }
        }

        // PORTED_RVA: 0x4a63bd8
        private void StopNitroSfx()
        {
            if (_engineSfxContainer == null)
            {
                return;
            }

            _nitroPlaying = false;
            foreach (global::UnityEngine.ParticleSystem particleSystem in _engineSfxContainer.NitroSfx)
            {
                particleSystem.Stop();
            }
        }

        // PORTED_RVA: 0x4a63d58
        protected override void OnDispose()
        {
            base.OnDispose();
            if (_engineSfxContainer != null)
            {
                _engineSfxContainer.BackfireSfx.Stop();
                StopNitroSfx();
            }

            _nitroState.Changed -= OnNitroStateChanged;
        }

        // PORTED_RVA: 0x4a5d2a0
        public DynamicMotorcycleAnimationController()
        {
            _randomStartBackFire = true;
            _startBackFireTorque = 0.5f;
            _minBackFireTorque = 0.1f;
        }
    }
}
