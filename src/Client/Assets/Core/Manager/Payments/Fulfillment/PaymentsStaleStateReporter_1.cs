// PORTED_CLASS: Assets.Core.Manager.Payments.Fulfillment.PaymentsStaleStateReporter`1
using System;
using System.Collections.Generic;

namespace Assets.Core.Manager.Payments.Fulfillment
{
    public class PaymentsStaleStateReporter<TState> where TState : struct
    {
        private const float ReportPeriodSeconds = 60f;
        private readonly IContext _context;
        private readonly HashSet<TState> _allowedStates;
        private readonly Func<TState, bool> _shouldCheckAllowedStates;
        private readonly string _path;
        private float _secondsInState;
        private float _nextReportSeconds;
        private bool _crashlyticsSent;
        private TState _lastState;
        private bool _wasMonitored;

        // PORTED_RVA: 0x76f3fa4
        public PaymentsStaleStateReporter(IContext context, TState initialState, HashSet<TState> allowedStates, string path, Func<TState, bool> shouldCheckAllowedStates = null)
        {
            _context = context;
            _allowedStates = allowedStates;
            _shouldCheckAllowedStates = shouldCheckAllowedStates;
            _path = path;
            _lastState = initialState;
            _nextReportSeconds = ReportPeriodSeconds;
        }

        // PORTED_RVA: 0x76f4034
        public void Update(TState currentState, float deltaTime)
        {
            bool isMonitored = !_allowedStates.Contains(currentState) || (_shouldCheckAllowedStates != null && _shouldCheckAllowedStates(currentState));
            if (!EqualityComparer<TState>.Default.Equals(currentState, _lastState) || _wasMonitored != isMonitored)
            {
                _lastState = currentState;
                _wasMonitored = isMonitored;
                _crashlyticsSent = false;
                _secondsInState = 0f;
                _nextReportSeconds = ReportPeriodSeconds;
                return;
            }
            if (!isMonitored)
            {
                return;
            }
            _secondsInState += deltaTime;
            if (_secondsInState >= _nextReportSeconds)
            {
                _nextReportSeconds += ReportPeriodSeconds;
                _context.LogError(string.Format("{0} stale: state {1} not completed for {2:F0}s", _path, currentState, _secondsInState));
                if (!_crashlyticsSent)
                {
                    _crashlyticsSent = true;
                    _context.Model.CrashlyticsLogError(string.Format("{0} stale {1} for {2:F0}s", _path, currentState, _secondsInState), string.Empty);
                }
            }
        }
    }
}
