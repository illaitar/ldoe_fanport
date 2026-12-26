// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerCheckpointStore
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerCheckpointStore : IModel, ISerializableObject
    {
        public const int FormatVersion = 1;
        private readonly object _raw;
        private readonly IDictionary<string, object> _rawRecords;
        private readonly Dictionary<string, ProducerCheckpointRecord> _records = new Dictionary<string, ProducerCheckpointRecord>();
        private readonly Dictionary<string, string> _invalidRecords = new Dictionary<string, string>();
        private readonly object _sync = new object();
        private readonly Action _changed;

        // PORTED_RVA: 0x5d8ab8c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5d8ab94
        public bool IsSupported => Error == null;

        // PORTED_RVA: 0x5d8aba4
        public string Error { get; }

        // PORTED_RVA: 0x5d8abac
        public IReadOnlyDictionary<string, ProducerCheckpointRecord> Records
        {
            get
            {
                EnsureSupported();
                lock (_sync)
                {
                    return new ReadOnlyDictionary<string, ProducerCheckpointRecord>(
                        new Dictionary<string, ProducerCheckpointRecord>(_records));
                }
            }
        }

        // PORTED_RVA: 0x5d8ad6c
        public IReadOnlyDictionary<string, string> InvalidRecords
        {
            get
            {
                EnsureSupported();
                lock (_sync)
                {
                    return new ReadOnlyDictionary<string, string>(
                        new Dictionary<string, string>(_invalidRecords));
                }
            }
        }

        // PORTED_RVA: 0x5d88c1c
        public ProducerCheckpointStore(object raw = default, Action changed = default)
        {
            _changed = changed;
            _raw = raw == null ? new Dictionary<string, object>() : CloneValue(raw);
            if (!(_raw is IDictionary<string, object> root))
            {
                Error = "Producer checkpoint data must be an object";
                return;
            }

            if (root.Count == 0)
            {
                _rawRecords = new Dictionary<string, object>();
                root["format_version"] = FormatVersion;
                root["records"] = _rawRecords;
                return;
            }

            if (!root.TryGetValue("format_version", out object versionObj)
                || !TryReadVersion(versionObj, out int version)
                || version > FormatVersion)
            {
                Error = "Unsupported producer checkpoint format version";
                return;
            }

            if (!root.TryGetValue("records", out object recordsObj)
                || !(recordsObj is IDictionary<string, object> rawRecords))
            {
                Error = "Producer checkpoint records must be an object";
                return;
            }

            _rawRecords = rawRecords;
            foreach (KeyValuePair<string, object> pair in rawRecords)
            {
                if (TryParseRecord(pair.Key, pair.Value, out ProducerCheckpointRecord record, out string error))
                {
                    _records.Add(pair.Key, record);
                }
                else
                {
                    _invalidRecords.Add(pair.Key, error);
                }
            }
        }

        // PORTED_RVA: 0x5d8b370
        public bool TryGet(string persistenceId, out ProducerCheckpointRecord record)
        {
            EnsureSupported();
            lock (_sync)
            {
                return _records.TryGetValue(persistenceId, out record);
            }
        }

        // PORTED_RVA: 0x5d8b49c
        public void Set(string persistenceId, string checkpoint, IDictionary<string, object> blackboard = default)
        {
            EnsureSupported();
            if (string.IsNullOrWhiteSpace(persistenceId))
            {
                throw new ArgumentException("A persistence ID is required", "persistenceId");
            }

            if (string.IsNullOrWhiteSpace(checkpoint))
            {
                throw new ArgumentException("A checkpoint ID is required", "checkpoint");
            }

            if (blackboard == null)
            {
                blackboard = new Dictionary<string, object>();
            }

            ProducerBlackboardSnapshot.Validate(blackboard);
            ProducerCheckpointRecord record = new ProducerCheckpointRecord(checkpoint, blackboard);

            lock (_sync)
            {
                if (_records.TryGetValue(persistenceId, out ProducerCheckpointRecord existing) && existing.SameAs(record))
                {
                    return;
                }

                IDictionary<string, object> entry = _rawRecords.TryGetValue(persistenceId, out object existingRaw)
                    && existingRaw is IDictionary<string, object> existingDict
                    ? CloneDictionary(existingDict)
                    : new Dictionary<string, object>();
                entry["checkpoint"] = checkpoint;
                entry["blackboard"] = record.Blackboard;
                ((IDictionary<string, object>)_raw)["format_version"] = FormatVersion;
                _rawRecords[persistenceId] = entry;
                _records[persistenceId] = record;
                _invalidRecords.Remove(persistenceId);
            }

            _changed?.Invoke();
        }

        // PORTED_RVA: 0x5d8bea4
        public bool Remove(string persistenceId)
        {
            EnsureSupported();
            bool removed;
            lock (_sync)
            {
                bool removedValid = _records.Remove(persistenceId);
                bool removedInvalid = _invalidRecords.Remove(persistenceId);
                removed = removedValid || removedInvalid;
                if (removed)
                {
                    _rawRecords.Remove(persistenceId);
                }
            }

            if (!removed)
            {
                return false;
            }

            _changed?.Invoke();
            return true;
        }

        // PORTED_RVA: 0x5d89614
        public object ToRaw()
        {
            lock (_sync)
            {
                return CloneValue(_raw);
            }
        }

        // PORTED_RVA: 0x5d8c0c0
        public void Serialize(ISerializeWriter writer)
        {
            lock (_sync)
            {
                WriteRaw(writer, _raw);
            }
        }

        // PORTED_RVA: 0x5d8b004
        private static bool TryParseRecord(string persistenceId, object value, out ProducerCheckpointRecord record, out string error)
        {
            record = null;
            error = null;
            if (string.IsNullOrWhiteSpace(persistenceId))
            {
                error = "persistence ID is empty";
                return false;
            }

            if (!(value is IDictionary<string, object> dict))
            {
                error = "record must be an object";
                return false;
            }

            if (!dict.TryGetValue("checkpoint", out object checkpointObj)
                || !(checkpointObj is string checkpoint)
                || string.IsNullOrWhiteSpace(checkpoint))
            {
                error = "checkpoint must be a nonempty string";
                return false;
            }

            if (!dict.TryGetValue("blackboard", out object blackboardObj)
                || !(blackboardObj is IDictionary<string, object> blackboard))
            {
                error = "blackboard must be an object";
                return false;
            }

            try
            {
                ProducerBlackboardSnapshot.Validate(blackboard);
                record = new ProducerCheckpointRecord(checkpoint, blackboard);
            }
            catch (InvalidOperationException ex)
            {
                error = ex.Message;
            }

            return record != null;
        }

        // PORTED_RVA: 0x5d8c188
        internal static void WriteRaw(ISerializeWriter writer, object value)
        {
            if (value == null)
            {
                writer.WriteValue('n');
                writer.WriteValue('u');
                writer.WriteValue('l');
                writer.WriteValue('l');
                return;
            }

            if (value is IDictionary<string, object> dict)
            {
                writer.WriteDictionaryStart();
                bool first = true;
                foreach (KeyValuePair<string, object> pair in dict)
                {
                    if (!first)
                    {
                        writer.NextValue();
                    }

                    writer.WriteKey(pair.Key);
                    WriteRaw(writer, pair.Value);
                    first = false;
                }

                writer.WriteDictionaryEnd();
                return;
            }

            if (value is IList list)
            {
                writer.WriteArrayStart();
                for (int i = 0; i < list.Count; i++)
                {
                    if (i != 0)
                    {
                        writer.NextValue();
                    }

                    WriteRaw(writer, list[i]);
                }

                writer.WriteArrayEnd();
                return;
            }

            if (value is float || value is double)
            {
                string formatted = ((IFormattable)value).ToString("R", CultureInfo.InvariantCulture).Replace("E+", "E");
                for (int i = 0; i < formatted.Length; i++)
                {
                    writer.WriteValue(formatted[i]);
                }

                return;
            }

            writer.WriteValue(value);
        }

        // PORTED_RVA: 0x5d8ad18
        private void EnsureSupported()
        {
            if (Error != null)
            {
                throw new InvalidOperationException(Error);
            }
        }

        // PORTED_RVA: 0x5d8aed8
        private static bool TryReadVersion(object value, out int version)
        {
            version = 0;
            if (value is int intValue && intValue > 0)
            {
                version = intValue;
                return true;
            }

            if (value is long longValue && longValue > 0 && longValue <= int.MaxValue)
            {
                version = (int)longValue;
                return true;
            }

            if (value is double doubleValue && doubleValue > 0.0 && doubleValue <= int.MaxValue && doubleValue == Math.Truncate(doubleValue))
            {
                version = (int)doubleValue;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5d8bafc
        private static IDictionary<string, object> CloneDictionary(IDictionary<string, object> source)
        {
            Dictionary<string, object> copy = new Dictionary<string, object>(source.Count);
            foreach (KeyValuePair<string, object> pair in source)
            {
                copy.Add(pair.Key, CloneValue(pair.Value));
            }

            return copy;
        }

        // PORTED_RVA: 0x5d89754
        internal static object CloneValue(object value)
        {
            if (value is IDictionary<string, object> dict)
            {
                return CloneDictionary(dict);
            }

            if (value is IList list)
            {
                List<object> copy = new List<object>(list.Count);
                foreach (object item in list)
                {
                    copy.Add(CloneValue(item));
                }

                return copy;
            }

            return value;
        }

        // PORTED_RVA: 0x5d89c98
        internal static bool SameValue(object left, object right)
        {
            if (left is IDictionary<string, object> leftDict && right is IDictionary<string, object> rightDict)
            {
                if (leftDict.Count != rightDict.Count)
                {
                    return false;
                }

                foreach (KeyValuePair<string, object> pair in leftDict)
                {
                    if (!rightDict.TryGetValue(pair.Key, out object rightValue) || !SameValue(pair.Value, rightValue))
                    {
                        return false;
                    }
                }

                return true;
            }

            if (left is IList leftList && right is IList rightList)
            {
                if (leftList.Count != rightList.Count)
                {
                    return false;
                }

                for (int i = 0; i < leftList.Count; i++)
                {
                    if (!SameValue(leftList[i], rightList[i]))
                    {
                        return false;
                    }
                }

                return true;
            }

            return object.Equals(left, right);
        }
    }
}
