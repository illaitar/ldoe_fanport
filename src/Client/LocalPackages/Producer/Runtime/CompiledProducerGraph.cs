// PORTED_CLASS: LocalPackages.Producer.Runtime.CompiledProducerGraph
using System;
using System.Collections;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Runtime
{
    public sealed class CompiledProducerGraph
    {
        private readonly struct FlowEdgeEntry
        {
            // PORTED_RVA: 0x5c2de68
            public FlowPort Port { get; }

            // PORTED_RVA: 0x5c2de70
            public string TargetId { get; }

            // PORTED_RVA: 0x5c2de78
            public int TargetIndex { get; }

            // PORTED_RVA: 0x5c2db74
            public FlowEdgeEntry(FlowPort port, string targetId, int targetIndex)
            {
                Port = port;
                TargetId = targetId;
                TargetIndex = targetIndex;
            }
        }

        private sealed class OutgoingTargets : IReadOnlyList<string>, IEnumerable<string>, IEnumerable, IReadOnlyCollection<string>
        {
            private readonly FlowEdgeEntry[] _edges;
            private readonly int _firstEdge;

            // PORTED_RVA: 0x5c2de80
            public int Count { get; }

            // PORTED_RVA: 0x5c2de88
            public string this[int index]
            {
                get
                {
                    if (index < 0 || index >= Count)
                        throw new ArgumentOutOfRangeException("index");

                    return _edges[_firstEdge + index].TargetId;
                }
            }

            // PORTED_RVA: 0x5c2d510
            public OutgoingTargets(FlowEdgeEntry[] edges, int firstEdge, int count)
            {
                _edges = edges;
                _firstEdge = firstEdge;
                Count = count;
            }

            // PORTED_RVA: 0x5c2df1c
            public IEnumerator<string> GetEnumerator()
            {
                for (int i = 0; i < Count; i++)
                    yield return this[i];
            }

            // PORTED_RVA: 0x5c2dfb0
            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        private const int PortLookupThreshold = 8;
        private readonly string[] _nodeIds;
        private readonly Dictionary<string, int> _nodeIndexById;
        private readonly FlowEdgeEntry[] _edges;
        private readonly int[] _firstEdgeByNode;
        private readonly int[] _edgeCountByNode;
        private readonly Dictionary<FlowPort, int>[] _edgeIndexByPort;
        private Dictionary<int, IReadOnlyList<string>> _outgoingTargetsBySource;
        private Dictionary<(int sourceIndex, FlowPort port), bool[]> _branchReachability;
        private Dictionary<int, bool[]> _rootBranchReachability;
        private int _entryIndex = -1;
        private IReadOnlyList<int> _watcherIndices = Array.Empty<int>();
        private int _onCompletedIndex = -1;
        private int _onStoppedIndex = -1;
        private int _onAnyOutcomeIndex = -1;
        private int _onPulseIndex = -1;
        private bool[] _pulseDecisionNodes;
        private int[] _inDegreeByNode;
        private bool[] _watcherBranchNodes;
        private bool[][] _rootWatcherBranches = Array.Empty<bool[]>();
        private readonly List<int> _resumeEntryIndices = new List<int>();

        // PORTED_RVA: 0x5c2873c
        public IReadOnlyList<int> ResumeEntryIndices => _resumeEntryIndices;

        // PORTED_RVA: 0x5c28744
        public int EntryIndex => _entryIndex;

        // PORTED_RVA: 0x5c2874c
        public IReadOnlyList<int> WatcherIndices => _watcherIndices;

        // PORTED_RVA: 0x5c28754
        public int OnCompletedIndex => _onCompletedIndex;

        // PORTED_RVA: 0x5c2875c
        public int OnStoppedIndex => _onStoppedIndex;

        // PORTED_RVA: 0x5c28764
        public int OnAnyOutcomeIndex => _onAnyOutcomeIndex;

        // PORTED_RVA: 0x5c2876c
        public int OnPulseIndex => _onPulseIndex;

        // PORTED_RVA: 0x5c28774
        public bool IsPulseDecision(int nodeIndex)
        {
            if (nodeIndex < 0 || _pulseDecisionNodes == null)
                return false;

            if (nodeIndex >= _nodeIds.Length)
                return false;

            return _pulseDecisionNodes[nodeIndex];
        }

        // PORTED_RVA: 0x5c28800
        public int GetInDegree(int nodeIndex)
        {
            if (nodeIndex < 0 || _inDegreeByNode == null)
                return 0;

            if (nodeIndex >= _nodeIds.Length)
                return 0;

            return _inDegreeByNode[nodeIndex];
        }

        // PORTED_RVA: 0x5c28858
        public bool IsWatcherBranchNode(int nodeIndex)
        {
            if (nodeIndex < 0 || _watcherBranchNodes == null)
                return false;

            if (nodeIndex >= _nodeIds.Length)
                return false;

            return _watcherBranchNodes[nodeIndex];
        }

        // PORTED_RVA: 0x5c288b8
        public bool TryGetRootWatcher(FlowPort port, out int rootIndex, out ProducerBranch branch)
        {
            rootIndex = -1;
            branch = default;

            if (!ProducerBranchPorts.TryGetNumber(port.Name, ProducerBranchPorts.WatcherPrefix, out int number))
                return false;

            if (number > _watcherIndices.Count)
                return false;

            rootIndex = _watcherIndices[number - 1];
            branch = new ProducerBranch(_rootWatcherBranches[number - 1]);
            return true;
        }

        // PORTED_RVA: 0x5c28b48
        public bool[] GetRootWatcherReachability(int slot)
        {
            if (slot < 0 || slot >= _rootWatcherBranches.Length)
                return null;

            return _rootWatcherBranches[slot];
        }

        // PORTED_RVA: 0x5c28b7c
        private CompiledProducerGraph(
            string[] nodeIds,
            Dictionary<string, int> nodeIndexById,
            FlowEdgeEntry[] edges,
            int[] firstEdgeByNode,
            int[] edgeCountByNode,
            Dictionary<FlowPort, int>[] edgeIndexByPort)
        {
            _nodeIds = nodeIds;
            _nodeIndexById = nodeIndexById;
            _edges = edges;
            _firstEdgeByNode = firstEdgeByNode;
            _edgeCountByNode = edgeCountByNode;
            _edgeIndexByPort = edgeIndexByPort;
        }

        // PORTED_RVA: 0x5c28d90
        public static CompiledProducerGraph Compile(IProducerDescription description)
        {
            string producerId = description.Id;
            IList<IProducerTaskDescription> tasks = description.Tasks;
            int count = tasks != null ? tasks.Count : 0;
            List<string> nodeIds = new List<string>(count);
            Dictionary<string, int> nodeIndexById = new Dictionary<string, int>(count);

            if (tasks != null)
            {
                foreach (IProducerTaskDescription task in tasks)
                {
                    string id = task != null ? task.Id : null;
                    if (string.IsNullOrEmpty(id))
                        throw new InvalidOperationException("[Producer] '" + producerId + "': у ноды пустой id");

                    if (nodeIndexById.ContainsKey(id))
                        throw new InvalidOperationException("[Producer] '" + producerId + "': id ноды '" + id + "' повторяется");

                    nodeIndexById[id] = nodeIds.Count;
                    nodeIds.Add(id);
                }
            }

            ValidateValueNodeFlow(description);

            CompiledProducerGraph graph = Build(nodeIds, description.Connections, description.Tasks);

            foreach (string resumeEntryId in ProducerPersistenceDescription.GetResumeEntries(description).Values)
            {
                if (!graph.TryGetNodeIndex(resumeEntryId, out int resumeIndex))
                    throw new InvalidOperationException("Checkpoint entry '" + resumeEntryId + "' not found");

                if (ProducerNodeSchema.IsValueNode(tasks[resumeIndex].GetType()))
                    throw new InvalidOperationException("Checkpoint cannot resume at a value node");

                graph._resumeEntryIndices.Add(resumeIndex);
            }

            string entry = description.Entry;
            if (!string.IsNullOrEmpty(entry))
            {
                if (!nodeIndexById.TryGetValue(entry, out int entryIndex))
                    throw new InvalidOperationException("[Producer] '" + producerId + "': нода Entry '" + entry + "' не найдена среди его нод");

                graph._entryIndex = entryIndex;
            }

            IList<string> watchers = description.Watchers;
            if (watchers != null && watchers.Count > 0)
            {
                List<int> watcherIndices = new List<int>(watchers.Count);
                foreach (string watcher in watchers)
                {
                    if (string.IsNullOrEmpty(watcher) || !nodeIndexById.TryGetValue(watcher, out int watcherIndex))
                        throw new InvalidOperationException("[Producer] '" + producerId + "': корень вотчера '" + watcher + "' не найден среди его нод");

                    watcherIndices.Add(watcherIndex);
                }

                graph._watcherIndices = watcherIndices;
            }

            string onCompleted = description.OnCompleted;
            if (!string.IsNullOrEmpty(onCompleted))
            {
                if (!nodeIndexById.TryGetValue(onCompleted, out int onCompletedIndex))
                    throw new InvalidOperationException("[Producer] '" + producerId + "': корень on_completed '" + onCompleted + "' не найден среди его нод");

                graph._onCompletedIndex = onCompletedIndex;
            }

            string onStopped = description.OnStopped;
            if (!string.IsNullOrEmpty(onStopped))
            {
                if (!nodeIndexById.TryGetValue(onStopped, out int onStoppedIndex))
                    throw new InvalidOperationException("[Producer] '" + producerId + "': корень on_stopped '" + onStopped + "' не найден среди его нод");

                graph._onStoppedIndex = onStoppedIndex;
            }

            string onAnyOutcome = description.OnAnyOutcome;
            if (!string.IsNullOrEmpty(onAnyOutcome))
            {
                if (!nodeIndexById.TryGetValue(onAnyOutcome, out int onAnyOutcomeIndex))
                    throw new InvalidOperationException("[Producer] '" + producerId + "': корень on_any_outcome '" + onAnyOutcome + "' не найден среди его нод");

                graph._onAnyOutcomeIndex = onAnyOutcomeIndex;
            }

            string onPulse = description is IProducerBehaviorDescription behavior ? behavior.OnPulse : null;
            if (!string.IsNullOrEmpty(onPulse))
            {
                if (!nodeIndexById.TryGetValue(onPulse, out int onPulseIndex))
                    throw new InvalidOperationException("[Producer] '" + producerId + "': корень on_pulse '" + onPulse + "' не найден среди его нод");

                graph._onPulseIndex = onPulseIndex;
                bool[] pulseDecisions = new bool[nodeIds.Count];
                foreach (string decisionId in ProducerPulsePath.CollectDecisions(description))
                {
                    pulseDecisions[nodeIndexById[decisionId]] = true;
                }

                graph._pulseDecisionNodes = pulseDecisions;
            }

            graph.ComputeInDegrees();
            graph.MarkWatcherBranches();
            return graph;
        }

        // PORTED_RVA: 0x5c2a684
        private static void ValidateValueNodeFlow(IProducerDescription description)
        {
            if (description.Tasks == null)
                return;

            HashSet<string> valueNodes = new HashSet<string>();
            foreach (IProducerTaskDescription task in description.Tasks)
            {
                if (ProducerNodeSchema.IsValueNode(task.GetType()))
                    valueNodes.Add(task.Id);
            }

            if (valueNodes.Count == 0)
                return;

            string onPulse = description is IProducerBehaviorDescription behavior ? behavior.OnPulse : null;
            string[] roots = new string[]
            {
                description.Entry,
                description.OnCompleted,
                description.OnStopped,
                description.OnAnyOutcome,
                onPulse
            };

            foreach (string root in roots)
            {
                if (valueNodes.Contains(root))
                    throw new InvalidOperationException("Value-нода '" + root + "' не может быть корнем потока");
            }

            if (description.Watchers != null)
            {
                foreach (string watcher in description.Watchers)
                {
                    if (valueNodes.Contains(watcher))
                        throw new InvalidOperationException("Value-нода '" + watcher + "' не может быть вотчером");
                }
            }

            if (description.Connections == null)
                return;

            foreach (KeyValuePair<string, IDictionary<string, string>> sourceEntry in description.Connections)
            {
                if (sourceEntry.Value == null)
                    continue;

                foreach (KeyValuePair<string, string> portEntry in sourceEntry.Value)
                {
                    if (valueNodes.Contains(sourceEntry.Key) || valueNodes.Contains(portEntry.Value))
                        throw new InvalidOperationException("Value-нода не может участвовать в потоке '" + sourceEntry.Key + "." + portEntry.Key + "' → '" + portEntry.Value + "'");
                }
            }
        }

        // PORTED_RVA: 0x5c2ca88
        public bool TryGetNodeIndex(string nodeId, out int nodeIndex)
        {
            nodeIndex = -1;
            if (string.IsNullOrEmpty(nodeId))
                return false;

            return _nodeIndexById.TryGetValue(nodeId, out nodeIndex);
        }

        // PORTED_RVA: 0x5c2d024
        public bool TryGetNext(string sourceId, FlowPort port, out string targetId)
        {
            targetId = null;
            if (!TryGetNodeIndex(sourceId, out int sourceIndex))
                return false;

            if (!TryGetEdgeIndex(sourceIndex, port, out int edgeIndex))
                return false;

            targetId = _edges[edgeIndex].TargetId;
            return true;
        }

        // PORTED_RVA: 0x5c2d26c
        public bool TryGetNextTaskIndex(int sourceIndex, FlowPort port, int taskCount, out int targetIndex)
        {
            targetIndex = -1;
            if (!TryGetEdgeIndex(sourceIndex, port, out int edgeIndex))
                return false;

            int index = _edges[edgeIndex].TargetIndex;
            if (index < 0 || index >= taskCount)
                return false;

            targetIndex = index;
            return true;
        }

        // PORTED_RVA: 0x5c2d2f8
        public IReadOnlyList<string> GetOutgoingTargets(string sourceId)
        {
            if (!TryGetNodeIndex(sourceId, out int sourceIndex))
                return Array.Empty<string>();

            int count = _edgeCountByNode[sourceIndex];
            if (count == 0)
                return Array.Empty<string>();

            if (_outgoingTargetsBySource != null && _outgoingTargetsBySource.TryGetValue(sourceIndex, out IReadOnlyList<string> cached))
                return cached;

            IReadOnlyList<string> targets = new OutgoingTargets(_edges, _firstEdgeByNode[sourceIndex], count);
            if (_outgoingTargetsBySource == null)
                _outgoingTargetsBySource = new Dictionary<int, IReadOnlyList<string>>();

            _outgoingTargetsBySource[sourceIndex] = targets;
            return targets;
        }

        // PORTED_RVA: 0x5c2d558
        public int GetOutgoingCount(int sourceIndex)
        {
            if (!IsValidNodeIndex(sourceIndex))
                return 0;

            return _edgeCountByNode[sourceIndex];
        }

        // PORTED_RVA: 0x5c2d5a8
        public int GetOutgoingTargetIndex(int sourceIndex, int outgoingOffset)
        {
            if (!IsValidNodeIndex(sourceIndex) || outgoingOffset < 0)
                return -1;

            if (outgoingOffset >= _edgeCountByNode[sourceIndex])
                return -1;

            return _edges[_firstEdgeByNode[sourceIndex] + outgoingOffset].TargetIndex;
        }

        // PORTED_RVA: 0x5c2d650
        public FlowPort GetOutgoingPort(int sourceIndex, int outgoingOffset)
        {
            if (!IsValidNodeIndex(sourceIndex) || outgoingOffset < 0)
                return FlowPort.Default;

            if (outgoingOffset >= _edgeCountByNode[sourceIndex])
                return FlowPort.Default;

            return _edges[_firstEdgeByNode[sourceIndex] + outgoingOffset].Port;
        }

        // PORTED_RVA: 0x5c2d74c
        public ProducerBranch GetBranch(int sourceIndex, FlowPort port)
        {
            return new ProducerBranch(GetBranchReachability(sourceIndex, port));
        }

        // PORTED_RVA: 0x5c2d770
        public bool[] GetBranchReachability(int sourceIndex, FlowPort port)
        {
            if (!TryGetNextTaskIndex(sourceIndex, port, _nodeIds.Length, out int targetIndex))
                return null;

            if (_branchReachability == null)
                _branchReachability = new Dictionary<(int sourceIndex, FlowPort port), bool[]>();

            (int sourceIndex, FlowPort port) key = (sourceIndex, port);
            if (_branchReachability.TryGetValue(key, out bool[] reachability))
                return reachability;

            reachability = new bool[_nodeIds.Length];
            FloodFill(reachability, targetIndex);
            _branchReachability[key] = reachability;
            return reachability;
        }

        // PORTED_RVA: 0x5c2d9a0
        public ProducerBranch GetRootBranch(int rootIndex)
        {
            if (!IsValidNodeIndex(rootIndex))
                return default;

            if (_rootBranchReachability == null)
                _rootBranchReachability = new Dictionary<int, bool[]>();

            if (_rootBranchReachability.TryGetValue(rootIndex, out bool[] reachability))
                return new ProducerBranch(reachability);

            reachability = new bool[_nodeIds.Length];
            FloodFill(reachability, rootIndex);
            _rootBranchReachability[rootIndex] = reachability;
            return new ProducerBranch(reachability);
        }

        // PORTED_RVA: 0x5c2b980
        private static CompiledProducerGraph Build(
            IReadOnlyList<string> nodeIds,
            IDictionary<string, IDictionary<string, string>> connections,
            IList<IProducerTaskDescription> tasks)
        {
            string[] nodeIdsArray = new string[nodeIds.Count];
            Dictionary<string, int> nodeIndexById = new Dictionary<string, int>(nodeIds.Count);

            for (int i = 0; i < nodeIds.Count; i++)
            {
                string id = nodeIds[i] ?? string.Empty;
                nodeIdsArray[i] = id;
                if (!string.IsNullOrEmpty(id))
                    nodeIndexById[id] = i;
            }

            List<FlowEdgeEntry>[] edgesBySource = new List<FlowEdgeEntry>[nodeIdsArray.Length];
            int totalEdges = 0;

            if (connections != null)
            {
                foreach (KeyValuePair<string, IDictionary<string, string>> sourceEntry in connections)
                {
                    if (string.IsNullOrEmpty(sourceEntry.Key) || sourceEntry.Value == null)
                        continue;

                    if (!nodeIndexById.TryGetValue(sourceEntry.Key, out int sourceIndex))
                        throw new InvalidOperationException("ноды-источника связи '" + sourceEntry.Key + "' не существует");

                    List<FlowEdgeEntry> sourceEdges = edgesBySource[sourceIndex];
                    if (sourceEdges == null)
                    {
                        sourceEdges = new List<FlowEdgeEntry>();
                        edgesBySource[sourceIndex] = sourceEdges;
                    }

                    foreach (KeyValuePair<string, string> portEntry in sourceEntry.Value)
                    {
                        string portName = portEntry.Key;
                        string targetId = portEntry.Value;
                        if (string.IsNullOrEmpty(targetId) || !nodeIndexById.TryGetValue(targetId, out int targetIndex))
                            throw new InvalidOperationException("связь '" + sourceEntry.Key + "' -> порт '" + portName + "' ведёт в неизвестную ноду '" + targetId + "'");

                        if (tasks[sourceIndex] is CheckpointTaskDescription && portName == "resume")
                            continue;

                        sourceEdges.Add(new FlowEdgeEntry(new FlowPort(portName), targetId, targetIndex));
                        totalEdges++;
                    }
                }
            }

            FlowEdgeEntry[] edges = new FlowEdgeEntry[totalEdges];
            int[] firstEdgeByNode = new int[nodeIdsArray.Length];
            int[] edgeCountByNode = new int[nodeIdsArray.Length];
            Dictionary<FlowPort, int>[] edgeIndexByPort = new Dictionary<FlowPort, int>[nodeIdsArray.Length];

            for (int i = 0; i < firstEdgeByNode.Length; i++)
                firstEdgeByNode[i] = -1;

            int writeIndex = 0;
            for (int i = 0; i < edgesBySource.Length; i++)
            {
                List<FlowEdgeEntry> list = edgesBySource[i];
                if (list == null || list.Count == 0)
                    continue;

                firstEdgeByNode[i] = writeIndex;
                edgeCountByNode[i] = list.Count;

                for (int j = 0; j < list.Count; j++)
                    edges[writeIndex + j] = list[j];

                writeIndex += list.Count;

                if (list.Count > PortLookupThreshold)
                {
                    Dictionary<FlowPort, int> portMap = new Dictionary<FlowPort, int>(list.Count);
                    int first = firstEdgeByNode[i];
                    for (int j = 0; j < list.Count; j++)
                        portMap[list[j].Port] = first + j;

                    edgeIndexByPort[i] = portMap;
                }
            }

            return new CompiledProducerGraph(nodeIdsArray, nodeIndexById, edges, firstEdgeByNode, edgeCountByNode, edgeIndexByPort);
        }

        // PORTED_RVA: 0x5c2d0dc
        private bool TryGetEdgeIndex(int sourceIndex, FlowPort port, out int edgeIndex)
        {
            edgeIndex = -1;
            if (!IsValidNodeIndex(sourceIndex))
                return false;

            Dictionary<FlowPort, int> portMap = _edgeIndexByPort[sourceIndex];
            if (portMap != null)
                return portMap.TryGetValue(port, out edgeIndex);

            int first = _firstEdgeByNode[sourceIndex];
            int count = _edgeCountByNode[sourceIndex];
            for (int i = count - 1; i >= 0; i--)
            {
                if (_edges[first + i].Port.Equals(port))
                {
                    edgeIndex = first + i;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c287d4
        private bool IsValidNodeIndex(int nodeIndex)
        {
            return nodeIndex >= 0 && nodeIndex < _nodeIds.Length;
        }

        // PORTED_RVA: 0x5c2cb1c
        private void ComputeInDegrees()
        {
            int[] inDegrees = new int[_nodeIds.Length];
            for (int i = 0; i < _edges.Length; i++)
            {
                int targetIndex = _edges[i].TargetIndex;
                if (targetIndex >= 0 && targetIndex < inDegrees.Length)
                    inDegrees[targetIndex]++;
            }

            _inDegreeByNode = inDegrees;
        }

        // PORTED_RVA: 0x5c2cbe0
        private void MarkWatcherBranches()
        {
            if (_watcherIndices.Count == 0)
                return;

            bool[] mainReachable = null;
            if (IsValidNodeIndex(_entryIndex) || IsValidNodeIndex(_onPulseIndex) || _resumeEntryIndices.Count > 0)
            {
                mainReachable = new bool[_nodeIds.Length];
                FloodFill(mainReachable, _entryIndex);
                FloodFill(mainReachable, _onPulseIndex);
                FloodFill(mainReachable, _resumeEntryIndices);
            }

            bool[] watcherBranchNodes = new bool[_nodeIds.Length];
            bool[][] rootWatcherBranches = new bool[_watcherIndices.Count][];

            for (int i = 0; i < _watcherIndices.Count; i++)
            {
                bool[] reached = new bool[_nodeIds.Length];
                FloodFill(reached, _watcherIndices[i]);
                for (int j = 0; j < reached.Length; j++)
                {
                    bool isWatcherOnly = reached[j] && (mainReachable == null || !mainReachable[j]);
                    reached[j] = isWatcherOnly;
                    watcherBranchNodes[j] |= isWatcherOnly;
                }

                rootWatcherBranches[i] = reached;
            }

            _watcherBranchNodes = watcherBranchNodes;
            _rootWatcherBranches = rootWatcherBranches;
        }

        // PORTED_RVA: 0x5c2d90c
        private void FloodFill(bool[] reached, int root)
        {
            Stack<int> pending = new Stack<int>(1);
            FloodFill(reached, pending, root);
        }

        // PORTED_RVA: 0x5c2dc34
        private void FloodFill(bool[] reached, IReadOnlyList<int> roots)
        {
            Stack<int> pending = new Stack<int>(roots);
            FloodFill(reached, pending, -1);
        }

        // PORTED_RVA: 0x5c2dcc8
        private void FloodFill(bool[] reached, Stack<int> pending, int root)
        {
            if (root >= 0)
                pending.Push(root);

            while (pending.Count > 0)
            {
                int current = pending.Pop();
                if (!IsValidNodeIndex(current) || reached[current])
                    continue;

                reached[current] = true;
                int first = _firstEdgeByNode[current];
                int count = _edgeCountByNode[current];
                for (int i = 0; i < count; i++)
                    pending.Push(_edges[first + i].TargetIndex);
            }
        }
    }
}
