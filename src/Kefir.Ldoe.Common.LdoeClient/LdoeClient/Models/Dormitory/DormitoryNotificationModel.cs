// PORTED_CLASS: LdoeClient.Models.Dormitory.DormitoryNotificationModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle;

namespace LdoeClient.Models.Dormitory
{
    public class DormitoryNotificationModel : IDormitoryNotificationModel
    {
        private readonly IDormitoryModel _dormitory;
        private readonly ITickModel _tickModel;
        private readonly INow _now;
        private readonly List<long> _periods = new List<long>
        {
            259200000L,
            86400000L,
            43200000L,
            21600000L,
            3600000L,
            1800000L,
            300000L,
        };
        private int _currentPeriod;

        // PORTED_RVA: 0x89bb20c
        // PORTED_RVA: 0x89bb2bc
        public event Action<long> ShowNotification;

        // PORTED_RVA: 0x89bb8cc
        private bool HasListeners => ShowNotification != null;

        // PORTED_RVA: 0x89bb8dc
        private long TimeLeft => _dormitory.Rent.Ts - (long)_now.Get;

        // PORTED_RVA: 0x89bc154
        // PORTED_RVA: 0x89bc15c
        public bool IsFirstNotificationShown { get; private set; }

        // PORTED_RVA: 0x89bb36c
        public DormitoryNotificationModel(IDormitoryModel dormitory, ITickModel tickModel, INow now)
        {
            _dormitory = dormitory;
            _tickModel = tickModel;
            _now = now;
        }

        // PORTED_RVA: 0x89bb6f4
        private void OnTick()
        {
            if (_dormitory.Rent.Ts <= 0L)
            {
                return;
            }
            if (_currentPeriod >= _periods.Count)
            {
                return;
            }
            if (!HasListeners)
            {
                return;
            }
            if (IsFirstNotificationShown && TimeLeft > _periods[_currentPeriod])
            {
                return;
            }
            ShowNotification?.Invoke(TimeLeft);
            IsFirstNotificationShown = true;
            _currentPeriod++;
        }

        // PORTED_RVA: 0x89bba90
        private int GetCurrentPeriod()
        {
            long now = (long)_now.Get;
            long ts = _dormitory.Rent.Ts;
            for (int i = 0; i < _periods.Count; i++)
            {
                if (_periods[i] < ts - now)
                {
                    return Math.Max(0, i - 1);
                }
            }
            return _periods.Count;
        }

        // PORTED_RVA: 0x89bbce4
        private void UpdatePeriod()
        {
            _currentPeriod = GetCurrentPeriod();
        }

        // PORTED_RVA: 0x89bbcfc
        private void OnTsChanged()
        {
            UpdatePeriod();
        }

        // PORTED_RVA: 0x89bbd14
        public void AddListener()
        {
            UpdatePeriod();
            _tickModel.Tick += OnTick;
            _dormitory.Rent.TsChanged += OnTsChanged;
        }

        // PORTED_RVA: 0x89bbf38
        public void RemoveListener()
        {
            _tickModel.Tick -= OnTick;
            _dormitory.Rent.TsChanged -= OnTsChanged;
        }
    }
}
