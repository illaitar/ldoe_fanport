// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutputStore
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerOutputStore
    {
        private readonly Dictionary<(string, string), object> _values = new Dictionary<(string, string), object>();
        private readonly List<(string, string)> _removalBuffer = new List<(string, string)>();

        // PORTED_RVA: 0x5f09ee4
        public ProducerOutputStore()
        {
        }

        // PORTED_RVA: 0x5f08b50
        public void Set(string taskId, string portName, object value)
        {
            if (string.IsNullOrEmpty(taskId))
                return;

            _values[CreateKey(taskId, portName)] = value;
        }

        // PORTED_RVA: 0x5f08c90
        public void Set(string taskId, FlowPort port, object value)
        {
            Set(taskId, port.ToString(), value);
        }

        // PORTED_RVA: 0x5f08d1c
        public bool TryGet(string taskId, string portName, out object value)
        {
            value = null;
            if (string.IsNullOrEmpty(taskId))
                return false;

            return _values.TryGetValue(CreateKey(taskId, portName), out value);
        }

        // PORTED_RVA: 0x5f08dd8
        public bool TryGet(string taskId, FlowPort port, out object value)
        {
            return TryGet(taskId, port.ToString(), out value);
        }

        // PORTED_RVA: 0x5f08e68
        public void Clear()
        {
            _values.Clear();
        }

        // PORTED_RVA: 0x5f08eb8
        public void ClearForNode(string taskId)
        {
            if (string.IsNullOrEmpty(taskId))
                return;

            _removalBuffer.Clear();
            foreach ((string, string) key in _values.Keys)
            {
                if (key.Item1 == taskId)
                    _removalBuffer.Add(key);
            }

            for (int i = 0; i < _removalBuffer.Count; i++)
                _values.Remove(_removalBuffer[i]);

            _removalBuffer.Clear();
        }

        // PORTED_RVA: 0x5f091ac
        public ProducerOutputSnapshot CreateSnapshot()
        {
            Dictionary<(string, string), object> copy = new Dictionary<(string, string), object>(_values.Count);
            foreach (KeyValuePair<(string, string), object> kvp in _values)
                copy[kvp.Key] = SnapshotValue(kvp.Value);

            return new ProducerOutputSnapshot(new ReadOnlyDictionary<(string, string), object>(copy));
        }

        // PORTED_RVA: 0x5f09424
        private static object SnapshotValue(object value)
        {
            if (value is IReadOnlyList<Bounds> boundsList)
                return new ReadOnlyCollection<Bounds>(new List<Bounds>(boundsList));

            return value;
        }

        // PORTED_RVA: 0x5f09504
        internal IDictionary<string, object> CaptureForNode(string taskId, ISet<string> requiredOutputs = null)
        {
            Dictionary<string, object> captured = new Dictionary<string, object>();
            foreach (KeyValuePair<(string, string), object> kvp in _values)
            {
                if (kvp.Key.Item1 != taskId)
                    continue;

                string portName = kvp.Key.Item2;
                object raw = kvp.Value;
                if (requiredOutputs != null && requiredOutputs.Contains(portName))
                {
                    captured[portName] = raw != null ? ProducerBlackboardSnapshot.CaptureValue(raw) : null;
                }
                else if (raw == null || raw is int || raw is long || raw is float || raw is double || raw is bool || raw is string || raw is Vector3 || raw is IReadOnlyList<Bounds>)
                {
                    captured[portName] = raw != null ? ProducerBlackboardSnapshot.CaptureValue(raw) : null;
                }
            }

            return captured;
        }

        // PORTED_RVA: 0x5f09a40
        internal void RestoreForNode(string taskId, IDictionary<string, object> snapshot)
        {
            Dictionary<string, object> restored = new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> kvp in snapshot)
            {
                object value = kvp.Value != null
                    ? ProducerBlackboardSnapshot.RestoreValue((IDictionary<string, object>)kvp.Value)
                    : null;
                restored[kvp.Key] = value;
            }

            ClearForNode(taskId);
            foreach (KeyValuePair<string, object> kvp in restored)
                Set(taskId, kvp.Key, kvp.Value);
        }

        // PORTED_RVA: 0x5f08bf8
        private static (string, string) CreateKey(string taskId, string portName)
        {
            return (taskId, string.IsNullOrEmpty(portName) ? "result" : portName);
        }
    }
}
