// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBlackboardLinks
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Kefir.Blackboard;
using Kefir.Blackboard.Serialization;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerBlackboardLinks
    {
        private sealed class LiveSource : IBlackboardValues
        {
            private readonly IBlackboardValues _source;

            // PORTED_RVA: 0x5d817d8
            public bool IsLive { get; private set; } = true;

            // PORTED_RVA: 0x5d817e8
            public IReadOnlyCollection<string> Keys => _source.Keys;

            // PORTED_RVA: 0x5d81224
            public LiveSource(IBlackboardValues source)
            {
                _source = source;
            }

            // PORTED_RVA: 0x5d81888
            public bool TryGetBoxed(string key, out object value)
            {
                return _source.TryGetBoxed(key, out value);
            }

            // PORTED_RVA: 0x5d814c4
            public void Retire()
            {
                IsLive = false;
            }
        }

        private readonly IBlackboardValues _source;
        private readonly LiveSource _liveSource;
        private readonly HashSet<Blackboard> _targets = new HashSet<Blackboard>();
        private bool _frozen;

        // PORTED_RVA: 0x5d8125c
        public int Count => _targets.Count;

        // PORTED_RVA: 0x5d81130
        public ProducerBlackboardLinks(IBlackboardValues source)
        {
            _source = source;
            _liveSource = new LiveSource(source);
        }

        // PORTED_RVA: 0x5d812a4
        public bool Attach(Blackboard target)
        {
            if (target == null || _source == null || _frozen)
                return false;

            if (target.Parent is LiveSource existing && existing.IsLive && existing != _liveSource)
                return false;

            target.Parent = _liveSource;
            _targets.Add(target);
            return true;
        }

        // PORTED_RVA: 0x5d81374
        public void Freeze(IBlackboardValues frozen)
        {
            _frozen = true;
            _liveSource.Retire();

            if (_targets.Count == 0)
                return;

            Blackboard[] targets = new Blackboard[_targets.Count];
            _targets.CopyTo(targets);
            _targets.Clear();

            BlackboardTypeRegistry registry = BlackboardSerializer.Default.Registry;
            for (int i = 0; i < targets.Length; i++)
            {
                Blackboard target = targets[i];
                Materialize(target, registry);
                target.Parent = frozen;
            }
        }

        // PORTED_RVA: 0x5d814cc
        private void Materialize(Blackboard target, BlackboardTypeRegistry registry)
        {
            IReadOnlyCollection<string> inherited = target.InheritedReadKeys;
            if (inherited.Count == 0)
                return;

            List<string> keys = new List<string>(inherited);
            foreach (string key in keys)
            {
                if (target.HasLocal(key))
                    continue;

                if (_source.TryGetBoxed(key, out object value) && value != null)
                    registry.TrySetBoxed(value.GetType(), value, key, target, BlackboardScope.Persistent);
            }
        }
    }
}
