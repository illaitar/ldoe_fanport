// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBranchSet
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerBranchSet
    {
        private sealed class Run
        {
            // PORTED_RVA: 0x5d87e40
            public ProducerBranchPort Port { get; }

            // PORTED_RVA: 0x5d87e54
            public ProducerBranchRun Branch { get; }

            // PORTED_RVA: 0x5d87e5c
            public bool Passed { get; set; }

            // PORTED_RVA: 0x5d87ba4
            public Run(ProducerBranchPort port, ProducerBranchRun branch)
            {
                Port = port;
                Branch = branch;
            }
        }

        private readonly Producer _producer;
        private readonly ProducerTask _owner;
        private readonly ProducerBranchPorts _ports;
        private readonly List<Run> _runs = new List<Run>();
        private readonly List<FlowPort> _passed = new List<FlowPort>();
        private readonly List<FlowPort> _retired = new List<FlowPort>();
        private readonly Action _onScopeEnded;
        private readonly Action<ProducerBranchRun> _onDrained;
        private readonly Action _onPassed;
        private ProducerScope _scope;
        private ProducerObjectiveBinding _binding;
        private ProducerBranchRun _body;

        // PORTED_RVA: 0x5d86a30
        public bool IsOpen { get; private set; }

        // PORTED_RVA: 0x5d86a40
        public ProducerScope Scope => _scope;

        // PORTED_RVA: 0x5d867ec
        public ProducerBranchSet(Producer producer, ProducerTask owner, ProducerBranchPorts ports, Action onPassed = null)
        {
            _producer = producer;
            _owner = owner;
            _ports = ports ?? ProducerBranchPorts.None;
            _onScopeEnded = Close;
            _onDrained = OnDrained;
            _onPassed = onPassed;
        }

        // PORTED_RVA: 0x5d86a48
        public void Open(ProducerScope scope, ProducerObjectiveBinding binding, Func<ProducerBranchPort, bool> filter = null)
        {
            if (IsOpen)
                return;

            IsOpen = true;
            _scope = scope;
            _binding = binding;

            if (scope == null || !scope.IsAlive)
                return;

            scope.Ended += _onScopeEnded;
            foreach (ProducerBranchPort port in _ports.All)
            {
                if (port.Kind == ProducerBranchKind.OnExit)
                    continue;

                if (filter != null && !filter(port))
                    continue;

                ProducerBranchRun run = Start(port);
                if (!IsOpen)
                    break;

                if (port.Kind == ProducerBranchKind.Body)
                    _body = run;
            }
        }

        // PORTED_RVA: 0x5d87004
        public bool HasRun(FlowPort port)
        {
            foreach (Run run in _runs)
            {
                if (run.Port.Port.Equals(port))
                    return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5d8718c
        public IReadOnlyList<FlowPort> Collect()
        {
            Harvest();
            if (_passed.Count == 0)
                return Array.Empty<FlowPort>();

            FlowPort[] result = _passed.ToArray();
            _passed.Clear();
            return result;
        }

        // PORTED_RVA: 0x5d874a8
        public void Refill()
        {
            if (!IsOpen || _scope == null || !_scope.IsAlive)
                return;

            IReadOnlyList<ProducerBranchPort> all = _ports.All;
            for (int i = 0; i < all.Count; i++)
            {
                ProducerBranchPort port = all[i];
                if (!port.Repeats || HasRun(port.Port) || _retired.Contains(port.Port))
                    continue;

                Start(port);
                if (!IsOpen)
                    return;
            }
        }

        // PORTED_RVA: 0x5d87694
        public void Tick()
        {
            Collect();
            Refill();
        }

        // PORTED_RVA: 0x5d876ac
        public void Retire(Func<ProducerBranchRun, bool> predicate)
        {
            List<ProducerBranchRun> toStop = null;
            for (int i = _runs.Count - 1; i >= 0; i--)
            {
                Run run = _runs[i];
                if (!predicate(run.Branch))
                    continue;

                _runs.RemoveAt(i);
                if (!_retired.Contains(run.Port.Port))
                    _retired.Add(run.Port.Port);

                if (toStop == null)
                    toStop = new List<ProducerBranchRun>();

                toStop.Add(run.Branch);
            }

            if (toStop != null)
            {
                foreach (ProducerBranchRun branch in toStop)
                    _producer?.StopBranch(branch);
            }
        }

        // PORTED_RVA: 0x5d87a00
        public void Close()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            Harvest();

            ProducerScope scope = _scope;
            _scope = null;
            _body = null;

            if (scope != null)
                scope.Ended -= _onScopeEnded;

            Run[] runs = _runs.ToArray();
            _runs.Clear();

            for (int i = runs.Length - 1; i >= 0; i--)
                _producer?.StopBranch(runs[i].Branch);

            if (_ports.Has(ProducerBranchKind.OnExit) && _producer != null)
                _producer.RunFinalizerBranch(_owner, ProducerBranchPorts.OnExitFlowPort, _binding);
        }

        // PORTED_RVA: 0x5d86e78
        private ProducerBranchRun Start(ProducerBranchPort port)
        {
            if (_producer == null)
                return null;

            ProducerBranchRun watched = port.Kind == ProducerBranchKind.Watcher ? _body : null;
            ProducerBranchRun run = _producer.StartBranch(_owner, port.Port, _scope, _binding, watched);
            if (run == null)
                return null;

            if (!IsOpen)
            {
                _producer.StopBranch(run);
                return null;
            }

            _runs.Add(new Run(port, run));
            if (_producer.HasActiveTasksIn(run.Branch, -1))
                run.Drained = _onDrained;

            return run;
        }

        // PORTED_RVA: 0x5d87bf4
        private void OnDrained(ProducerBranchRun branch)
        {
            if (!IsOpen)
                return;

            int index = 0;
            while (index < _runs.Count && _runs[index].Branch != branch)
                index++;

            if (index == _runs.Count)
                return;

            Run run = _runs[index];
            _passed.Add(run.Port.Port);

            if (!run.Port.Repeats)
            {
                run.Passed = true;
                _onPassed?.Invoke();
                return;
            }

            _runs.RemoveAt(index);
            _producer.StopBranch(branch);
            _onPassed?.Invoke();

            if (!IsOpen || _scope == null || !_scope.IsAlive)
                return;

            if (!HasRun(run.Port.Port))
                Start(run.Port);
        }

        // PORTED_RVA: 0x5d872ac
        private void Harvest()
        {
            if (_producer == null)
                return;

            for (int i = 0; i < _runs.Count; i++)
            {
                Run run = _runs[i];
                if (!run.Branch.IsRunning)
                {
                    _runs.RemoveAt(i);
                    i--;
                    continue;
                }

                if (run.Passed)
                    continue;

                if (_producer.HasActiveTasksIn(run.Branch.Branch, -1))
                    continue;

                _passed.Add(run.Port.Port);
                if (run.Port.Repeats)
                {
                    _runs.RemoveAt(i);
                    _producer.StopBranch(run.Branch);
                    i--;
                }
                else
                {
                    run.Passed = true;
                }
            }
        }
    }
}
