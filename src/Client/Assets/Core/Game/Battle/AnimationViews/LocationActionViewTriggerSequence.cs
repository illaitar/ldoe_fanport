// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.LocationActionViewTriggerSequence
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews
{
    public class LocationActionViewTriggerSequence
    {
        private global::System.Collections.Generic.Queue<global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger> _triggersQueue;
        private global::System.Collections.Generic.SortedList<float, global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger> _triggersList;
        private bool _started;
        private float _elapsedTime;

        // PORTED_RVA: 0x4a4d27c
        public LocationActionViewTriggerSequence()
        {
            _triggersQueue = new global::System.Collections.Generic.Queue<global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger>();
            _triggersList = new global::System.Collections.Generic.SortedList<float, global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger>();
        }

        // PORTED_RVA: 0x4a4d358
        public void Add(float time, global::System.Action action)
        {
            global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger trigger =
                new global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger(time, action);
            if (_started)
            {
                throw new global::System.Exception("You cannot add new elements after Update() call");
            }
            _triggersList.Add(trigger.Time, trigger);
        }

        // PORTED_RVA: 0x4a4d454
        public void Update(float delta)
        {
            _elapsedTime += delta;
            if (!_started)
            {
                _started = true;
                FillQueue();
            }

            if (_triggersQueue.Count > 0 && _elapsedTime >= _triggersQueue.Peek().Time)
            {
                _triggersQueue.Dequeue().Call();
            }
        }

        // PORTED_RVA: 0x4a4d550
        private void FillQueue()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<float, global::Assets.Core.Game.Battle.AnimationViews.LocationActionViewTrigger> pair in _triggersList)
            {
                _triggersQueue.Enqueue(pair.Value);
            }
        }
    }
}
