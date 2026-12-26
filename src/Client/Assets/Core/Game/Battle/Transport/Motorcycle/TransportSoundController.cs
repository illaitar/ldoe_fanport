// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.TransportSoundController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public class TransportSoundController : global::Assets.Core.Game.ControllerBase
    {
        public float FadeTimeSeconds;
        public float NitroFadeTimeSeconds;
        [global::UnityEngine.HeaderAttribute("Nitro Pitch Settings")]
        public float NitroPitchMultiplier;
        public float NitroPitchFadeTime;
        protected global::Assets.Core.Manager.GameManager _gameManager;
        protected global::Assets.Core.Game.Dialogs.ChopperMods.TransportSoundDescription _soundDescription;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _currentSound;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _currentNitroSound;
        protected global::UnityEngine.Transform _soundSourceTransform;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.State.IState _nitroState;
        private global::Assets.Core.Manager.Audio.ISoundUnit _specialIdleSound;
        private bool _prevMoveState;
        private bool _prevReverseState;
        private bool _engineStopped;
        private global::Assets.Core.Manager.Audio.ISoundUnit _engineLoopSound;
        private global::UnityEngine.Coroutine _nitroPitchRoutine;

        // PORTED_RVA: 0x4a5f4d4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Transport.TransportModel model, global::UnityEngine.Transform soundSourceSTransform)
        {
            if (InitedController)
            {
                return;
            }

            _soundSourceTransform = soundSourceSTransform;
            _gameManager = manager;
            _transportModel = model;
            _nitroState = _transportModel.Driver.States["nitro"];
            _transportModel.DynamicParameters.OnParametersChanged += OnParametersChanged;
            _transportModel.Health.AmountChanged += OnHealthChanged;
            _transportModel.OnExhaustShot += OnExhaustShot;
            _nitroState.Changed += OnNitroStateChanged;
            _engineStopped = IsNoFuel();
            string soundSet = _gameManager.References.TransportViews[_transportModel.TransportDescription.Id].GetSoundSet(_transportModel.PaintPattern);
            _soundDescription = new global::Assets.Core.Game.Dialogs.ChopperMods.TransportSoundDescription(_gameManager.References.ContentViews[soundSet].ParamsNode);
            StartSpecialIdle();
            CallInited();
        }

        // PORTED_RVA: 0x4a5fa7c
        private void OnExhaustShot()
        {
            if (!string.IsNullOrEmpty(_soundDescription.TransportExhaustShot))
            {
                _gameManager.SoundManager.PlaySound(_soundDescription.TransportExhaustShot);
            }
        }

        // PORTED_RVA: 0x4a5fad0
        private void OnNitroStateChanged(global::Assets.Core.Models.State.IState state)
        {
            if (string.IsNullOrEmpty(_soundDescription.NitroSound))
            {
                return;
            }

            float targetPitch;
            if (state.Activated)
            {
                if (_currentNitroSound == null)
                {
                    _currentNitroSound = _gameManager.SoundManager.PlaySound(_soundDescription.NitroSound, _soundSourceTransform, NitroFadeTimeSeconds);
                }

                targetPitch = NitroPitchMultiplier;
            }
            else
            {
                _currentNitroSound?.Stop(NitroFadeTimeSeconds);
                _currentNitroSound = null;
                targetPitch = 1f;
            }

            ChangeEnginePitch(targetPitch);
        }

        // PORTED_RVA: 0x4a5fc94
        private void ChangeEnginePitch(float targetPitch)
        {
            if (_engineLoopSound == null)
            {
                return;
            }

            if (_nitroPitchRoutine != null)
            {
                StopCoroutine(_nitroPitchRoutine);
            }

            _nitroPitchRoutine = StartCoroutine(ChangePitchSmoothly(_engineLoopSound, targetPitch, NitroPitchFadeTime));
        }

        // PORTED_RVA: 0x4a5fd0c
        private global::System.Collections.IEnumerator ChangePitchSmoothly(global::Assets.Core.Manager.Audio.ISoundUnit sound, float targetPitch, float duration)
        {
            float startPitch = sound.GetPitch();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += global::UnityEngine.Time.deltaTime;
                float t = global::UnityEngine.Mathf.Clamp01(elapsed / duration);
                sound.SetPitch(global::UnityEngine.Mathf.Lerp(startPitch, targetPitch, t));
                yield return null;
            }

            sound.SetPitch(targetPitch);
        }

        // PORTED_RVA: 0x4a5fdb4
        private void ApplyCurrentPitchImmediate()
        {
            if (_nitroPitchRoutine != null)
            {
                StopCoroutine(_nitroPitchRoutine);
                _nitroPitchRoutine = null;
            }

            if (_engineLoopSound != null)
            {
                _engineLoopSound.SetPitch(_nitroState.Activated ? NitroPitchMultiplier : 1f);
            }
        }

        // PORTED_RVA: 0x4a5ff2c
        public void StartEngine()
        {
            if (!InitedController)
            {
                return;
            }

            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportStartSound, _soundSourceTransform, FadeTimeSeconds);
            StartCoroutine(DelayedEnginePlaySound());
        }

        // PORTED_RVA: 0x4a60054
        private global::System.Collections.IEnumerator DelayedEnginePlaySound()
        {
            if (_currentSound != null)
            {
                yield return WaitUntilSoundFadeTime(_currentSound, FadeTimeSeconds);
                _currentSound?.Stop(FadeTimeSeconds);
            }

            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportIdleSound, _soundSourceTransform, FadeTimeSeconds);
        }

        // PORTED_RVA: 0x4a600e8
        private void OnHealthChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue > oldvalue)
            {
                return;
            }

            PlayCurrentStateSound();
            if (newvalue < oldvalue)
            {
                PlayCollisionSound();
            }
        }

        // PORTED_RVA: 0x4a604ac
        private void PlayCollisionSound()
        {
            if (InitedController && !string.IsNullOrEmpty(_soundDescription.TransportCollisionHitSound))
            {
                _gameManager.SoundManager.PlaySound(_soundDescription.TransportCollisionHitSound, _soundSourceTransform);
            }
        }

        // PORTED_RVA: 0x4a60514
        private void OnParametersChanged(global::Client.Game.Battle.Transport.DynamicParams.ITransportDynamicParameters _)
        {
            PlayCurrentStateSound();
        }

        // PORTED_RVA: 0x4a6012c
        public void PlayCurrentStateSound()
        {
            if (!InitedController)
            {
                return;
            }

            if (!_engineStopped && IsNoFuel())
            {
                _engineStopped = true;
                StopEngineAndPlayPushSound();
                return;
            }

            bool isMove = IsMove();
            bool isReverse = IsReverseEngine();
            if (_prevMoveState == isMove && _prevReverseState == isReverse)
            {
                return;
            }

            _prevMoveState = isMove;
            _prevReverseState = isReverse;
            _currentSound?.Stop(FadeTimeSeconds);
            if (_transportModel.Driver.States["push_bike"].Activated || (_transportModel.TransportType == "atv" && IsNoFuel()))
            {
                if (isMove)
                {
                    PlayPushSound();
                }
            }

            if (_engineStopped)
            {
                return;
            }

            if (_transportModel.IsBroken())
            {
                PlayBrokenSound();
            }
            else if (IsAccelerating())
            {
                PlayAccelerationSound();
            }
            else
            {
                StopAllCoroutines();
                if (isReverse)
                {
                    PlayReverseEngineSound();
                }
                else
                {
                    PlayBrakingSound();
                }
            }
        }

        // PORTED_RVA: 0x4a60ac0
        private void PlayBrokenSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportBrokenSound, _soundSourceTransform, FadeTimeSeconds);
        }

        // PORTED_RVA: 0x4a607c4
        private bool IsAccelerating()
        {
            return _transportModel.DynamicParameters.IsAccelerating();
        }

        // PORTED_RVA: 0x4a606cc
        private void PlayPushSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportPushingSound, _soundSourceTransform, FadeTimeSeconds);
        }

        // PORTED_RVA: 0x4a60bb8
        protected virtual void PlayBrakingSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportIdleSound, _soundSourceTransform, FadeTimeSeconds);
        }

        // PORTED_RVA: 0x4a60870
        private void PlayAccelerationSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.AccelerationSound, _soundSourceTransform, FadeTimeSeconds);
            _engineLoopSound = _currentSound;
            ApplyCurrentPitchImmediate();
            StartCoroutine(DelayedPlayRideSound(_currentSound));
        }

        // PORTED_RVA: 0x4a60d38
        private global::System.Collections.IEnumerator WaitUntilSoundFadeTime(global::Assets.Core.Manager.Audio.ISoundUnit sound, float fadeTimeSeconds)
        {
            float elapsed = 0f;
            double targetTime = sound.Length - fadeTimeSeconds;
            while (elapsed <= targetTime)
            {
                elapsed += global::UnityEngine.Time.deltaTime * sound.GetPitch();
                yield return null;
            }
        }

        // PORTED_RVA: 0x4a60cb0
        private global::System.Collections.IEnumerator DelayedPlayRideSound(global::Assets.Core.Manager.Audio.ISoundUnit acceleration)
        {
            if (_currentSound != null)
            {
                yield return WaitUntilSoundFadeTime(_currentSound, FadeTimeSeconds);
            }

            _engineLoopSound = _gameManager.SoundManager.PlaySound(_soundDescription.TransportRideSound, _soundSourceTransform);
            _currentSound = _engineLoopSound;
            ApplyCurrentPitchImmediate();
            StartCoroutine(EqualPowerCrossfadeParabola(acceleration, _engineLoopSound, FadeTimeSeconds));
        }

        // PORTED_RVA: 0x4a60e04
        private global::System.Collections.IEnumerator EqualPowerCrossfadeParabola(global::Assets.Core.Manager.Audio.ISoundUnit from, global::Assets.Core.Manager.Audio.ISoundUnit to, float duration)
        {
            float elapsed = 0f;
            from?.SetVolumeImmediate(1f);
            to?.SetVolumeImmediate(0f);
            while (elapsed < duration)
            {
                elapsed += global::UnityEngine.Time.deltaTime;
                float t = global::UnityEngine.Mathf.Clamp01(elapsed / duration);
                from?.SetVolumeImmediate(1f - t * t);
                to?.SetVolumeImmediate(2f * t - t * t);
                yield return null;
            }

            from?.Stop();
            to?.SetVolumeImmediate(1f);
        }

        // PORTED_RVA: 0x4a5f9e4
        private bool IsNoFuel()
        {
            return _transportModel.FuelCached < 0.001f;
        }

        // PORTED_RVA: 0x4a60544
        private bool IsMove()
        {
            return _engineStopped
                ? global::UnityEngine.Mathf.Abs(_transportModel.InputTorque) > 0.01f
                : _transportModel.DynamicParameters.IsMove();
        }

        // PORTED_RVA: 0x4a60518
        private void StopEngineAndPlayPushSound()
        {
            StopEngine();
            StartCoroutine(DelayedPlayPushSound(_currentSound));
        }

        // PORTED_RVA: 0x4a61068
        private global::System.Collections.IEnumerator DelayedPlayPushSound(global::Assets.Core.Manager.Audio.ISoundUnit currentSound)
        {
            if (currentSound != null)
            {
                yield return WaitUntilSoundFadeTime(currentSound, FadeTimeSeconds);
            }

            if (IsMove() && (_transportModel.Driver.States["push_bike"].Activated || (_transportModel.TransportType == "atv" && IsNoFuel())))
            {
                PlayPushSound();
            }
        }

        // PORTED_RVA: 0x4a60620
        private bool IsReverseEngine()
        {
            return _transportModel.DynamicParameters.IsReverseEngine();
        }

        // PORTED_RVA: 0x4a609a0
        private void PlayReverseEngineSound()
        {
            _currentSound?.Stop(FadeTimeSeconds);
            if (!string.IsNullOrEmpty(_soundDescription.ReverseEngineSound))
            {
                _currentSound = _gameManager.SoundManager.PlaySound(_soundDescription.ReverseEngineSound, _soundSourceTransform, FadeTimeSeconds);
            }
        }

        // PORTED_RVA: 0x4a60ec4
        public void StopEngine()
        {
            if (!InitedController)
            {
                return;
            }

            StopAllCoroutines();
            _currentSound?.Stop(FadeTimeSeconds);
            _engineLoopSound?.Stop(NitroFadeTimeSeconds);
            _gameManager.SoundManager.PlaySound(_soundDescription.TransportStopSound, _soundSourceTransform, FadeTimeSeconds);
            if (_nitroPitchRoutine != null)
            {
                StopCoroutine(_nitroPitchRoutine);
                _nitroPitchRoutine = null;
            }
        }

        // PORTED_RVA: 0x4a5fa0c
        private void StartSpecialIdle()
        {
            if (!string.IsNullOrEmpty(_soundDescription.SpecialIdleSound))
            {
                _specialIdleSound = _gameManager.SoundManager.PlaySound(_soundDescription.SpecialIdleSound, _soundSourceTransform);
            }
        }

        // PORTED_RVA: 0x4a61118
        private void StopSpecialIdle()
        {
            if (_specialIdleSound != null)
            {
                _specialIdleSound.Stop();
                _specialIdleSound = null;
            }
        }

        // PORTED_RVA: 0x4a611d0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            StopAllCoroutines();
            _currentSound?.Stop(FadeTimeSeconds);
            _transportModel.DynamicParameters.OnParametersChanged -= OnParametersChanged;
            _transportModel.Health.AmountChanged -= OnHealthChanged;
            _transportModel.OnExhaustShot -= OnExhaustShot;
            _nitroState.Changed -= OnNitroStateChanged;
            StopSpecialIdle();
            CallDisposed();
        }

        // PORTED_RVA: 0x4a5f0b0
        public TransportSoundController()
        {
            FadeTimeSeconds = 0.35f;
            NitroFadeTimeSeconds = 0.1f;
            NitroPitchMultiplier = 1.3f;
            NitroPitchFadeTime = 0.3f;
        }
    }
}
