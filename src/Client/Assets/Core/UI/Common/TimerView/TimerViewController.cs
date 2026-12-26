using System;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Assets.Core.UI.Common.TimerView.View;
using I2.Loc;
using ITimer = Assets.Core.UI.Common.TimerView.Timers.ITimer;

namespace Assets.Core.UI.Common.TimerView
{
    public sealed class TimerViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ITimerView _timerView;
        private readonly bool _doNotHideOnZeroTimer;
        private readonly string _timerEndTerm;
        private ITimer _timer;
        private ITimerViewFormatter _formatter;
        private bool _timerFinished;

        // PORTED_RVA: 0x53e3760
        // PORTED_RVA: 0x53e37fc
        public event Action Finished;

        // PORTED_RVA: 0x53e3898
        public TimerViewController(
            GameManager manager,
            ITimer timer,
            ITimerView timerView,
            ITimerViewFormatter formatter,
            string timerEndTerm = null,
            bool doNotHideOnZeroTimer = false)
        {
            _manager = manager;
            _timer = timer;
            _timerView = timerView;
            _formatter = formatter;
            _timerEndTerm = timerEndTerm;
            _doNotHideOnZeroTimer = doNotHideOnZeroTimer;
        }

        // PORTED_RVA: 0x53e3934
        protected override void OnActivate()
        {
            DrawTimer();
            Attach();
        }

        // PORTED_RVA: 0x53e3bd0
        public void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x53e3c68
        public void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x53e3d00
        public void SetTimer(ITimer timer)
        {
            _timer = timer;
        }

        // PORTED_RVA: 0x53e3d08
        public void SetFormatter(ITimerViewFormatter formatter)
        {
            _formatter = formatter;
        }

        // PORTED_RVA: 0x53e3d10
        public void SetHardTimeText(string hardTimeText)
        {
            _timerView.SetActive(true);
            _timerView.Draw(hardTimeText);
        }

        // PORTED_RVA: 0x53e3e28
        private void OnSecondRateTick()
        {
            DrawTimer();
        }

        // PORTED_RVA: 0x53e394c
        private void DrawTimer()
        {
            double leftTime = _timer.GetTime();
            if (leftTime > 0.0 || _doNotHideOnZeroTimer || !string.IsNullOrEmpty(_timerEndTerm))
            {
                _timerView.SetActive(true);
                _timerView.Draw(GetTimerText(leftTime));
            }
            else
            {
                _timerView.SetActive(false);
            }

            if (!_timerFinished)
            {
                if (leftTime <= 0.0)
                {
                    _timerFinished = true;
                    Finished?.Invoke();
                }
            }
            else if (leftTime > 0.0)
            {
                _timerFinished = false;
            }
        }

        // PORTED_RVA: 0x53e3e2c
        private string GetTimerText(double leftTime)
        {
            if (leftTime <= 0.0)
            {
                if (!string.IsNullOrEmpty(_timerEndTerm))
                {
                    return LocalizationManager.GetTermTranslation(_timerEndTerm);
                }
                return _formatter.GetText(0.0);
            }
            return _formatter.GetText(leftTime);
        }

        // PORTED_RVA: 0x53e3fc8
        protected override void OnDeactivate()
        {
            Detach();
            _timerView.SetActive(false);
        }
    }
}
