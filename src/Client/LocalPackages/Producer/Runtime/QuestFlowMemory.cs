// PORTED_CLASS: LocalPackages.Producer.Runtime.QuestFlowMemory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class QuestFlowMemory
    {
        private enum Role : byte
        {
            Flow = 0,
            Remembered = 1,
            Objective = 2,
        }

        private readonly ProducerNodeSet _nodes;
        private readonly QuestFlowRecords _records;
        private readonly Role[] _roles;
        private readonly int[] _consumed;
        private readonly int[] _loopConsumed;
        private readonly bool[] _live;
        private readonly bool[] _anew;
        private readonly bool[] _main;
        private readonly Dictionary<string, HashSet<string>> _requiredOutputs = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        // PORTED_RVA: 0x5f129c4
        public QuestFlowMemory(ProducerNodeSet nodes, QuestFlowRecords records)
        {
            if (records.Error != null)
                throw new InvalidOperationException("Saved quest flow cannot resume and was kept: " + records.Error);

            _nodes = nodes;
            _records = records;
            int count = nodes.Nodes.Count;
            _roles = new Role[count];
            _consumed = new int[count];
            _loopConsumed = new int[count];
            _live = new bool[count];
            _anew = new bool[count];

            foreach (ProducerTask task in nodes.Nodes)
            {
                if (task.Description is ProducerTaskDescription desc)
                {
                    foreach (ProducerInputBinding binding in desc.GetActiveInputBindings())
                    {
                        if (binding.Source != ProducerInputSource.NodeOutput || string.IsNullOrEmpty(binding.SourceNodeId))
                            continue;

                        if (!_requiredOutputs.TryGetValue(binding.SourceNodeId, out HashSet<string> ports))
                        {
                            ports = new HashSet<string>(StringComparer.Ordinal);
                            _requiredOutputs[binding.SourceNodeId] = ports;
                        }

                        ports.Add(binding.SourcePort);
                    }
                }
            }

            _main = CollectMainFlow(nodes);
            for (int i = 0; i < count; i++)
            {
                if (!_main[i])
                    continue;

                IProducerTaskDescription desc = nodes.Nodes[i].Description;
                if (desc is ObjectiveTaskDescription)
                    _roles[i] = Role.Objective;
                else
                    _roles[i] = QuestMainFlow.IsSkeleton(desc) ? Role.Flow : Role.Remembered;
            }
        }

        // PORTED_RVA: 0x5f13974
        public bool Arrive(ProducerTask task, ProducerTask source)
        {
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return false;

            bool anew = IsAnew(source);
            if (_roles[index] != Role.Remembered)
            {
                _anew[index] = anew;
                if (!anew)
                    return false;

                if (task.Description is LoopTaskDescription)
                    _records.TruncateLoop(task.Description.Id, _loopConsumed[index]);

                MarkLoopsAnew(index);
                return false;
            }

            string nodeId = task.Description.Id;
            int passIndex = _consumed[index];
            bool wasLive = false;

            if (!anew && passIndex < _records.PassCount(nodeId))
            {
                IReadOnlyList<string> pass = _records.GetPass(nodeId, passIndex);
                if (QuestFlowRecords.IsFinished(pass))
                {
                    _consumed[index] = passIndex + 1;
                    _live[index] = false;
                    task.PassThroughOnNextStart(
                        pass,
                        _records.GetEmissionOutputs(nodeId, passIndex),
                        _records.GetOutputs(nodeId, passIndex));
                    return false;
                }

                wasLive = true;
            }

            _records.Truncate(nodeId, passIndex);
            _records.BeginPass(nodeId);
            _consumed[index] = passIndex + 1;
            _live[index] = true;
            MarkLoopsAnew(index);

            if (!wasLive)
                return false;

            task.SetDeferredOutputs(task.Outputs.CreateSnapshot());
            return true;
        }

        // PORTED_RVA: 0x5f15000
        public void Join(ProducerTask task, ProducerTask source)
        {
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return;

            if (_roles[index] != Role.Flow)
                return;

            _anew[index] |= IsAnew(source);
            if (_anew[index])
                MarkLoopsAnew(index);
        }

        // PORTED_RVA: 0x5f150e0
        public void Emit(ProducerTask task, FlowPort port)
        {
            if (!ProducerBranchPorts.IsBranchPort(port.Name))
                SaveOutputs(task, port.Name, false);
        }

        // PORTED_RVA: 0x5f15760
        public void Finish(ProducerTask task, string completion)
        {
            SaveOutputs(task, completion, true);
        }

        // PORTED_RVA: 0x5f15290
        private void SaveOutputs(ProducerTask task, string token, bool finished)
        {
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return;

            if (_roles[index] == Role.Objective && !task.ReplaysSavedOutcome)
                MarkLoopsAnew(index);

            if (_roles[index] != Role.Remembered || !_live[index])
                return;

            string nodeId = task.Description.Id;
            _requiredOutputs.TryGetValue(nodeId, out HashSet<string> requiredOutputs);
            IDictionary<string, object> captured = task.Outputs.CaptureForNode(nodeId, requiredOutputs);

            if (finished)
                _records.FinishPassOwned(nodeId, token, captured);
            else
                _records.RecordOwned(nodeId, token, captured);
        }

        // PORTED_RVA: 0x5f15d88
        public void Forget(ProducerBranch region)
        {
            for (int i = 0; i < _roles.Length; i++)
            {
                if (!region.Contains(i))
                    continue;

                string nodeId = _nodes.Nodes[i].Description.Id;
                _records.Truncate(nodeId, 0);
                _records.TruncateLoop(nodeId, 0);
                _consumed[i] = 0;
                _loopConsumed[i] = 0;
                _live[i] = false;
                _anew[i] = false;
            }
        }

        // PORTED_RVA: 0x5f16070
        public bool HasSavedLoopDecision(ProducerTask task)
        {
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return false;

            if (!_main[index])
                return false;

            return _loopConsumed[index] < _records.LoopDecisionCount(task.Description.Id);
        }

        // PORTED_RVA: 0x5f162e8
        public bool TryReplayLoopDecision(ProducerTask task, out string decision)
        {
            decision = null;
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return false;

            if (!HasSavedLoopDecision(task))
                return false;

            string nodeId = task.Description.Id;
            int passIndex = _loopConsumed[index];
            _loopConsumed[index] = passIndex + 1;
            decision = _records.GetLoopDecision(nodeId, passIndex);
            return true;
        }

        // PORTED_RVA: 0x5f16584
        public void RecordLoopDecision(ProducerTask task, string decision)
        {
            if (!_nodes.TryGetOwnedIndex(task, out int index))
                return;

            if (!_main[index])
                return;

            string nodeId = task.Description.Id;
            _records.TruncateLoop(nodeId, _loopConsumed[index]);
            _records.RecordLoopDecision(nodeId, decision);
            _loopConsumed[index]++;
            _anew[index] = true;
            MarkLoopsAnew(index);
        }

        // PORTED_RVA: 0x5f13fc8
        private void MarkLoopsAnew(int nodeIndex)
        {
            CompiledProducerGraph graph = _nodes.Graph;
            if (graph == null || !_main[nodeIndex])
                return;

            for (int i = 0; i < _roles.Length; i++)
            {
                if (i == nodeIndex || !_main[i])
                    continue;

                if (_nodes.Nodes[i].Description is LoopTaskDescription
                    && graph.GetBranch(i, LoopTaskDescription.BodyFlowPort).Contains(nodeIndex))
                {
                    _records.TruncateLoop(_nodes.Nodes[i].Description.Id, _loopConsumed[i]);
                    _anew[i] = true;
                }
            }
        }

        // PORTED_RVA: 0x5f13d20
        private bool IsAnew(ProducerTask source)
        {
            if (source == null || !_nodes.TryGetOwnedIndex(source, out int index))
                return false;

            Role role = _roles[index];
            if (role == Role.Objective)
                return !source.ReplaysSavedOutcome;

            return role == Role.Remembered ? _live[index] : _anew[index];
        }

        // PORTED_RVA: 0x5f135dc
        private static bool[] CollectMainFlow(ProducerNodeSet nodes)
        {
            int count = nodes.Nodes.Count;
            bool[] main = new bool[count];
            CompiledProducerGraph graph = nodes.Graph;
            if (graph == null)
                return main;

            Stack<int> stack = new Stack<int>();
            stack.Push(graph.EntryIndex);
            while (stack.Count > 0)
            {
                int index = stack.Pop();
                if (index < 0 || index >= count || main[index])
                    continue;

                main[index] = true;
                bool isLoop = nodes.Nodes[index].Description is LoopTaskDescription;
                int outgoingCount = graph.GetOutgoingCount(index);
                for (int i = 0; i < outgoingCount; i++)
                {
                    if (isLoop || !ProducerBranchPorts.IsBranchPort(graph.GetOutgoingPort(index, i).Name))
                        stack.Push(graph.GetOutgoingTargetIndex(index, i));
                }
            }

            return main;
        }
    }
}
