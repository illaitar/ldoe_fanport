// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.TimerPeriodCompletionChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocalTimers;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class TimerPeriodCompletionChecker : BaseCoreController, IPeriodCompletionChecker, IController
    {
        private readonly EntityContext _context;
        private readonly string _localTimerId;
        private readonly string _globalTimerId;
        private readonly IDebugLogger _logger;
        private IObserverLocalTimer _localTimer;

        public bool HasPeriodBoundary
        {
            // PORTED_RVA: 0x5e16f34
            get => true;
        }

        // PORTED_RVA: 0x5e13d1c
        public TimerPeriodCompletionChecker(EntityContext context, string localTimerId, string globalTimerId, IDebugLogger logger)
        {
            _context = context;
            _localTimerId = localTimerId;
            _globalTimerId = globalTimerId;
            _logger = logger;
        }

        // PORTED_RVA: 0x5e16f3c
        protected override void OnActivate()
        {
            _localTimer = _context.LocalTimersStorage.RentObserverTimer(_localTimerId, _globalTimerId);
        }

        // PORTED_RVA: 0x5e16f80
        public bool Check()
        {
            return _localTimer.IsCompleted;
        }

        // PORTED_RVA: 0x5e17024
        public bool HandleCompletion()
        {
            bool completed = Check();
            if (completed)
            {
                _localTimer.Reset(_globalTimerId);
            }

            return completed;
        }

        // PORTED_RVA: 0x5e170e8
        protected override void OnDeactivate()
        {
            _context.LocalTimersStorage.ReleaseTimer(_localTimer.Id);
        }
    }
}
