// PORTED_CLASS: Assets.Core.Models.Users.LocalTimers.LocalTimersStorage
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Users.LocalTimers
{
    public sealed class LocalTimersStorage : PlayerStorageContainer<ILocalTimer>
    {
        private readonly EntityContext _context;

        // PORTED_RVA: 0x6085454
        public event Action<ILocalTimer> TimerAdded = delegate { };

        // PORTED_RVA: 0x60855b4
        public event Action<ILocalTimer> TimerRemoved = delegate { };

        // PORTED_RVA: 0x6085714
        public event Action<ILocalTimer> TimerCompleted = delegate { };

        // PORTED_RVA: 0x6085418
        public IReadOnlyDictionary<string, ILocalTimer> LocalTimers => Repository;

        // PORTED_RVA: 0x6085874
        public LocalTimersStorage(EntityContext context)
            : base(context.Player.PlayerStorages.GetModel("local_timers"))
        {
            _context = context;
        }

        // PORTED_RVA: 0x6085afc
        protected override void OnInit()
        {
            foreach (ILocalTimer item in Repository.Values.Where(localTimer => localTimer.IsCompleted && localTimer.Autorelease).ToList())
            {
                ReleaseTimer(item.Id);
            }
            foreach (ILocalTimer value in Repository.Values)
            {
                value.Completed += OnTimerCompleted;
            }
        }

        // PORTED_RVA: 0x60862e8
        public IObserverLocalTimer RentObserverTimer(string id, string globalTimerId, bool autorelease = false)
        {
            if (TryGetTimer(id, out IObserverLocalTimer localTimer))
            {
                return localTimer;
            }
            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                ["type"] = "observer",
                ["autorelease"] = autorelease
            };
            IObserverLocalTimer timer = (IObserverLocalTimer)GetOrCreateItem(id, initNode);
            timer.Reset(globalTimerId);
            timer.Completed += OnTimerCompleted;
            CallTimerAdded(timer);
            return timer;
        }

        // PORTED_RVA: 0x6086600
        public IFixedLocalTimer RentFixedTimer(string id, double duration, bool autorelease = false)
        {
            if (TryGetTimer(id, out IFixedLocalTimer localTimer))
            {
                return localTimer;
            }
            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                ["type"] = "fixed",
                ["autorelease"] = autorelease
            };
            IFixedLocalTimer timer = (IFixedLocalTimer)GetOrCreateItem(id, initNode);
            timer.Reset(duration);
            timer.Completed += OnTimerCompleted;
            CallTimerAdded(timer);
            return timer;
        }

        // PORTED_RVA: 0x60868f8
        public bool TryGetTimer(string id, out ILocalTimer localTimer)
        {
            return TryGetTimer<ILocalTimer>(id, out localTimer);
        }

        // PORTED_RVA: 0x672cdd0
        public bool TryGetTimer<T>(string id, out T localTimer) where T : ILocalTimer
        {
            if (Repository.TryGetValue(id, out ILocalTimer value))
            {
                localTimer = (T)value;
                return true;
            }
            localTimer = default;
            return false;
        }

        // PORTED_RVA: 0x60861a0
        public void ReleaseTimer(string id)
        {
            if (RemoveItem(id, out ILocalTimer item))
            {
                item.Completed -= OnTimerCompleted;
                CallTimerRemoved(item);
            }
        }

        // PORTED_RVA: 0x60865e0
        private void CallTimerAdded(ILocalTimer createdTimer)
        {
            TimerAdded(createdTimer);
        }

        // PORTED_RVA: 0x6086958
        private void CallTimerRemoved(ILocalTimer removedTimer)
        {
            TimerRemoved(removedTimer);
        }

        // PORTED_RVA: 0x6086978
        private void OnTimerCompleted(ILocalTimer completedTimer)
        {
            TimerCompleted(completedTimer);
            if (completedTimer.Autorelease)
            {
                ReleaseTimer(completedTimer.Id);
            }
        }

        // PORTED_RVA: 0x6086ac0
        protected override ILocalTimer CreateItem(string id, IDictionary<string, object> initNode)
        {
            return FactoryManager.Factory.Build<ILocalTimer>(initNode.GetString("type", string.Empty), id, _context, initNode);
        }
    }
}
