// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapEventPointContainer
using System;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.TsNow;
using Extensions;
using TMPro;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapEventPointContainer : GlobalMapPointContainer
    {
        public enum LocationState
        {
            Simple = 0,
            RegionalEncounter = 1,
        }

        [SerializeField]
        protected GameObject _timerRoot;

        [SerializeField]
        protected CustomText _timer;

        [SerializeField]
        private StateElementBase _locationState;

        private double _endTs;

        protected bool _timerRunning;

        // PORTED_RVA: 0x4856bf0
        public void SetTimer(double endTs, ITsNow tsNow)
        {
            double num = endTs - tsNow.Now;
            _endTs = endTs;
            if (num > 0.0)
            {
                _timerRunning = true;
            }
            SetFormatedTime(num);
        }

        // PORTED_RVA: 0x4856d6c
        public void ClearTimer()
        {
            _endTs = 0.0;
            _timerRunning = false;
        }

        // PORTED_RVA: 0x4856d78
        public void SetTimerActive(bool value)
        {
            _timerRoot.SetSafeActive(value);
        }

        // PORTED_RVA: 0x4856cbc
        public void SetFormatedTime(double time)
        {
            _timerRoot.SetSafeActive(time > 0.0);
            if (time > 0.0)
            {
                _timer.text = TextHelper.ParsTime(time);
            }
        }

        // PORTED_RVA: 0x4856d84
        public void UpdateTsTimer(ITsNow tsNow)
        {
            if (_timerRunning)
            {
                SetFormatedTime(CalculateTime(tsNow));
            }
        }

        // PORTED_RVA: 0x4856e8c
        public void SetLocationState(LocationState state)
        {
            if (_locationState != null)
            {
                _locationState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x4856da8
        protected double CalculateTime(ITsNow tsNow)
        {
            return Math.Max(0.0, _endTs - tsNow.Now);
        }

        private void Awake()
        {
            if (GetType() == typeof(GlobalMapEventPointContainer))
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x4856f28
        private void Update()
        {
            OnUpdate();
        }

        // PORTED_RVA: 0x4856f34
        protected virtual void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4856f38
        public virtual void SetDefaultViewState(bool isDefault)
        {
        }

        // PORTED_RVA: 0x4856f3c
        public GlobalMapEventPointContainer()
        {
        }
    }
}
