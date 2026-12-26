// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerPulse
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerPulse
    {
        private readonly struct Chain
        {
            // PORTED_RVA: 0x5f0b674
            public (int, FlowPort, int) Edge { get; }

            // PORTED_RVA: 0x5f0b688
            public ProducerBranchRun Run { get; }

            // PORTED_RVA: 0x5f0b3ac
            public Chain((int, FlowPort, int) edge, ProducerBranchRun run)
            {
                Edge = edge;
                Run = run;
            }
        }

        private readonly Producer _producer;
        private readonly ProducerFlow _flow;
        private readonly ProducerNodeSet _nodes;
        private readonly ProducerScope _chainScope;
        private readonly List<int> _decisions = new List<int>();
        private readonly ProducerBranch _entry;
        private readonly int _rootIndex;
        private readonly float _interval;
        private readonly List<(int, FlowPort, int)> _edges = new List<(int, FlowPort, int)>();
        private readonly List<Chain> _chains = new List<Chain>();
        private readonly List<ProducerBranchRun> _dropped = new List<ProducerBranchRun>();
        private float _nextPulseAt = float.NegativeInfinity;
        private bool _isOpen;
        private bool _isWalking;

        // PORTED_RVA: 0x5f0a1e8
        public ProducerPulse(Producer producer, ProducerFlow flow, ProducerNodeSet nodes, ProducerScope chainScope)
        {
            _producer = producer;
            _flow = flow;
            _nodes = nodes;
            _chainScope = chainScope;
            _rootIndex = nodes.Graph.OnPulseIndex;
            _entry = nodes.Graph.GetRootBranch(nodes.Graph.EntryIndex);
            _interval = producer.Description is IProducerBehaviorDescription behavior ? behavior.PulseInterval : 0f;

            for (int i = 0; i < nodes.Nodes.Count; i++)
            {
                if (nodes.Graph.IsPulseDecision(i))
                    _decisions.Add(i);
            }
        }

        // PORTED_RVA: 0x5f0a5b0
        public void Open()
        {
            if (!_flow.HasActiveIn(_entry, -1))
                _isOpen = true;
        }

        // PORTED_RVA: 0x5f0a5e8
        public bool TryCapture(int sourceIndex, FlowPort port, int targetIndex)
        {
            if (!_isWalking)
                return false;

            if (!_nodes.Graph.IsPulseDecision(sourceIndex) || _nodes.Graph.IsPulseDecision(targetIndex))
                return false;

            if (!EndsPulse(targetIndex))
            {
                (int, FlowPort, int) edge = (sourceIndex, port, targetIndex);
                if (!_edges.Contains(edge))
                    _edges.Add(edge);
            }

            return true;
        }

        // PORTED_RVA: 0x5f0a800
        public bool Covers(int nodeIndex)
        {
            if (_nodes.Graph.IsPulseDecision(nodeIndex))
                return true;

            for (int i = 0; i < _chains.Count; i++)
            {
                ProducerBranchRun run = _chains[i].Run;
                if (run.IsRunning && run.Branch.Contains(nodeIndex))
                    return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f0a8f4
        public void Tick()
        {
            if (!_isOpen)
            {
                if (!_flow.HasActiveIn(_entry, -1))
                    _isOpen = true;
                return;
            }

            if (!IsPulseDue())
                return;

            _flow.ResetIdleNodes(_decisions);
            _edges.Clear();

            if (_nodes.Graph.IsPulseDecision(_rootIndex))
            {
                Walk();
            }
            else if (!EndsPulse(_rootIndex))
            {
                _edges.Add((-1, FlowPort.Default, _rootIndex));
            }

            if (_producer.State != ProducerState.Running)
                return;

            StopDroppedChains();
            StartMissingChains();
        }

        // PORTED_RVA: 0x5f0a740
        private bool EndsPulse(int nodeIndex)
        {
            IProducerTaskDescription description = _nodes.Nodes[nodeIndex].Description;
            if (description is EndTaskDescription)
                return true;

            if (description is FinishTaskDescription finish)
                return string.Equals(finish.Outcome, "end", StringComparison.Ordinal);

            return false;
        }

        // PORTED_RVA: 0x5f0aafc
        private bool IsPulseDue()
        {
            IProducerClock clock = _producer.Context?.Clock;
            if (clock == null || _interval <= 0f)
                return true;

            float now = clock.Now;
            if (now < _nextPulseAt)
                return false;

            _nextPulseAt = now + _interval;
            return true;
        }

        // PORTED_RVA: 0x5f0ac54
        private void Walk()
        {
            _isWalking = true;
            _flow.RunPulseWalk(_rootIndex);
            _isWalking = false;
        }

        // PORTED_RVA: 0x5f0acd4
        private void StopDroppedChains()
        {
            _dropped.Clear();
            for (int i = _chains.Count - 1; i >= 0; i--)
            {
                Chain chain = _chains[i];
                if (!_edges.Contains(chain.Edge) || !chain.Run.IsRunning || !_flow.HasActiveIn(chain.Run.Branch, -1))
                {
                    _dropped.Add(chain.Run);
                    _chains.RemoveAt(i);
                }
            }

            for (int i = 0; i < _dropped.Count; i++)
            {
                ProducerBranchRun run = _dropped[i];
                if (run.IsRunning)
                    _flow.StopBranch(run, WithoutKeptActive(run.Branch), false);
            }

            _dropped.Clear();
        }

        // PORTED_RVA: 0x5f0af7c
        private void StartMissingChains()
        {
            for (int i = 0; i < _edges.Count; i++)
            {
                (int, FlowPort, int) edge = _edges[i];
                if (HasChain(edge))
                    continue;

                ProducerBranchRun run = _flow.StartPulseChain(edge.Item1, edge.Item2, edge.Item3, _chainScope);
                if (run != null)
                    _chains.Add(new Chain(edge, run));

                if (_producer.State != ProducerState.Running)
                    return;
            }
        }

        // PORTED_RVA: 0x5f0b2b4
        private bool HasChain((int, FlowPort, int) edge)
        {
            for (int i = 0; i < _chains.Count; i++)
            {
                if (_chains[i].Edge.Equals(edge))
                    return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f0b13c
        private ProducerBranch WithoutKeptActive(ProducerBranch branch)
        {
            if (_chains.Count == 0)
                return branch;

            bool[] copy = null;
            for (int i = 0; i < _nodes.Nodes.Count; i++)
            {
                if (branch.Contains(i) && IsActiveInKept(i))
                {
                    if (copy == null)
                        copy = CopyMask(branch);
                    copy[i] = false;
                }
            }

            return copy != null ? new ProducerBranch(copy) : branch;
        }

        // PORTED_RVA: 0x5f0b3ec
        private bool IsActiveInKept(int nodeIndex)
        {
            if (!_nodes.Nodes[nodeIndex].IsActiveInRun)
                return false;

            for (int i = 0; i < _chains.Count; i++)
            {
                if (_chains[i].Run.Branch.Contains(nodeIndex))
                    return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f0b544
        private bool[] CopyMask(ProducerBranch branch)
        {
            bool[] mask = new bool[_nodes.Nodes.Count];
            for (int i = 0; i < mask.Length; i++)
                mask[i] = branch.Contains(i);

            return mask;
        }
    }
}
