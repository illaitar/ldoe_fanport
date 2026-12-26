// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Arguments;
using Extensions;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class TimerBehaviour
    {
        protected readonly global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer _container;
        protected global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher _timerResourcesWatcher;
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        private const float TimerFrequency = 0.1f;
        protected readonly global::Assets.Core.Models.Entity.IEntity _entity;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _currentChestAmount;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _maxChestAmount;
        private readonly global::Assets.Core.Models.Arguments.Arguments _args;
        private readonly global::Assets.Core.Any.Tween.ColorAnimationCustomText _timerAnimation;
        private readonly float _timerBlinking;
        private readonly global::System.Collections.Generic.IDictionary<string, object> _contentParam;
        private readonly bool _showPoints;
        private readonly bool _isAutoStopTimer;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.BasePenaltyBehaviour _penalty;
        private bool _isTimerStarted;
        private float _elapsedTime;
        protected global::UnityEngine.Color _baseTimerColor;
        private readonly global::UnityEngine.Color _activeTimerColor;
        private readonly global::UnityEngine.Color _penaltyTimerColor;
        private readonly int _timerViewState;
        private readonly int _stoppedTimerViewState;

        // PORTED_RVA: 0x4cdb868
        public event global::System.Action<global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour> ReadyToStart;

        // PORTED_RVA: 0x4cdc3d0
        public TimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher timerResourcesWatcher, global::System.Collections.Generic.IDictionary<string, object> contentParam)
        {
            _manager = manager;
            _entity = entity;
            _container = container;
            _timerResourcesWatcher = timerResourcesWatcher;
            _contentParam = contentParam;

            _args = new Arguments();
            _args.AddEntity("player", manager.Player);

            _currentChestAmount = _manager.References.Amounts[contentParam.GetString("current_chest_amount_id", "")].Amount;
            _maxChestAmount = _manager.References.Amounts[contentParam.GetString("max_chest_amount_id", "")].Amount;
            _timerBlinking = contentParam.GetInt("timer_blinking", 0);
            _showPoints = _contentParam.GetBool("show_points", false);
            _isAutoStopTimer = _contentParam.GetBool("is_auto_stop", true);

            _baseTimerColor = contentParam.GetColor32("base_timer_color");
            _activeTimerColor = contentParam.GetColor32("active_timer_color");
            _penaltyTimerColor = contentParam.GetColor32("penalty_timer_color");
            _timerViewState = contentParam.GetInt("timer_view_state", 0);
            _stoppedTimerViewState = contentParam.GetInt("stopped_timer_view_state", _timerViewState);

            _timerAnimation = _container.TimerAnimation;
            _timerAnimation.Loop = false;
            _timerAnimation.PinPong = false;
            _timerAnimation.From = _penaltyTimerColor;
            _timerAnimation.To = _baseTimerColor;

            if (contentParam.GetBool("is_penalty_timer", false))
            {
                _penalty = new PenaltyTimerBehaviour(_manager, _entity, _container, contentParam.GetString("timer_resource_id", ""));
            }
            else
            {
                _penalty = new NotPenaltyTimerBehaviour(_manager, _entity, _container);
            }
        }

        // PORTED_RVA: 0x4cde94c
        private void OnTimerStart(bool isStarted)
        {
            if (isStarted)
            {
                CallReadyToStart();
            }
            else
            {
                StopTimer();
            }
        }

        // PORTED_RVA: 0x4cde99c
        private void OnTimerShow(bool isShowed)
        {
            if (isShowed)
            {
                SetupTimer();
            }
            _container.RootGo.SetActive(isShowed);
        }

        // PORTED_RVA: 0x4cdec28
        public virtual void Init()
        {
            _timerResourcesWatcher.Attach();
            _timerResourcesWatcher.OnTimerStart += OnTimerStart;
            _timerResourcesWatcher.OnTimerShow += OnTimerShow;
            _penalty.Init();
            if (IsTimerStarted())
            {
                StartTimer();
            }
            if (IsTimerShowed())
            {
                SetupTimer();
                _container.RootGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4cde9e0
        protected void SetupTimer()
        {
            _container.Label.text = LocalizationManager.GetTranslation(_contentParam.GetString("label_text", ""));
            _container.PointsIcon.sprite = _manager.LoadManager.GetSprite(_contentParam.GetString("points_icon", ""));
            _container.PointsText.text = GetPointsText();
            _container.Separator.enabled = _showPoints;
            _container.PointsIcon.enabled = _showPoints;
            _container.PointsText.enabled = _showPoints;
            _container.FinishText.enabled = false;
            _container.TimerViewState.State = IsTimerStarted() ? _timerViewState : _stoppedTimerViewState;
            OnTimerSetup();
            DrawTimer(GetTimerAmount());
        }

        // PORTED_RVA: 0x4cdbeb8
        public void StartTimer()
        {
            SetupTimer();
            _isTimerStarted = true;
            _penalty.SetTimerStarted(true);
            _timerAnimation.Loop = true;
            _timerAnimation.PinPong = true;
            _timerAnimation.From = _activeTimerColor;
            _timerAnimation.To = _penaltyTimerColor;
            _container.TimerText.color = _activeTimerColor;
            _isTimerStarted = true;
            DrawTimer(GetTimerAmount());
        }

        // PORTED_RVA: 0x4cde97c
        protected void CallReadyToStart()
        {
            ReadyToStart?.Invoke(this);
        }

        // PORTED_RVA: 0x4cdbf44
        public void StopTimer()
        {
            _isTimerStarted = false;
            _penalty.SetTimerStarted(false);
            _timerAnimation.Loop = false;
            _timerAnimation.PinPong = false;
            _timerAnimation.From = _penaltyTimerColor;
            _timerAnimation.To = _baseTimerColor;
            _timerAnimation.Stop();
            _container.TimerText.color = _baseTimerColor;
            _container.TimerViewState.State = _stoppedTimerViewState;
            OnTimerStop();
        }

        // PORTED_RVA: 0x4cde3e8
        protected virtual void OnTimerStop()
        {
        }

        // PORTED_RVA: 0x4cde8a4
        protected virtual void OnTimerSetup()
        {
        }

        // PORTED_RVA: 0x4cdce68
        public void Update(float deltaTime)
        {
            if (!_isTimerStarted)
            {
                return;
            }
            if (_elapsedTime <= 0f)
            {
                _container.PointsText.text = GetPointsText();
                TickTimer();
                _elapsedTime = TimerFrequency;
            }
            _elapsedTime -= deltaTime;
        }

        // PORTED_RVA: 0x4cdf0bc
        private void TickTimer()
        {
            int timerAmount = GetTimerAmount();
            DrawTimer(timerAmount);
            if (timerAmount <= _timerBlinking && !_timerAnimation.IsPlaying)
            {
                _timerAnimation.Play();
            }
            if (timerAmount <= 0 && _isAutoStopTimer)
            {
                StopTimer();
                OnTimerExpired();
            }
        }

        // PORTED_RVA: 0x4cdf150
        protected double GetEndEventTs()
        {
            return _timerResourcesWatcher.GetEndEventTs();
        }

        // PORTED_RVA: 0x4cde8a8
        protected bool IsTimerStarted()
        {
            return _timerResourcesWatcher.IsTimerStarted();
        }

        // PORTED_RVA: 0x4cdee88
        protected bool IsTimerShowed()
        {
            return _timerResourcesWatcher.IsTimerShowed();
        }

        // PORTED_RVA: 0x4cdf1f4
        public virtual void OnTimerExpired()
        {
        }

        // PORTED_RVA: 0x4cdf038
        private void DrawTimer(int seconds)
        {
            _container.TimerText.text = TextHelper.ParsTimeDigitsFull(seconds < 0 ? 0 : seconds);
        }

        // PORTED_RVA: 0x4cdef2c
        private int GetTimerAmount()
        {
            if (!_isTimerStarted)
            {
                return _penalty.GetResourceAmount();
            }
            return (int)(GetEndEventTs() - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4cde698
        protected string GetPointsText()
        {
            int current = (int)_currentChestAmount.Generate(_manager.Player, _args);
            int max = (int)_maxChestAmount.Generate(_manager.Player, _args);
            return string.Format("{0}/{1}", current, max);
        }

        // PORTED_RVA: 0x4cdf1f8
        public virtual void Dispose()
        {
            _args.Clear();
            _penalty.Dispose();
            _timerResourcesWatcher.Detach();
        }
    }
}
