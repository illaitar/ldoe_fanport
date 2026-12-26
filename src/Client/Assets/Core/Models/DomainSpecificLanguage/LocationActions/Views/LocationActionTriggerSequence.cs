// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LocationActionTriggerSequence
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.AnimationViews;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class LocationActionTriggerSequence
    {
        private Queue<LocationActionViewTrigger> _triggersQueue;
        private SortedList<float, LocationActionViewTrigger> _triggersList;
        private bool _started;
        private float _elapsedTime;

        // PORTED_RVA: 0x4631aa4
        public LocationActionTriggerSequence()
        {
            _triggersQueue = new Queue<LocationActionViewTrigger>();
            _triggersList = new SortedList<float, LocationActionViewTrigger>();
        }

        // PORTED_RVA: 0x4631b80
        public void Add(float time, Action action)
        {
            LocationActionViewTrigger trigger = new LocationActionViewTrigger(time, action);
            if (_started)
            {
                throw new Exception("You cannot add new elements after Update() call");
            }

            float key = trigger.Time;
            while (_triggersList.ContainsKey(key))
            {
                key += 0.001f;
            }
            _triggersList.Add(key, trigger);
        }

        // PORTED_RVA: 0x4631cf0
        public void Update(float delta)
        {
            _elapsedTime += delta;
            if (!_started)
            {
                _started = true;
                FillQueue();
            }

            while (_triggersQueue.Count > 0)
            {
                if (_elapsedTime < _triggersQueue.Peek().Time)
                {
                    return;
                }
                _triggersQueue.Dequeue().Call();
            }
        }

        // PORTED_RVA: 0x4631dd8
        private void FillQueue()
        {
            foreach (KeyValuePair<float, LocationActionViewTrigger> pair in _triggersList)
            {
                _triggersQueue.Enqueue(pair.Value);
            }
        }
    }
}
