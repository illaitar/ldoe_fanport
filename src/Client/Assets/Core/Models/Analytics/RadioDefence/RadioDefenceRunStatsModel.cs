// PORTED_CLASS: Assets.Core.Models.Analytics.RadioDefence.RadioDefenceRunStatsModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Analytics.RadioDefence
{
    public class RadioDefenceRunStatsModel : IModel, ISerializableObject
    {
        private const string ActiveKey = "active";
        private const string BasePowerKey = "base_power";
        private const string BuffsKey = "buffs";
        private const string KillsKey = "kills";
        private const string DamageKey = "damage";
        private const string DestroyedWallsKey = "destroyed_walls";
        private const string DestroyedTrapsKey = "destroyed_traps";
        private const string DestroyedWorkbenchesKey = "destroyed_workbenches";
        private const string EndReasonKey = "end_reason";

        private readonly Dictionary<RadioDefenceDamageSource, int> _kills = new Dictionary<RadioDefenceDamageSource, int>();
        private readonly Dictionary<RadioDefenceDamageSource, int> _damage = new Dictionary<RadioDefenceDamageSource, int>();
        private readonly List<string> _buffs = new List<string>();

        // PORTED_RVA: 0x5f4c2cc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f4c2d4
        // PORTED_RVA: 0x5f4c2dc
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x5f4c2e4
        // PORTED_RVA: 0x5f4c2ec
        public int BasePower { get; private set; }

        // PORTED_RVA: 0x5f4c2f4
        // PORTED_RVA: 0x5f4c2fc
        public int DestroyedWalls { get; private set; }

        // PORTED_RVA: 0x5f4c304
        // PORTED_RVA: 0x5f4c30c
        public int DestroyedTraps { get; private set; }

        // PORTED_RVA: 0x5f4c314
        // PORTED_RVA: 0x5f4c31c
        public int DestroyedWorkbenches { get; private set; }

        // PORTED_RVA: 0x5f4c324
        // PORTED_RVA: 0x5f4c32c
        public string EndReason { get; private set; } = string.Empty;

        // PORTED_RVA: 0x5f4c334
        public IReadOnlyList<string> Buffs => _buffs;

        // PORTED_RVA: 0x5f4c33c
        public RadioDefenceRunStatsModel(IDictionary<string, object> initNode)
        {
            IsActive = initNode.GetBool(ActiveKey, false);
            if (!IsActive)
            {
                return;
            }
            BasePower = initNode.GetInt(BasePowerKey, 0);
            List<string> buffs = initNode.GetStringList(BuffsKey);
            if (buffs != null)
            {
                _buffs.AddRange(buffs);
            }
            ReadCounters(initNode.TryGetNode(KillsKey), _kills);
            ReadCounters(initNode.TryGetNode(DamageKey), _damage);
            DestroyedWalls = initNode.GetInt(DestroyedWallsKey, 0);
            DestroyedTraps = initNode.GetInt(DestroyedTrapsKey, 0);
            DestroyedWorkbenches = initNode.GetInt(DestroyedWorkbenchesKey, 0);
            EndReason = initNode.GetString(EndReasonKey, string.Empty);
        }

        // PORTED_RVA: 0x5f4ca14
        public void Begin(int basePower, IEnumerable<string> buffs)
        {
            Reset();
            BasePower = basePower;
            IsActive = true;
            _buffs.AddRange(buffs);
        }

        // PORTED_RVA: 0x5f4ca8c
        public void Reset()
        {
            IsActive = false;
            BasePower = 0;
            _buffs.Clear();
            _kills.Clear();
            _damage.Clear();
            DestroyedWalls = 0;
            DestroyedTraps = 0;
            DestroyedWorkbenches = 0;
            EndReason = string.Empty;
        }

        // PORTED_RVA: 0x5f4cb54
        public int GetKills(RadioDefenceDamageSource source)
        {
            return _kills.TryGetValue(source, out int value) ? value : 0;
        }

        // PORTED_RVA: 0x5f4cbcc
        public int GetDamage(RadioDefenceDamageSource source)
        {
            return _damage.TryGetValue(source, out int value) ? value : 0;
        }

        // PORTED_RVA: 0x5f4cc44
        public void AddKill(RadioDefenceDamageSource source)
        {
            _kills[source] = GetKills(source) + 1;
        }

        // PORTED_RVA: 0x5f4ccb0
        public void AddDamage(RadioDefenceDamageSource source, int amount)
        {
            _damage[source] = GetDamage(source) + amount;
        }

        // PORTED_RVA: 0x5f4cd28
        public void AddDestroyedWall()
        {
            DestroyedWalls++;
        }

        // PORTED_RVA: 0x5f4cd38
        public void AddDestroyedTrap()
        {
            DestroyedTraps++;
        }

        // PORTED_RVA: 0x5f4cd48
        public void AddDestroyedWorkbench()
        {
            DestroyedWorkbenches++;
        }

        // PORTED_RVA: 0x5f4cd58
        public bool TrySetEndReason(string reason)
        {
            if (!string.IsNullOrEmpty(EndReason))
            {
                return false;
            }
            EndReason = reason;
            return true;
        }

        // PORTED_RVA: 0x5f4cd9c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(ActiveKey, IsActive);
            if (IsActive)
            {
                writer.NextValue();
                writer.WriteKeyValue(BasePowerKey, BasePower);
                writer.NextValue();
                WriteBuffs(writer);
                writer.NextValue();
                WriteCounters(writer, KillsKey, _kills);
                writer.NextValue();
                WriteCounters(writer, DamageKey, _damage);
                writer.NextValue();
                writer.WriteKeyValue(DestroyedWallsKey, DestroyedWalls);
                writer.NextValue();
                writer.WriteKeyValue(DestroyedTrapsKey, DestroyedTraps);
                writer.NextValue();
                writer.WriteKeyValue(DestroyedWorkbenchesKey, DestroyedWorkbenches);
                writer.NextValue();
                writer.WriteKeyValue(EndReasonKey, EndReason);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f4d4ec
        private void WriteBuffs(ISerializeWriter writer)
        {
            writer.WriteKey(BuffsKey);
            writer.WriteArrayStart();
            for (int i = 0; i < _buffs.Count; i++)
            {
                if (i != 0)
                {
                    writer.NextValue();
                }
                writer.WriteValue(_buffs[i]);
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5f4d78c
        private static void WriteCounters(ISerializeWriter writer, string key, Dictionary<RadioDefenceDamageSource, int> counters)
        {
            writer.WriteKey(key);
            writer.WriteDictionaryStart();
            bool first = true;
            foreach (KeyValuePair<RadioDefenceDamageSource, int> pair in counters)
            {
                if (!first)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(RadioDefenceDamageSources.GetKey(pair.Key), pair.Value);
                first = false;
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f4c664
        private static void ReadCounters(IDictionary<string, object> node, Dictionary<RadioDefenceDamageSource, int> counters)
        {
            if (node == null)
            {
                return;
            }
            foreach (string key in node.Keys)
            {
                if (RadioDefenceDamageSources.TryParse(key, out RadioDefenceDamageSource source))
                {
                    counters[source] = node.GetInt(key, 0);
                }
            }
        }
    }
}
