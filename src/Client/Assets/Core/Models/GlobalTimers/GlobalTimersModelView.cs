// PORTED_CLASS: Assets.Core.Models.GlobalTimers.GlobalTimersModelView
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Ecs.System;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Client.Models.Users.EventModel;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class GlobalTimersModelView
    {
        private readonly EntityContext _context;
        private readonly Dictionary<string, IGlobalTimer> _globalTimers;
        private readonly List<IGlobalTimer> _pendingGlobalTimers = new List<IGlobalTimer>();
        private readonly Dictionary<string, HashSet<Action>> _timersActivationCallbacks = new Dictionary<string, HashSet<Action>>();
        private readonly Dictionary<string, HashSet<Action>> _timersCompletionCallbacks = new Dictionary<string, HashSet<Action>>();

        // PORTED_RVA: 0x5dc5854
        public ISystem System { get; }

        // PORTED_RVA: 0x5dc585c
        public IReadOnlyDictionary<string, IGlobalTimer> GlobalTimers => _globalTimers;

        // PORTED_RVA: 0x5dc5864
        public GlobalTimersModelView(EntityContext context)
        {
            _context = context;
            _globalTimers = new Dictionary<string, IGlobalTimer>(_context.References.GlobalTimers.Count);
            CreateCommonGlobalTimers();
            CreateEventModelsGlobalTimers();
            GlobalTimersSystem system = new GlobalTimersSystem();
            system.Add(this);
            System = system;

            // PORTED_RVA: 0x5dc5ab8
            void CreateCommonGlobalTimers()
            {
                foreach (IGlobalTimerDescription timerDescription in context.References.GlobalTimers.Values)
                {
                    string id = timerDescription.Id;
                    _globalTimers.Add(id, timerDescription.CreateGlobalTimer(id, context));
                }
            }

            // PORTED_RVA: 0x5dc5d68
            void CreateEventModelsGlobalTimers()
            {
                foreach (EventModelRuleDescription ruleDescription in context.References.EventModelRules.Values)
                {
                    IGlobalTimerDescription globalTimer = ruleDescription.AvailabilityProvider.GlobalTimer;
                    if (globalTimer != null)
                    {
                        string globalTimerId = ruleDescription.AvailabilityProvider.GetGlobalTimerId(ruleDescription.Id);
                        _globalTimers.TryAdd(globalTimerId, globalTimer.CreateGlobalTimer(globalTimerId, context));
                    }
                }
            }
        }

        // PORTED_RVA: 0x5dc60ac
        public void Init()
        {
            foreach (IGlobalTimer globalTimer in _globalTimers.Values)
            {
                if (!TryCreateActiveTimer(globalTimer) && globalTimer.IsPending())
                {
                    _pendingGlobalTimers.Add(globalTimer);
                }
            }
        }

        // PORTED_RVA: 0x5dc6864
        public void Update()
        {
            for (int i = _pendingGlobalTimers.Count - 1; i >= 0; i--)
            {
                if (TryCreateActiveTimer(_pendingGlobalTimers[i]))
                {
                    _pendingGlobalTimers.RemoveAt(i);
                }
            }
        }

        // PORTED_RVA: 0x5dc6928
        public bool AddActivationCallback(string globalTimerId, Action activationCallback)
        {
            if (_globalTimers[globalTimerId].GetActivityInfo().Item1)
            {
                return false;
            }
            if (!_timersActivationCallbacks.TryGetValue(globalTimerId, out HashSet<Action> callbacks))
            {
                callbacks = new HashSet<Action>();
                _timersActivationCallbacks.Add(globalTimerId, callbacks);
            }
            return callbacks.Add(activationCallback);
        }

        // PORTED_RVA: 0x5dc6ae0
        public bool RemoveActivationCallback(string globalTimerId, Action activationCallback)
        {
            if (!_timersActivationCallbacks.TryGetValue(globalTimerId, out HashSet<Action> callbacks))
            {
                return false;
            }
            return callbacks.Remove(activationCallback);
        }

        // PORTED_RVA: 0x5dc6b88
        public bool AddCompletionCallback(string globalTimerId, Action completionCallback)
        {
            IGlobalTimer globalTimer = _globalTimers[globalTimerId];
            if (!globalTimer.Renewable && !globalTimer.GetActivityInfo().Item1)
            {
                return false;
            }
            if (!_timersCompletionCallbacks.TryGetValue(globalTimerId, out HashSet<Action> callbacks))
            {
                callbacks = new HashSet<Action>();
                _timersCompletionCallbacks.Add(globalTimerId, callbacks);
            }
            return callbacks.Add(completionCallback);
        }

        // PORTED_RVA: 0x5dc6da4
        public bool RemoveCompletionCallback(string globalTimerId, Action completionCallback)
        {
            if (!_timersCompletionCallbacks.TryGetValue(globalTimerId, out HashSet<Action> callbacks))
            {
                return false;
            }
            return callbacks.Remove(completionCallback);
        }

        // PORTED_RVA: 0x5dc6320
        private bool TryCreateActiveTimer(IGlobalTimer globalTimer)
        {
            (bool isActive, TimeSpan remaining) = globalTimer.GetActivityInfo();
            if (!isActive)
            {
                return false;
            }
            ITimer timer = _context.ModelView.Timers.BuildTimer(remaining.TotalSeconds, OnTimerCompleted, globalTimer.Renewable);
            timer.SetUserData(globalTimer.Id);
            if (_timersActivationCallbacks.TryGetValue(globalTimer.Id, out HashSet<Action> callbacks))
            {
                foreach (Action callback in callbacks)
                {
                    callback();
                }
                _timersActivationCallbacks.Remove(globalTimer.Id);
            }
            return true;
        }

        // PORTED_RVA: 0x5dc6e4c
        private void OnTimerCompleted(ITimer completedTimer)
        {
            string timerId = (string)completedTimer.UserData;
            IGlobalTimer globalTimer = _globalTimers[timerId];
            if (_timersCompletionCallbacks.TryGetValue(timerId, out HashSet<Action> callbacks))
            {
                using (callbacks.ToListFromPool(out List<Action> list))
                {
                    foreach (Action callback in list)
                    {
                        callback();
                    }
                }
            }
            if (!globalTimer.Renewable)
            {
                _timersCompletionCallbacks.Remove(timerId);
            }
            else
            {
                (_, TimeSpan remaining) = globalTimer.GetActivityInfo();
                completedTimer.Reset(remaining.TotalSeconds);
            }
        }
    }
}
