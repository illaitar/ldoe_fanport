// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerInstanceEvents
using System;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerInstanceEvents
    {
        private readonly Producer _owner;
        private readonly ProducerEventSlot<Action<Producer>> _completed = new ProducerEventSlot<Action<Producer>>();
        private readonly ProducerEventSlot<Action<Producer>> _failed = new ProducerEventSlot<Action<Producer>>();
        private readonly ProducerEventSlot<Action<Producer>> _stopped = new ProducerEventSlot<Action<Producer>>();
        private readonly ProducerEventSlot<Action<Producer, ProducerTask>> _taskStarted = new ProducerEventSlot<Action<Producer, ProducerTask>>();
        private readonly ProducerEventSlot<Action<Producer, ProducerTask>> _taskCompleted = new ProducerEventSlot<Action<Producer, ProducerTask>>();
        private readonly ProducerEventSlot<Action<Producer, ProducerTask>> _taskFailed = new ProducerEventSlot<Action<Producer, ProducerTask>>();
        private readonly ProducerEventSlot<Action<Producer, ProducerTask>> _taskStateChanged = new ProducerEventSlot<Action<Producer, ProducerTask>>();
        private readonly Action<ProducerTask> _onTaskStarted;
        private readonly Action<ProducerTask> _onTaskCompleted;
        private readonly Action<ProducerTask> _onTaskFailed;
        private readonly Action<ProducerTask, ProducerTaskState> _onTaskStateChanged;

        // PORTED_RVA: 0x5d9ced4
        public ProducerInstanceEvents(Producer owner)
        {
            _owner = owner;
            _onTaskStarted = HandleTaskStarted;
            _onTaskCompleted = HandleTaskCompleted;
            _onTaskFailed = HandleTaskFailed;
            _onTaskStateChanged = HandleTaskStateChanged;
        }

        public event Action<Producer> Completed
        {
            // PORTED_RVA: 0x5d9d1b0
            add => _completed.Add(value);
            // PORTED_RVA: 0x5d9d208
            remove => _completed.Remove(value);
        }

        public event Action<Producer> Failed
        {
            // PORTED_RVA: 0x5d9d260
            add => _failed.Add(value);
            // PORTED_RVA: 0x5d9d2b8
            remove => _failed.Remove(value);
        }

        public event Action<Producer> Stopped
        {
            // PORTED_RVA: 0x5d9d310
            add => _stopped.Add(value);
            // PORTED_RVA: 0x5d9d368
            remove => _stopped.Remove(value);
        }

        public event Action<Producer, ProducerTask> TaskStarted
        {
            // PORTED_RVA: 0x5d9d3c0
            add => _taskStarted.Add(value);
            // PORTED_RVA: 0x5d9d418
            remove => _taskStarted.Remove(value);
        }

        public event Action<Producer, ProducerTask> TaskCompleted
        {
            // PORTED_RVA: 0x5d9d470
            add => _taskCompleted.Add(value);
            // PORTED_RVA: 0x5d9d4c8
            remove => _taskCompleted.Remove(value);
        }

        public event Action<Producer, ProducerTask> TaskFailed
        {
            // PORTED_RVA: 0x5d9d520
            add => _taskFailed.Add(value);
            // PORTED_RVA: 0x5d9d578
            remove => _taskFailed.Remove(value);
        }

        public event Action<Producer, ProducerTask> TaskStateChanged
        {
            // PORTED_RVA: 0x5d9d5d0
            add => _taskStateChanged.Add(value);
            // PORTED_RVA: 0x5d9d628
            remove => _taskStateChanged.Remove(value);
        }

        // PORTED_RVA: 0x5d9d680
        public void Follow(ProducerTask task)
        {
            task.OnStarted += _onTaskStarted;
            task.OnCompleted += _onTaskCompleted;
            task.OnFailed += _onTaskFailed;
            task.OnStateChanged += _onTaskStateChanged;
        }

        // PORTED_RVA: 0x5d9d6e0
        public void RaiseCompleted()
        {
            Raise(_completed, nameof(Completed));
        }

        // PORTED_RVA: 0x5d9d8c8
        public void RaiseFailed()
        {
            Raise(_failed, nameof(Failed));
        }

        // PORTED_RVA: 0x5d9d908
        public void RaiseStopped()
        {
            Raise(_stopped, nameof(Stopped));
        }

        // PORTED_RVA: 0x5d9d948
        private void HandleTaskStarted(ProducerTask task)
        {
            Raise(_taskStarted, nameof(TaskStarted), task);
        }

        // PORTED_RVA: 0x5d9db48
        private void HandleTaskCompleted(ProducerTask task)
        {
            Raise(_taskCompleted, nameof(TaskCompleted), task);
        }

        // PORTED_RVA: 0x5d9db90
        private void HandleTaskFailed(ProducerTask task)
        {
            Raise(_taskFailed, nameof(TaskFailed), task);
        }

        // PORTED_RVA: 0x5d9dbd8
        private void HandleTaskStateChanged(ProducerTask task, ProducerTaskState state)
        {
            Raise(_taskStateChanged, nameof(TaskStateChanged), task);
        }

        // PORTED_RVA: 0x5d9d720
        private void Raise(ProducerEventSlot<Action<Producer>> slot, string eventName)
        {
            Delegate[] handlers = slot.Snapshot();
            for (int i = 0; i < handlers.Length; i++)
            {
                try
                {
                    ((Action<Producer>)handlers[i])(_owner);
                }
                catch (Exception)
                {
                }
            }
        }

        // PORTED_RVA: 0x5d9d990
        private void Raise(ProducerEventSlot<Action<Producer, ProducerTask>> slot, string eventName, ProducerTask task)
        {
            Delegate[] handlers = slot.Snapshot();
            for (int i = 0; i < handlers.Length; i++)
            {
                try
                {
                    ((Action<Producer, ProducerTask>)handlers[i])(_owner, task);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
