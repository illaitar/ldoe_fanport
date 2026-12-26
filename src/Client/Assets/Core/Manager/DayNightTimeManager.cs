using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class DayNightTimeManager : MonoManagerBase, IDayNightTimeManager
    {
        [Space]
        [SerializeField]
        private bool _useDeviceTime;
        [Space]
        [SerializeField]
        [Range(0f, 24f)]
        private float _customTime;
        [Space]
        [SerializeField]
        private bool _useTimeCurve;
        [SerializeField]
        private AnimationCurve _timeCurve;
        [Space]
        [SerializeField]
        private AnimationCurve _temperatureCurve;

        private float _currentTime;
        private bool _inited;
        private bool _enabled = true;
        private GameManager _manager;

        public event Action OnChangeState;
        public event Action<bool> OnChangeDay;

        public DayNightState CurrentState { get; private set; }
        public float CurrentTime => _currentTime;
        public float CurrentTimeSeconds => _currentTime * 3600f;
        public bool UseDeviceTime => _useDeviceTime;
        public float CustomTime => _customTime;

        [field: Space]
        [field: SerializeField]
        public float DayNightCycleSpeed { get; set; } = 0.001f;

        [field: SerializeField]
        public float DayNightUpdateSpeed { get; set; } = 0.5f;

        public bool UiMode { get; private set; }

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            _manager = manager;
            _inited = true;
            return CompletedAwaiter.Default<Unit>();
        }

        public void SetUiMode(bool state)
        {
            UiMode = state;
        }

        public void SetCurrentTime(float time)
        {
            _currentTime = time;
            _useDeviceTime = true;
            CallChangeDay();
        }

        public void EnableTimer(bool state)
        {
            _enabled = state;
        }

        protected override void OnUpdate()
        {
            if (!_inited || !_enabled)
            {
                return;
            }

            float time;
            if (_useDeviceTime)
            {
                double mod = _manager.Context.TsNow.Now % 3600.0;
                time = (float)(mod / 3600.0 * 24.0);
            }
            else
            {
                _customTime += DayNightCycleSpeed * DayNightUpdateSpeed * Time.deltaTime;
                if (_customTime > 24f)
                {
                    _customTime -= 24f;
                }
                if (_customTime < 0f)
                {
                    _customTime += 24f;
                }
                time = _customTime;
            }

            if (_useTimeCurve)
            {
                time = ApplyTimeCurve(time);
            }

            _currentTime = time;
            CallChangeDay();
        }

        public float ApplyTimeCurve(float time)
        {
            return Mathf.Clamp(_timeCurve.Evaluate(time / 24f) * 24f, 0f, 24f);
        }

        public void CallChangeDay()
        {
            float currentTime = _currentTime;
            DayNightState prevState = CurrentState;
            if (currentTime >= 5f && currentTime < 11f)
            {
                CurrentState = DayNightState.Morning;
            }
            else if (currentTime >= 11f && currentTime < 18f)
            {
                CurrentState = DayNightState.Day;
            }
            else if (currentTime >= 18f && currentTime < 21f)
            {
                CurrentState = DayNightState.Evening;
            }
            else
            {
                CurrentState = DayNightState.Night;
            }

            if (prevState != CurrentState)
            {
                CallChangeState();
            }
            if ((prevState == DayNightState.Night) != (CurrentState == DayNightState.Night))
            {
                OnChangeDay?.Invoke(CurrentState != DayNightState.Night);
            }
        }

        private void CallChangeState()
        {
            OnChangeState?.Invoke();
        }

        public int GetTemperature(float minTemperature, float maxTemperature)
        {
            return (int)Mathf.Lerp(minTemperature, maxTemperature, _temperatureCurve.Evaluate(_currentTime / 24f));
        }

        public void SetDeviceTime(bool enable, float time)
        {
            _useDeviceTime = enable;
            _customTime = time;
            _enabled = true;
            _currentTime = time;
            CallChangeDay();
        }

        public override void Dispose()
        {
            _inited = false;
        }

        public DayNightTimeManager()
        {
        }
    }
}
