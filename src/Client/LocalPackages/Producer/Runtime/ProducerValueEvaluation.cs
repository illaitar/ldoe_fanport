// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerValueEvaluation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerValueEvaluation
    {
        private struct Entry
        {
            public bool Success;
            public NumericValue Numeric;
            public object Value;
        }

        private readonly ProducerTask _consumer;
        private readonly IReadOnlyDictionary<string, IProducerValueNode> _nodes;
        private readonly Dictionary<(string, FlowPort), Entry> _cache = new Dictionary<(string, FlowPort), Entry>();
        private readonly HashSet<string> _evaluating = new HashSet<string>();
        private bool _failed;
        private bool _active;

        // PORTED_RVA: 0x5f100f4
        public ProducerValueEvaluation(ProducerTask consumer, IReadOnlyDictionary<string, IProducerValueNode> nodes)
        {
            _consumer = consumer;
            _nodes = nodes;
        }

        // PORTED_RVA: 0x5f0faf4
        public void Reset()
        {
            _cache.Clear();
            _evaluating.Clear();
            _failed = false;
            _active = false;
        }

        // PORTED_RVA: 0x5f10200
        public void BeginActivation()
        {
            Reset();
            _active = true;
        }

        // PORTED_RVA: 0x5f10278
        public bool TryResolve(string nodeId, FlowPort port, out object value)
        {
            value = null;
            if (!TryEvaluate(nodeId, port, out Entry entry))
                return false;

            if (entry.Numeric.IsValid && entry.Value == null)
            {
                IProducerNumericValueNode numericNode = (IProducerNumericValueNode)_nodes[nodeId];
                entry.Value = numericNode.BoxNumericValue(port, entry.Numeric);
                _cache[(nodeId, port)] = entry;
            }

            value = entry.Value;
            return true;
        }

        // PORTED_RVA: 0x5f105f8
        public bool TryResolveNumeric(string nodeId, FlowPort port, out NumericValue value)
        {
            value = default;
            if (!TryEvaluate(nodeId, port, out Entry entry))
                return false;

            if (entry.Numeric.IsValid)
            {
                value = entry.Numeric;
                return true;
            }

            return NumericValue.TryFromObject(entry.Value, out value);
        }

        // PORTED_RVA: 0x5f1021c
        public bool Prepare(string nodeId, FlowPort port)
        {
            return TryEvaluate(nodeId, port, out _);
        }

        // PORTED_RVA: 0x5f11528
        private bool TryEvaluate(string nodeId, FlowPort port, out Entry entry)
        {
            entry = default;
            if (string.IsNullOrEmpty(nodeId))
                return false;

            if (!_nodes.TryGetValue(nodeId, out IProducerValueNode node))
                return _consumer.TryResolveStoredNodeOutput(nodeId, port, out entry.Value);

            if (!_active || _failed)
                return false;

            if (_cache.TryGetValue((nodeId, port), out entry))
                return entry.Success;

            if (_evaluating.Count >= 64 || !_evaluating.Add(nodeId))
            {
                _failed = true;
                return false;
            }

            ProducerTask borrowedTask = node as ProducerTask;
            if (borrowedTask != null)
                borrowedTask.SetBorrowedEvaluation(this);

            try
            {
                bool ok;
                if (node is IProducerNumericValueNode numericNode && numericNode.HasNumericOutput(port))
                    ok = numericNode.TryEvaluateNumericValue(port, out entry.Numeric);
                else
                    ok = node.TryEvaluateValue(port, out entry.Value);

                ok = ok && !_failed;
                _failed |= !ok;
                if (!ok)
                    entry = default;

                entry.Success = ok;
                _cache[(nodeId, port)] = entry;
                return ok;
            }
            catch
            {
                return false;
            }
            finally
            {
                _evaluating.Remove(nodeId);
                if (borrowedTask != null)
                    borrowedTask.SetBorrowedEvaluation(null);
            }
        }
    }
}
