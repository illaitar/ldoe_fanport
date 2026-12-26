// PORTED_CLASS: Assets.Core.Models.Companions.CompanionsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionsDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, CompanionDescription> _companions;
        private readonly Dictionary<string, CompanionDescription> _companionsByAvatar;

        // PORTED_RVA: 0x44f7524
        public int MaxPartySize { get; }

        // PORTED_RVA: 0x44f752c
        public IReadOnlyDictionary<string, CompanionDescription> Companions => _companions;

        // PORTED_RVA: 0x44f7534
        public Dictionary<string, CompanionDescription>.ValueCollection All => _companions.Values;

        // PORTED_RVA: 0x44f7584
        public CompanionsDescription(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            _companions = new Dictionary<string, CompanionDescription>();
            _companionsByAvatar = new Dictionary<string, CompanionDescription>();
            MaxPartySize = descrNode.GetInt("max_party_size", 1);

            IDictionary<string, object> companionsNode = descrNode.TryGetNode("companions");
            if (companionsNode == null)
            {
                return;
            }

            foreach (string key in companionsNode.Keys)
            {
                CompanionDescription companion = new CompanionDescription(key, companionsNode.GetNode(key));
                _companions.Add(key, companion);
                if (!string.IsNullOrEmpty(companion.AvatarId))
                {
                    _companionsByAvatar[companion.AvatarId] = companion;
                }
            }
        }

        // PORTED_RVA: 0x44f7a74
        public bool CanResolve(string companionId)
        {
            return string.IsNullOrEmpty(companionId) || _companions.ContainsKey(companionId);
        }

        // PORTED_RVA: 0x44f7aec
        public bool TryGetByAvatar(string avatarId, out CompanionDescription description)
        {
            if (string.IsNullOrEmpty(avatarId))
            {
                description = null;
                return false;
            }

            return _companionsByAvatar.TryGetValue(avatarId, out description);
        }

        // PORTED_RVA: 0x44f7b88
        public bool HasSkill(string companionId, string skillId)
        {
            return GetCandidates(companionId).Any(companion => companion.Skills.ContainsKey(skillId));
        }

        // PORTED_RVA: 0x44f7df4
        public bool HasCommand(string companionId, string commandId)
        {
            return GetCandidates(companionId).Any(companion => companion.Commands.ContainsKey(commandId));
        }

        // PORTED_RVA: 0x44f7ef8
        public bool HasStat(string companionId, string statId)
        {
            return GetCandidates(companionId).Any(companion => companion.HasStat(statId));
        }

        // PORTED_RVA: 0x44f7c8c
        private IEnumerable<CompanionDescription> GetCandidates(string companionId)
        {
            if (string.IsNullOrEmpty(companionId))
            {
                return _companions.Values;
            }

            if (_companions.TryGetValue(companionId, out CompanionDescription companion))
            {
                return new[] { companion };
            }

            return Array.Empty<CompanionDescription>();
        }
    }
}
