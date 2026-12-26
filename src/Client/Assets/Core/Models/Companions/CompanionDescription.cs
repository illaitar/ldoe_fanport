// PORTED_CLASS: Assets.Core.Models.Companions.CompanionDescription
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly HashSet<string> _statIds = new HashSet<string>();
        private readonly Dictionary<string, CompanionSkillDescription> _skills = new Dictionary<string, CompanionSkillDescription>();
        private readonly Dictionary<string, CompanionCommandDescription> _commands = new Dictionary<string, CompanionCommandDescription>();
        private readonly Dictionary<(string, int, int), (bool, double)> _resolvedStats = new Dictionary<(string, int, int), (bool, double)>();

        // PORTED_RVA: 0x44f5368
        public string AvatarId { get; }

        // PORTED_RVA: 0x44f5370
        public string BrainProducerId { get; }

        // PORTED_RVA: 0x44f5378
        public CompanionCampDescription Camp { get; }

        // PORTED_RVA: 0x44f5380
        public IRequirement LeavePartyRequirement { get; }

        // PORTED_RVA: 0x44f5388
        public IReadOnlyCollection<string> StatIds => _statIds;

        // PORTED_RVA: 0x44f5390
        public IReadOnlyList<CompanionLevelDescription> Levels { get; }

        // PORTED_RVA: 0x44f5398
        public IReadOnlyCollection<string> LevelKeys { get; }

        // PORTED_RVA: 0x44f53a0
        public IReadOnlyList<CompanionRankDescription> Ranks { get; }

        // PORTED_RVA: 0x44f53a8
        public IReadOnlyCollection<string> RankKeys { get; }

        // PORTED_RVA: 0x44f53b0
        public IPrice StaminaRestorePrice { get; }

        // PORTED_RVA: 0x44f53b8
        public string StaminaRestoreActionId { get; }

        // PORTED_RVA: 0x44f53c0
        public IReadOnlyDictionary<string, CompanionSkillDescription> Skills => _skills;

        // PORTED_RVA: 0x44f53c8
        public IReadOnlyList<string> Modes { get; }

        // PORTED_RVA: 0x44f53d0
        public string DefaultMode { get; }

        // PORTED_RVA: 0x44f53d8
        public IReadOnlyDictionary<string, CompanionCommandDescription> Commands => _commands;

        // PORTED_RVA: 0x44f53e0
        public string AbilityCommand { get; }

        // PORTED_RVA: 0x44f53e8
        public string UseCommand { get; }

        // PORTED_RVA: 0x44f53f0
        public int MaxLevel => Levels.Count;

        // PORTED_RVA: 0x44f5490
        public int MaxRank => Ranks.Count;

        // PORTED_RVA: 0x44f5530
        public CompanionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvatarId = descrNode.GetString("avatar", string.Empty);
            BrainProducerId = descrNode.GetString("brain", string.Empty);
            Camp = new CompanionCampDescription(descrNode.TryGetNode("camp"));
            LeavePartyRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("leave_party_requirement", Consts.FalseRequirementNode));

            IDictionary<string, object> levelsNode = descrNode.TryGetNode("levels");
            LevelKeys = levelsNode.Keys.ToList();
            Levels = BuildNumbered(levelsNode, node => new CompanionLevelDescription(node));
            for (int level = 1; level <= MaxLevel; level++)
            {
                _statIds.UnionWith(GetLevel(level).Stats.Keys);
            }

            IDictionary<string, object> ranksNode = descrNode.TryGetNode("ranks");
            RankKeys = ranksNode.Keys.ToList();
            Ranks = BuildNumbered(ranksNode, node => new CompanionRankDescription(node));

            Dictionary<string, int> skillUnlockRanks = new Dictionary<string, int>();
            for (int rank = 1; rank <= MaxRank; rank++)
            {
                _statIds.UnionWith(GetRank(rank).Stats.Keys);
                foreach (string skillId in GetRank(rank).SkillIds)
                {
                    skillUnlockRanks.TryAdd(skillId, rank);
                }
            }

            IDictionary<string, object> skillsNode = descrNode.TryGetNode("skills");
            foreach (string skillId in skillsNode.Keys)
            {
                _skills.Add(skillId, new CompanionSkillDescription(skillId, skillUnlockRanks.GetValueOrDefault(skillId, int.MaxValue), skillsNode.GetNode(skillId)));
            }

            StaminaRestorePrice = BuildTypedDescription<IPrice>(descrNode.TryGetNode("stamina_restore_price"));
            StaminaRestoreActionId = descrNode.GetString("stamina_restore_action", string.Empty);
            Modes = descrNode.GetStringList("modes");
            string defaultMode = Modes.Count > 0 ? Modes[0] : string.Empty;
            DefaultMode = descrNode.GetString("default_mode", defaultMode);
            AbilityCommand = descrNode.GetString("ability_command", string.Empty);
            UseCommand = descrNode.GetString("use_command", string.Empty);

            IDictionary<string, object> commandsNode = descrNode.TryGetNode("commands");
            foreach (string commandId in commandsNode.Keys)
            {
                _commands.Add(commandId, new CompanionCommandDescription(commandId, commandsNode.GetNode(commandId)));
            }
        }

        // PORTED_RVA: 0x44f68e4
        public CompanionLevelDescription GetLevel(int level)
        {
            int index = Math.Clamp(level, 1, MaxLevel) - 1;
            return Levels[index];
        }

        // PORTED_RVA: 0x44f69a8
        public CompanionRankDescription GetRank(int rank)
        {
            int index = Math.Clamp(rank, 1, MaxRank) - 1;
            return Ranks[index];
        }

        // PORTED_RVA: 0x44f6b9c
        public int GetMaxLevel(int rank)
        {
            return Math.Clamp(GetRank(rank).MaxLevel, 1, MaxLevel);
        }

        // PORTED_RVA: 0x44f6bdc
        public int GetFirstLevel(int rank)
        {
            return rank < 2 ? 1 : GetMaxLevel(rank - 1);
        }

        // PORTED_RVA: 0x44f6bf4
        public double GetStat(string statId, int level, int rank = int.MaxValue)
        {
            return TryGetStat(statId, level, rank, out double value) ? value : 0.0;
        }

        // PORTED_RVA: 0x44f6d88
        public bool TryGetStat(string statId, int level, out double value)
        {
            return TryGetStat(statId, level, MaxRank, out value);
        }

        // PORTED_RVA: 0x44f6c18
        public bool TryGetStat(string statId, int level, int rank, out double value)
        {
            value = 0.0;
            if (string.IsNullOrEmpty(statId))
            {
                return false;
            }
            (string, int, int) key = (statId, level, rank);
            if (_resolvedStats.TryGetValue(key, out (bool found, double val) cached))
            {
                value = cached.val;
                return cached.found;
            }
            bool found = ResolveStat(statId, level, rank, out value);
            _resolvedStats[key] = (found, value);
            return found;
        }

        // PORTED_RVA: 0x44f6dcc
        private bool ResolveStat(string statId, int level, int rank, out double value)
        {
            value = 0.0;
            int clampedRank = Math.Clamp(rank, 1, MaxRank);
            int minLevel = 1;
            bool foundRank = false;
            for (int r = clampedRank; r > 0; r--)
            {
                int prevMax = r - 1 == 0 ? 1 : GetMaxLevel(r - 1);
                if (level >= prevMax && GetRank(r).Stats.TryGetValue(statId, out value))
                {
                    minLevel = r - 1 == 0 ? 2 : prevMax + 1;
                    foundRank = true;
                    break;
                }
            }

            int clampedLevel = Math.Clamp(level, 1, MaxLevel);
            for (int l = clampedLevel; l >= minLevel; l--)
            {
                if (GetLevel(l).Stats.TryGetValue(statId, out double levelValue))
                {
                    value = levelValue;
                    return true;
                }
            }

            return foundRank;
        }

        // PORTED_RVA: 0x44f6fec
        public bool HasStat(string statId)
        {
            return !string.IsNullOrEmpty(statId) && _statIds.Contains(statId);
        }

        // PORTED_RVA: 0x44f7064
        public bool HasMode(string mode)
        {
            return !string.IsNullOrEmpty(mode) && Modes.Contains(mode);
        }

        // PORTED_RVA: 0x65dd5c0
        private static List<T> BuildNumbered<T>(IDictionary<string, object> node, Func<IDictionary<string, object>, T> build)
        {
            int max = 1;
            foreach (string key in node.Keys)
            {
                if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) && parsed > max)
                {
                    max = parsed;
                }
            }
            List<T> result = new List<T>();
            for (int i = 1; i <= max; i++)
            {
                result.Add(build(node.TryGetNode(i.ToString(CultureInfo.InvariantCulture))));
            }
            return result;
        }
    }
}
