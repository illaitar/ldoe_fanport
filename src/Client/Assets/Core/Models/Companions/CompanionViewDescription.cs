// PORTED_CLASS: Assets.Core.Models.Companions.CompanionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Shop.ShopRedirect;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionViewDescription : global::Assets.Core.Models.Description.Description
    {
        public const string DefaultLevelUpSound = "sounds_character_level_up";
        public const string DefaultRankUpSound = "sounds_interface_battlepass_level_up";

        private readonly Dictionary<string, CompanionEntryViewDescription> _skills;
        private readonly Dictionary<string, CompanionEntryViewDescription> _modes;
        private readonly Dictionary<string, CompanionEntryViewDescription> _commands;
        private readonly Dictionary<string, CompanionEntryViewDescription> _stats;

        // PORTED_RVA: 0x44f89c0
        public string Name { get; }

        // PORTED_RVA: 0x44f89c8
        public string Description { get; }

        // PORTED_RVA: 0x44f89d0
        public string Portrait { get; }

        // PORTED_RVA: 0x44f89d8
        public string HudPortrait { get; }

        // PORTED_RVA: 0x44f89e0
        public string PreviewPrefab { get; }

        // PORTED_RVA: 0x44f89e8
        public string LevelUpSound { get; }

        // PORTED_RVA: 0x44f89f0
        public string RankUpSound { get; }

        // PORTED_RVA: 0x44f89f8
        public CompanionEntryViewDescription Buff { get; }

        // PORTED_RVA: 0x44f8a00
        public CompanionEntryViewDescription FireBuff { get; }

        // PORTED_RVA: 0x44f8a08
        public IReadOnlyList<string> FireAttackIds { get; }

        // PORTED_RVA: 0x44f8a10
        public ShopRedirectDescription UpgradeShopRedirect { get; }

        // PORTED_RVA: 0x44f8a18
        public IReadOnlyList<string> StatIds { get; }

        // PORTED_RVA: 0x44f8a20
        public CompanionViewDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            Portrait = descrNode.GetString("portrait", string.Empty);
            HudPortrait = descrNode.GetString("hud_portrait", string.Empty);
            PreviewPrefab = descrNode.GetString("preview_prefab", string.Empty);
            LevelUpSound = descrNode.GetString("level_up_sound", DefaultLevelUpSound);
            RankUpSound = descrNode.GetString("rank_up_sound", DefaultRankUpSound);

            IDictionary<string, object> buffNode = descrNode.TryGetNode("buff");
            Buff = new CompanionEntryViewDescription("buff", buffNode);

            IDictionary<string, object> fireBuffNode = descrNode.TryGetNode("fire_buff");
            FireBuff = new CompanionEntryViewDescription("fire_buff", fireBuffNode);
            FireAttackIds = fireBuffNode.GetStringList("attack_types");

            IDictionary<string, object> redirectNode = descrNode.TryGetNode("upgrade_shop_redirect");
            UpgradeShopRedirect = redirectNode.Count > 0
                ? BuildTypedDescription<ShopRedirectDescription>(redirectNode)
                : ShopRedirectDescription.Empty;

            _skills = BuildEntries(descrNode.TryGetNode("skills"));
            _modes = BuildEntries(descrNode.TryGetNode("modes"));
            _commands = BuildEntries(descrNode.TryGetNode("commands"));
            _stats = BuildEntries(descrNode.TryGetNode("stats"));
            StatIds = new List<string>(_stats.Keys);
        }

        // PORTED_RVA: 0x44f9384
        public bool IsFireAttack(string attackId)
        {
            if (string.IsNullOrEmpty(attackId))
            {
                return false;
            }

            return FireAttackIds.Contains(attackId);
        }

        // PORTED_RVA: 0x44f93f4
        public CompanionEntryViewDescription GetSkill(string skillId)
        {
            return Get(_skills, skillId);
        }

        // PORTED_RVA: 0x44f94a4
        public CompanionEntryViewDescription GetStat(string statId)
        {
            return Get(_stats, statId);
        }

        // PORTED_RVA: 0x44f94ac
        public CompanionEntryViewDescription GetMode(string modeId)
        {
            return Get(_modes, modeId);
        }

        // PORTED_RVA: 0x44f94b4
        public CompanionEntryViewDescription GetCommand(CompanionCommandDescription command)
        {
            CompanionEntryViewDescription entry = Get(_commands, command.Id);
            CompanionEntryViewDescription skill = Get(_skills, command.SkillId);
            return entry.WithFallback(skill);
        }

        // PORTED_RVA: 0x44f8fa8
        private static Dictionary<string, CompanionEntryViewDescription> BuildEntries(IDictionary<string, object> node)
        {
            Dictionary<string, CompanionEntryViewDescription> entries = new Dictionary<string, CompanionEntryViewDescription>();
            if (node == null)
            {
                return entries;
            }

            foreach (string key in node.Keys)
            {
                IDictionary<string, object> entryNode = node.GetNode(key);
                entries.Add(key, new CompanionEntryViewDescription(key, entryNode));
            }

            return entries;
        }

        // PORTED_RVA: 0x44f93fc
        private static CompanionEntryViewDescription Get(Dictionary<string, CompanionEntryViewDescription> entries, string id)
        {
            if (id != null && entries.TryGetValue(id, out CompanionEntryViewDescription entry))
            {
                return entry;
            }

            return CompanionEntryViewDescription.Empty;
        }
    }
}
