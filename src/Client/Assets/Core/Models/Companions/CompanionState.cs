// PORTED_CLASS: Assets.Core.Models.Companions.CompanionState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionState : ISerializableObject
    {
        public const string LevelKey = "level";
        public const string RankKey = "rank";
        public const string StaminaKey = "stamina";
        public const string StaminaTsKey = "stamina_ts";
        public const string ModeKey = "mode";
        public const string OccupationKey = "occupation";
        public const string CooldownEndsKey = "cooldown_ends";
        public const string NewSkillsKey = "new_skills";
        public const double MinStamina = 1d;

        private readonly IntPrivate _level;
        private readonly IntPrivate _rank;
        private readonly Dictionary<string, double> _cooldownEnds;
        private readonly HashSet<string> _newSkillIds;

        // PORTED_RVA: 0x44f20c4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x44f20cc
        public int Level => _level.GetValue();

        // PORTED_RVA: 0x44ef5f0
        public int Rank => _rank.GetValue();

        public double Stamina { get; private set; }
        public double StaminaTs { get; private set; }
        public string Mode { get; private set; }
        public bool InParty { get; private set; }

        // PORTED_RVA: 0x44f2124
        public bool Exhausted => InParty && Stamina < MinStamina;

        // PORTED_RVA: 0x44f2148
        public IReadOnlyDictionary<string, double> CooldownEnds => _cooldownEnds;

        // PORTED_RVA: 0x44f2150
        public IReadOnlyCollection<string> NewSkillIds => _newSkillIds;

        // PORTED_RVA: 0x44f2158
        public CompanionState(int level, int rank, double stamina, double staminaTs, string mode)
        {
            _level = new IntPrivate(level);
            _rank = new IntPrivate(rank);
            Stamina = stamina;
            StaminaTs = staminaTs;
            Mode = mode;
            InParty = false;
            _cooldownEnds = new Dictionary<string, double>();
            _newSkillIds = new HashSet<string>();
        }

        // PORTED_RVA: 0x44f22dc
        public CompanionState(IDictionary<string, object> node)
        {
            _level = new IntPrivate(node.GetInt(LevelKey, 1));
            _rank = new IntPrivate(node.GetInt(RankKey, 1));
            Stamina = node.GetDouble(StaminaKey, 0.0);
            StaminaTs = node.GetDouble(StaminaTsKey, 0.0);
            Mode = node.GetString(ModeKey, string.Empty);
            InParty = node.GetEnum<CompanionOccupationKind>(OccupationKey) == CompanionOccupationKind.Party;
            _cooldownEnds = new Dictionary<string, double>(node.GetDictionaryStringDouble(CooldownEndsKey));
            _newSkillIds = node.GetHashSetString(NewSkillsKey);
        }

        // PORTED_RVA: 0x44f25b4
        public double GetStamina(double max, double regenPerSecond, double now)
        {
            double elapsed = Math.Max(0.0, now - StaminaTs);
            return Math.Min(max, Stamina + elapsed * regenPerSecond);
        }

        // PORTED_RVA: 0x44f2648
        public void LevelUp(double max, double regenPerSecond, double now)
        {
            MaterializeStamina(max, regenPerSecond, now);
            _level.SetValue(_level.GetValue() + 1);
        }

        // PORTED_RVA: 0x44f26a0
        public void RankUp(double max, double regenPerSecond, double now, IEnumerable<string> newSkillIds)
        {
            MaterializeStamina(max, regenPerSecond, now);
            _rank.SetValue(_rank.GetValue() + 1);
            _newSkillIds.UnionWith(newSkillIds);
        }

        // PORTED_RVA: 0x44f273c
        public bool MarkSkillSeen(string skillId)
        {
            return _newSkillIds.Remove(skillId);
        }

        // PORTED_RVA: 0x44f2794
        public void RemoveNewSkillsWhere(Predicate<string> match)
        {
            _newSkillIds.RemoveWhere(match);
        }

        // PORTED_RVA: 0x44f27ec
        public void SetMode(string mode)
        {
            Mode = mode;
        }

        // PORTED_RVA: 0x44f27f4
        public void JoinParty(double max, double regenPerSecond, double now)
        {
            MaterializeStamina(max, regenPerSecond, now);
            InParty = true;
        }

        // PORTED_RVA: 0x44f2820
        public void Release(double max, double regenPerSecond, double now)
        {
            MaterializeStamina(max, regenPerSecond, now);
            InParty = false;
        }

        // PORTED_RVA: 0x44f2848
        public void RestoreStamina(double max, double regenPerSecond, double amount, double now)
        {
            MaterializeStamina(max, regenPerSecond, now);
            Stamina = Math.Min(max, Stamina + amount);
        }

        // PORTED_RVA: 0x44f28e8
        public void SpendStamina(double amount)
        {
            Stamina = Math.Max(0.0, Stamina - amount);
        }

        // PORTED_RVA: 0x44f295c
        public void Exhaust()
        {
            Stamina = 0.0;
        }

        // PORTED_RVA: 0x44f2964
        public void StartCooldown(string commandId, double end)
        {
            _cooldownEnds[commandId] = end;
        }

        // PORTED_RVA: 0x44f29cc
        public bool ResetCooldown(string commandId)
        {
            return _cooldownEnds.Remove(commandId);
        }

        // PORTED_RVA: 0x44f2a24
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(LevelKey, _level);
            writer.NextValue();
            writer.WriteKeyValue(RankKey, _rank);
            writer.NextValue();
            writer.WriteKeyValue(StaminaKey, Stamina);
            writer.NextValue();
            writer.WriteKeyValue(StaminaTsKey, StaminaTs);
            writer.NextValue();
            writer.WriteKeyValue(ModeKey, Mode);
            writer.NextValue();
            writer.WriteKeyValue(OccupationKey, (InParty ? CompanionOccupationKind.Party : CompanionOccupationKind.None).ToString().ToLowerInvariant());
            writer.NextValue();
            writer.WriteKeyValue(CooldownEndsKey, _cooldownEnds);
            writer.NextValue();
            writer.WriteKeyValue(NewSkillsKey, _newSkillIds);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x44f267c
        public void MaterializeStamina(double max, double regenPerSecond, double now)
        {
            Stamina = GetStamina(max, regenPerSecond, now);
            StaminaTs = now;
        }
    }
}
