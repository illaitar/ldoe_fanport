// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementsProgressStore
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsAchievementsProgressStore
    {
        public const string StorageId = "gpgs_achievements";
        private const string ReportedStepsKey = "reported_steps";

        private readonly PlayerStorageModel _storage;
        private Dictionary<string, object> _reportedSteps;

        // PORTED_RVA: 0x588f388
        public GpgsAchievementsProgressStore(PlayerStorageModel storage)
        {
            _storage = storage;
        }

        // PORTED_RVA: 0x589150c
        public int GetProgress(string achievementId)
        {
            if (string.IsNullOrEmpty(achievementId))
            {
                return 0;
            }
            return GetInt(_storage.PropertiesNode, achievementId);
        }

        // PORTED_RVA: 0x589155c
        public bool AddProgress(string achievementId, int amount, int target)
        {
            if (amount <= 0 || string.IsNullOrEmpty(achievementId))
            {
                return false;
            }
            int current = GetProgress(achievementId);
            int next = ClampToTarget((long)current + amount, target);
            if (next <= current)
            {
                return false;
            }
            _storage.SetProperty(achievementId, next);
            return true;
        }

        // PORTED_RVA: 0x58916b8
        public bool SetProgressAtLeast(string achievementId, int progress, int target)
        {
            if (string.IsNullOrEmpty(achievementId))
            {
                return false;
            }
            int current = GetProgress(achievementId);
            int next = ClampToTarget(progress, target);
            if (next <= current)
            {
                return false;
            }
            _storage.SetProperty(achievementId, next);
            return true;
        }

        // PORTED_RVA: 0x5890cb0
        public int GetReportedSteps(string achievementId)
        {
            return GetInt(GetReportedStepsNode(), achievementId);
        }

        // PORTED_RVA: 0x5891de8
        public void SetReportedSteps(string achievementId, int steps)
        {
            Dictionary<string, object> node = GetReportedStepsNode();
            node[achievementId] = steps;
            _storage.SetProperty(ReportedStepsKey, node);
        }

        // PORTED_RVA: 0x5890130
        public void Reset()
        {
            _reportedSteps = null;
            if (_storage.PropertiesNode.Count == 0)
            {
                return;
            }
            List<string> keys = new List<string>(_storage.PropertiesNode.Keys);
            foreach (string key in keys)
            {
                _storage.RemoveProperty(key);
            }
        }

        // PORTED_RVA: 0x5892308
        private Dictionary<string, object> GetReportedStepsNode()
        {
            if (_reportedSteps != null)
            {
                return _reportedSteps;
            }
            if (_storage.PropertiesNode.TryGetValue(ReportedStepsKey, out object raw) && raw != null)
            {
                if (raw is Dictionary<string, object> dict)
                {
                    _reportedSteps = dict;
                    return _reportedSteps;
                }
                if (raw is IDictionary<string, object> genericDict)
                {
                    _reportedSteps = new Dictionary<string, object>(genericDict);
                    return _reportedSteps;
                }
                Dictionary<string, object> copy = new Dictionary<string, object>();
                if (raw is IDictionary nonGenericDict)
                {
                    foreach (object key in nonGenericDict.Keys)
                    {
                        if (key != null)
                        {
                            copy[key.ToString()] = nonGenericDict[key];
                        }
                    }
                }
                _reportedSteps = copy;
                return _reportedSteps;
            }
            _reportedSteps = new Dictionary<string, object>();
            return _reportedSteps;
        }

        // PORTED_RVA: 0x58920c8
        private static int GetInt(IDictionary<string, object> node, string key)
        {
            if (node == null || !node.TryGetValue(key, out object value) || value == null)
            {
                return 0;
            }
            if (value is int intValue)
            {
                return ClampToInt(intValue);
            }
            if (value is long longValue)
            {
                return ClampToInt(longValue);
            }
            if (value is double doubleValue)
            {
                return ClampToInt(doubleValue);
            }
            if (value is float floatValue)
            {
                return ClampToInt((double)floatValue);
            }
            if (value is string stringValue && int.TryParse(stringValue, out int parsed))
            {
                return ClampToInt(parsed);
            }
            return 0;
        }

        // PORTED_RVA: 0x5892740
        private static int ClampToInt(long value)
        {
            if (value <= 0L)
            {
                return 0;
            }
            if (value >= int.MaxValue)
            {
                return int.MaxValue;
            }
            return (int)value;
        }

        // PORTED_RVA: 0x5892758
        private static int ClampToInt(double value)
        {
            if (double.IsNaN(value) || value <= 0.0)
            {
                return 0;
            }
            if (value >= int.MaxValue)
            {
                return int.MaxValue;
            }
            return (int)value;
        }

        // PORTED_RVA: 0x58922e8
        private static int ClampToTarget(long value, int target)
        {
            int max = target > 0 ? target : int.MaxValue;
            if (value <= 0L)
            {
                return 0;
            }
            if (value >= max)
            {
                return max;
            }
            return (int)value;
        }
    }
}
