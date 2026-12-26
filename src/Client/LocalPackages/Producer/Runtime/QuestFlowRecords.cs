// PORTED_CLASS: LocalPackages.Producer.Runtime.QuestFlowRecords
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public sealed class QuestFlowRecords
    {
        private sealed class Pass
        {
            public readonly List<string> Flow = new List<string>();
            public readonly List<IDictionary<string, object>> Emissions = new List<IDictionary<string, object>>();
            public IDictionary<string, object> Outputs = new Dictionary<string, object>();

            // PORTED_RVA: 0x5f16e04
            public Pass()
            {
            }
        }

        internal const string CompleteAllToken = "=*";
        internal const string EndBranchToken = "=.";
        private const char CompletionMark = '=';
        private const int FormatVersion = 1;
        private readonly object _sync = new object();
        private readonly Dictionary<string, List<Pass>> _passes = new Dictionary<string, List<Pass>>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _loops = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        private IDictionary<string, object> _invalidRaw;
        private string _error;

        public event Action Changed;

        // PORTED_RVA: 0x5f1351c
        public string Error
        {
            get
            {
                lock (_sync)
                    return _error;
            }
        }

        // PORTED_RVA: 0x5f16b1c
        public bool IsEmpty
        {
            get
            {
                lock (_sync)
                    return _passes.Count == 0 && _loops.Count == 0 && _invalidRaw == null && _error == null;
            }
        }

        // PORTED_RVA: 0x5f19c40
        public QuestFlowRecords()
        {
        }

        // PORTED_RVA: 0x5f142ec
        internal int PassCount(string nodeId)
        {
            lock (_sync)
            {
                if (nodeId != null && _passes.TryGetValue(nodeId, out List<Pass> passes))
                    return passes.Count;

                return 0;
            }
        }

        // PORTED_RVA: 0x5f14430
        internal IReadOnlyList<string> GetPass(string nodeId, int index)
        {
            lock (_sync)
                return new List<string>(_passes[nodeId][index].Flow);
        }

        // PORTED_RVA: 0x5f14a50
        internal IDictionary<string, object> GetOutputs(string nodeId, int index)
        {
            lock (_sync)
                return Clone(_passes[nodeId][index].Outputs);
        }

        // PORTED_RVA: 0x5f1474c
        internal IReadOnlyList<IDictionary<string, object>> GetEmissionOutputs(string nodeId, int index)
        {
            lock (_sync)
            {
                List<IDictionary<string, object>> source = _passes[nodeId][index].Emissions;
                List<IDictionary<string, object>> copy = new List<IDictionary<string, object>>();
                foreach (IDictionary<string, object> item in source)
                    copy.Add(Clone(item));
                return copy;
            }
        }

        // PORTED_RVA: 0x5f161a8
        internal int LoopDecisionCount(string nodeId)
        {
            lock (_sync)
                return _loops.TryGetValue(nodeId, out List<string> decisions) ? decisions.Count : 0;
        }

        // PORTED_RVA: 0x5f16438
        internal string GetLoopDecision(string nodeId, int index)
        {
            lock (_sync)
                return _loops[nodeId][index];
        }

        // PORTED_RVA: 0x5f1679c
        internal void RecordLoopDecision(string nodeId, string decision)
        {
            lock (_sync)
            {
                EnsureValid();
                if (!_loops.TryGetValue(nodeId, out List<string> decisions))
                {
                    decisions = new List<string>();
                    _loops[nodeId] = decisions;
                }

                decisions.Add(decision);
            }

            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f13de4
        internal void TruncateLoop(string nodeId, int count)
        {
            bool changed = false;
            lock (_sync)
            {
                EnsureValid();
                if (_loops.TryGetValue(nodeId, out List<string> decisions))
                {
                    int removeCount = decisions.Count - count;
                    if (removeCount > 0)
                    {
                        if (count <= 0)
                            _loops.Remove(nodeId);
                        else
                            decisions.RemoveRange(count, removeCount);

                        changed = true;
                    }
                }
            }

            if (changed)
                Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f145c8
        internal static bool IsFinished(IReadOnlyList<string> pass)
        {
            if (pass.Count < 1)
                return false;

            return IsCompletion(pass[pass.Count - 1]);
        }

        // PORTED_RVA: 0x5f16d80
        internal static string Completion(FlowPort port)
        {
            return "=" + port.Name;
        }

        // PORTED_RVA: 0x5f1071c
        internal static FlowPort CompletedPort(string completion)
        {
            return new FlowPort(completion.Substring(1));
        }

        // PORTED_RVA: 0x5f14d98
        internal void BeginPass(string nodeId)
        {
            lock (_sync)
            {
                EnsureValid();
                if (!_passes.TryGetValue(nodeId, out List<Pass> passes))
                {
                    passes = new List<Pass>();
                    _passes[nodeId] = passes;
                }

                passes.Add(new Pass());
            }

            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f16f34
        internal void Record(string nodeId, string token, IDictionary<string, object> outputs)
        {
            RecordOwned(nodeId, token, Clone(outputs));
        }

        // PORTED_RVA: 0x5f159ac
        internal void RecordOwned(string nodeId, string token, IDictionary<string, object> outputs)
        {
            bool changed = false;
            lock (_sync)
            {
                EnsureValid();
                if (_passes.TryGetValue(nodeId, out List<Pass> passes) && passes.Count > 0)
                {
                    Pass current = passes[passes.Count - 1];
                    current.Flow.Add(token);
                    current.Emissions.Add(outputs);
                    changed = true;
                }
            }

            if (changed)
                Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f16f6c
        internal void FinishPass(string nodeId, string completion, IDictionary<string, object> outputs)
        {
            FinishPassOwned(nodeId, completion, Clone(outputs));
        }

        // PORTED_RVA: 0x5f15768
        internal void FinishPassOwned(string nodeId, string completion, IDictionary<string, object> outputs)
        {
            bool changed = false;
            lock (_sync)
            {
                EnsureValid();
                if (_passes.TryGetValue(nodeId, out List<Pass> passes) && passes.Count > 0)
                {
                    Pass current = passes[passes.Count - 1];
                    current.Outputs = outputs;
                    current.Flow.Add(completion);
                    changed = true;
                }
            }

            if (changed)
                Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f15c84
        internal void Invalidate(string error)
        {
            lock (_sync)
            {
                if (_error == null)
                    _error = error;
            }

            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f14bb0
        internal void Truncate(string nodeId, int count)
        {
            bool changed = false;
            lock (_sync)
            {
                EnsureValid();
                if (nodeId != null && _passes.TryGetValue(nodeId, out List<Pass> passes))
                {
                    int removeCount = passes.Count - count;
                    if (removeCount > 0)
                    {
                        if (count <= 0)
                            _passes.Remove(nodeId);
                        else
                            passes.RemoveRange(count, removeCount);

                        changed = true;
                    }
                }
            }

            if (changed)
                Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f16fa4
        public void Clear()
        {
            bool changed = false;
            lock (_sync)
            {
                if (_passes.Count != 0 || _loops.Count != 0 || _invalidRaw != null || _error != null)
                {
                    _passes.Clear();
                    _loops.Clear();
                    _invalidRaw = null;
                    _error = null;
                    changed = true;
                }
            }

            if (changed)
                Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f17198
        public IDictionary<string, object> Capture()
        {
            lock (_sync)
            {
                if (_invalidRaw != null)
                    return Clone(_invalidRaw);

                Dictionary<string, object> nodes = new Dictionary<string, object>(_passes.Count);
                foreach ((string nodeId, List<Pass> passes) in _passes)
                {
                    List<object> serializedPasses = new List<object>(passes.Count);
                    foreach (Pass pass in passes)
                    {
                        List<object> serializedEmissions = new List<object>(pass.Emissions.Count);
                        foreach (IDictionary<string, object> emission in pass.Emissions)
                            serializedEmissions.Add(Clone(emission));

                        Dictionary<string, object> serializedPass = new Dictionary<string, object>
                        {
                            ["flow"] = new List<object>(pass.Flow),
                            ["emissions"] = serializedEmissions,
                            ["outputs"] = Clone(pass.Outputs)
                        };
                        serializedPasses.Add(serializedPass);
                    }

                    nodes[nodeId] = serializedPasses;
                }

                Dictionary<string, object> loops = new Dictionary<string, object>(_loops.Count);
                foreach (KeyValuePair<string, List<string>> kvp in _loops)
                    loops[kvp.Key] = new List<object>(kvp.Value);

                Dictionary<string, object> root = new Dictionary<string, object>
                {
                    ["format_version"] = FormatVersion,
                    ["nodes"] = nodes,
                    ["loops"] = loops
                };

                if (_error != null)
                    root["error"] = _error;

                return root;
            }
        }

        // PORTED_RVA: 0x5f17c4c
        public static QuestFlowRecords Restore(IDictionary<string, object> saved)
        {
            QuestFlowRecords records = new QuestFlowRecords();
            if (saved == null)
                return records;

            try
            {
                if (!saved.TryGetValue("format_version", out object versionObj) || !IsCurrentVersion(versionObj))
                    throw new InvalidOperationException("Unsupported or malformed quest flow format");

                if (!saved.TryGetValue("nodes", out object nodesObj) || !(nodesObj is IDictionary<string, object> nodesDict))
                    throw new InvalidOperationException("Unsupported or malformed quest flow format");

                if (!saved.TryGetValue("loops", out object loopsObj) || !(loopsObj is IDictionary<string, object> loopsDict))
                    throw new InvalidOperationException("Unsupported or malformed quest flow format");

                if (saved.TryGetValue("error", out object errorObj))
                    throw new InvalidOperationException(errorObj is string errorStr ? errorStr : "Malformed quest flow error");

                foreach ((string nodeId, object passesObj) in nodesDict)
                {
                    if (string.IsNullOrWhiteSpace(nodeId) || !(passesObj is IList passList) || passList.Count == 0)
                        throw new InvalidOperationException("Malformed quest flow passes for '" + nodeId + "'");

                    List<Pass> passes = new List<Pass>(passList.Count);
                    foreach (object rawPass in passList)
                    {
                        if (!(rawPass is IDictionary<string, object> passDict)
                            || !passDict.TryGetValue("flow", out object flowObj)
                            || !(flowObj is IList flowList)
                            || !passDict.TryGetValue("outputs", out object outputsObj)
                            || !(outputsObj is IDictionary<string, object> outputsDict)
                            || !passDict.TryGetValue("emissions", out object emissionsObj)
                            || !(emissionsObj is IList emissionsList))
                            throw new InvalidOperationException("Malformed quest flow pass for '" + nodeId + "'");

                        Pass pass = new Pass();
                        for (int i = 0; i < flowList.Count; i++)
                        {
                            if (!(flowList[i] is string token) || string.IsNullOrWhiteSpace(token))
                                throw new InvalidOperationException("Malformed quest flow token for '" + nodeId + "'");

                            if (IsCompletion(token) && (token.Length == 1 || i != flowList.Count - 1))
                                throw new InvalidOperationException("Malformed quest flow token for '" + nodeId + "'");

                            pass.Flow.Add(token);
                        }

                        ValidateOutputs(nodeId, outputsDict);
                        if (emissionsList.Count != pass.Flow.Count - (IsFinished(pass.Flow) ? 1 : 0))
                            throw new InvalidOperationException("Malformed quest flow emissions for '" + nodeId + "'");

                        foreach (object rawEmission in emissionsList)
                        {
                            if (!(rawEmission is IDictionary<string, object> emissionDict))
                                throw new InvalidOperationException("Malformed quest flow emission for '" + nodeId + "'");

                            ValidateOutputs(nodeId, emissionDict);
                            pass.Emissions.Add(Clone(emissionDict));
                        }

                        if (!IsFinished(pass.Flow) && outputsDict.Count != 0)
                            throw new InvalidOperationException("Unfinished quest flow pass has outputs for '" + nodeId + "'");

                        pass.Outputs = Clone(outputsDict);
                        passes.Add(pass);
                    }

                    records._passes[nodeId] = passes;
                }

                foreach ((string loopId, object decisionsObj) in loopsDict)
                {
                    if (string.IsNullOrWhiteSpace(loopId) || !(decisionsObj is IList decisionList) || decisionList.Count == 0)
                        throw new InvalidOperationException("Malformed quest loop decisions for '" + loopId + "'");

                    List<string> decisions = new List<string>(decisionList.Count);
                    foreach (object rawDecision in decisionList)
                    {
                        if (!(rawDecision is string decision)
                            || (decision != "body" && decision != "skip" && decision != "skip_wait" && decision != "done"))
                            throw new InvalidOperationException("Malformed quest loop decision for '" + loopId + "'");

                        decisions.Add(decision);
                    }

                    records._loops[loopId] = decisions;
                }

                return records;
            }
            catch (InvalidOperationException ex)
            {
                records._passes.Clear();
                records._loops.Clear();
                records._invalidRaw = Clone(saved);
                records._error = ex.Message;
                return records;
            }
        }

        // PORTED_RVA: 0x5f16cec
        private void EnsureValid()
        {
            if (_error != null)
                throw new InvalidOperationException(_error);
        }

        // PORTED_RVA: 0x5f19e98
        private static void ValidateOutputs(string nodeId, IDictionary<string, object> outputs)
        {
            foreach ((string key, object value) in outputs)
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new InvalidOperationException("Malformed quest output '" + nodeId + "." + key + "'");

                if (value == null)
                    continue;

                if (!(value is IDictionary<string, object> dict))
                    throw new InvalidOperationException("Malformed quest output '" + nodeId + "." + key + "'");

                ProducerBlackboardSnapshot.RestoreValue(dict);
            }
        }

        // PORTED_RVA: 0x5f19df4
        private static bool IsCurrentVersion(object value)
        {
            if (value is int i)
                return i == FormatVersion;
            if (value is long l)
                return l == FormatVersion;
            if (value is double d)
                return d == 1.0;

            return false;
        }

        // PORTED_RVA: 0x5f16c7c
        private static IDictionary<string, object> Clone(IDictionary<string, object> value)
        {
            return (IDictionary<string, object>)ProducerCheckpointStore.CloneValue(value);
        }

        // PORTED_RVA: 0x5f16d40
        private static bool IsCompletion(string token)
        {
            return token.Length > 0 && token[0] == CompletionMark;
        }
    }
}
