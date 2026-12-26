// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerEntityEventTask`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public abstract class ProducerEntityEventTask<TDescription> : ProducerEventTask<TDescription> where TDescription : ProducerEntityEventTaskDescription
    {
        // PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerEntityEventTask`1.Listener
        private sealed class Listener : IProducerEntityEventListener
        {
            private ProducerEntityEventTask<TDescription> _owner;

            // PORTED_RVA: 0x7455aa8
            public Listener(ProducerEntityEventTask<TDescription> owner)
            {
                _owner = owner;
            }

            // PORTED_RVA: 0x7455ad8
            public void Detach()
            {
                _owner = null;
            }

            // PORTED_RVA: 0x7455ae4
            public void OnEntityEvent(ProducerEntityEvent entityEvent)
            {
                _owner?.Receive(entityEvent);
            }
        }

        private readonly ProducerEntityEventKind[] _kinds;
        private ProducerEntityEvents _events;
        private Listener _listener;
        private string _trackingKey;
        private string _entityId;

        // PORTED_RVA: 0x7740e88
        protected ProducerEntityEvents Events => _events;

        // PORTED_RVA: 0x7740e5c
        protected ProducerEntityEventTask(TDescription description, IProducerContext context, params ProducerEntityEventKind[] kinds) : base(description, context)
        {
            _kinds = kinds;
        }

        // PORTED_RVA: 0x7740e90
        protected override bool Subscribe()
        {
            _events = Context?.EntityTracker?.Events;
            if (_events == null)
            {
                return false;
            }

            _trackingKey = Description.TrackingKey.Read(Values);
            _entityId = Description.EntityId.Read(Values);
            _listener = new Listener(this);
            for (int i = 0; i < _kinds.Length; i++)
            {
                _events.Subscribe(_kinds[i], _listener);
            }

            return true;
        }

        // PORTED_RVA: 0x77410e0
        protected override void Unsubscribe()
        {
            if (_events != null && _listener != null)
            {
                for (int i = 0; i < _kinds.Length; i++)
                {
                    _events.Unsubscribe(_kinds[i], _listener);
                }
            }

            if (_listener != null)
            {
                _listener.Detach();
                _listener = null;
            }
        }

        // PORTED_RVA: 0x77411a8
        protected override void OnReset()
        {
            base.OnReset();
            _events = null;
            _trackingKey = null;
            _entityId = null;
        }

        // PORTED_RVA: 0x77411fc
        protected virtual void OnEntityEvent(ProducerEntityEvent entityEvent)
        {
            if (Matches(entityEvent))
            {
                Report(entityEvent);
            }
        }

        // PORTED_RVA: 0x7741274
        protected bool Matches(ProducerEntityEvent entityEvent)
        {
            SpawnedEntity spawn = entityEvent.Spawn;
            if (!string.IsNullOrEmpty(Description.Group) && Description.Group != spawn.Group)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(_entityId) && _entityId != entityEvent.EntityId)
            {
                return false;
            }

            if (string.IsNullOrEmpty(_trackingKey))
            {
                return true;
            }

            var tracked = Context?.EntityTracker?.GetAll(_trackingKey);
            return tracked != null && spawn.Uid != null && tracked.Contains(spawn.Uid);
        }

        // PORTED_RVA: 0x7741418
        protected void Report(ProducerEntityEvent entityEvent)
        {
            Outputs.Set(Description.Id, ProducerEntityEventTaskDescription.UidOutputPort, entityEvent.Spawn.Uid);
            Outputs.Set(Description.Id, ProducerEntityEventTaskDescription.EntityOutputPort, entityEvent.EntityId);
            Outputs.Set(Description.Id, ProducerEntityEventTaskDescription.SpawnGroupOutputPort, entityEvent.Spawn.Group ?? string.Empty);
            WriteEventOutputs(entityEvent);
            Fire();
        }

        // PORTED_RVA: 0x77415d4
        protected virtual void WriteEventOutputs(ProducerEntityEvent entityEvent)
        {
        }

        // PORTED_RVA: 0x77415d8
        private void Receive(ProducerEntityEvent entityEvent)
        {
            if (TaskState == ProducerTaskState.Running)
            {
                OnEntityEvent(entityEvent);
            }
        }
    }
}
