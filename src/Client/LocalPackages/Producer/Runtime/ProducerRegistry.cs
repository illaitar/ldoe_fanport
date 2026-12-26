// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerRegistry
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerRegistry
    {
        private static readonly IReadOnlyList<ProducerRun> Empty = Array.Empty<ProducerRun>();
        private readonly Dictionary<ProducerHandle, ProducerRun> _runs = new Dictionary<ProducerHandle, ProducerRun>();
        private readonly Dictionary<string, List<ProducerRun>> _byDescription = new Dictionary<string, List<ProducerRun>>();
        private readonly Dictionary<ProducerScope, List<ProducerRun>> _byScope = new Dictionary<ProducerScope, List<ProducerRun>>();
        private readonly Dictionary<ProducerScope, Action> _scopeSubscriptions = new Dictionary<ProducerScope, Action>();
        private readonly Action<ProducerScope> _scopeEnded;
        private long _lastId;

        // PORTED_RVA: 0x5f0b690
        public ProducerRegistry(Action<ProducerScope> scopeEnded)
        {
            _scopeEnded = scopeEnded;
        }

        // PORTED_RVA: 0x5f0b828
        public ProducerRun Register(string descriptionId, Producer producer, ProducerScope scope)
        {
            _lastId++;
            ProducerRun run = new ProducerRun(new ProducerHandle(_lastId), descriptionId, producer, scope);
            _runs.Add(run.Handle, run);
            AddToDescriptionIndex(run);
            WatchScope(scope);
            AddToScopeIndex(run);
            return run;
        }

        // PORTED_RVA: 0x5f0bd9c
        public void Release(ProducerRun run)
        {
            if (run == null || !IsLive(run.Handle))
                return;

            RemoveFromDescriptionIndex(run);
            RemoveFromScopeIndex(run);
            _runs.Remove(run.Handle);
        }

        // PORTED_RVA: 0x5f0be2c
        public bool IsLive(ProducerHandle handle)
        {
            return handle.IsValid && _runs.ContainsKey(handle);
        }

        // PORTED_RVA: 0x5f0c0d0
        public ProducerRun Find(ProducerHandle handle)
        {
            if (!handle.IsValid)
                return null;

            return _runs.TryGetValue(handle, out ProducerRun run) ? run : null;
        }

        // PORTED_RVA: 0x5f0c15c
        public ProducerRun Find(string descriptionId, ProducerScope scope)
        {
            if (descriptionId == null)
                return null;

            if (!_byDescription.TryGetValue(descriptionId, out List<ProducerRun> runs))
                return null;

            foreach (ProducerRun run in runs)
            {
                if (run.Scope == scope)
                    return run;
            }

            return null;
        }

        // PORTED_RVA: 0x5f0c2ec
        public IReadOnlyList<ProducerRun> RunsOf(string descriptionId)
        {
            if (descriptionId != null && _byDescription.TryGetValue(descriptionId, out List<ProducerRun> runs))
                return runs;

            return Empty;
        }

        // PORTED_RVA: 0x5f0c394
        public IReadOnlyList<ProducerRun> RunsIn(ProducerScope scope)
        {
            if (scope != null && _byScope.TryGetValue(scope, out List<ProducerRun> runs))
                return runs;

            return Empty;
        }

        // PORTED_RVA: 0x5f0c43c
        public RunningProducers ProducersOf(string descriptionId)
        {
            if (descriptionId == null)
                return default;

            _byDescription.TryGetValue(descriptionId, out List<ProducerRun> runs);
            return new RunningProducers(runs);
        }

        // PORTED_RVA: 0x5f0c4cc
        public void CollectAll(List<ProducerRun> destination)
        {
            foreach (ProducerRun run in _runs.Values)
                destination.Add(run);
        }

        // PORTED_RVA: 0x5f0c688
        public void Clear()
        {
            foreach (KeyValuePair<ProducerScope, Action> kvp in _scopeSubscriptions)
                kvp.Key.Ended -= kvp.Value;

            _runs.Clear();
            _byDescription.Clear();
            _byScope.Clear();
            _scopeSubscriptions.Clear();
        }

        // PORTED_RVA: 0x5f0b974
        private void AddToDescriptionIndex(ProducerRun run)
        {
            if (!_byDescription.TryGetValue(run.DescriptionId, out List<ProducerRun> list))
            {
                list = new List<ProducerRun>();
                _byDescription[run.DescriptionId] = list;
            }

            list.Add(run);
        }

        // PORTED_RVA: 0x5f0bea4
        private void RemoveFromDescriptionIndex(ProducerRun run)
        {
            if (run.DescriptionId == null)
                return;

            if (!_byDescription.TryGetValue(run.DescriptionId, out List<ProducerRun> list))
                return;

            list.Remove(run);
            if (list.Count == 0)
                _byDescription.Remove(run.DescriptionId);
        }

        // PORTED_RVA: 0x5f0bc44
        private void AddToScopeIndex(ProducerRun run)
        {
            if (!_byScope.TryGetValue(run.Scope, out List<ProducerRun> list))
            {
                list = new List<ProducerRun>();
                _byScope[run.Scope] = list;
            }

            list.Add(run);
        }

        // PORTED_RVA: 0x5f0bf88
        private void RemoveFromScopeIndex(ProducerRun run)
        {
            if (!_byScope.TryGetValue(run.Scope, out List<ProducerRun> list))
                return;

            list.Remove(run);
            if (list.Count != 0)
                return;

            _byScope.Remove(run.Scope);
            if (_scopeSubscriptions.TryGetValue(run.Scope, out Action handler))
            {
                run.Scope.Ended -= handler;
                _scopeSubscriptions.Remove(run.Scope);
            }
        }

        // PORTED_RVA: 0x5f0bacc
        private void WatchScope(ProducerScope scope)
        {
            if (_scopeSubscriptions.ContainsKey(scope))
                return;

            void Handler() => _scopeEnded(scope);
            _scopeSubscriptions[scope] = Handler;
            scope.Ended += Handler;
        }
    }
}
