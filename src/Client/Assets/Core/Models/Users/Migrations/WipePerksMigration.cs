// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WipePerksMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class WipePerksMigration : Migration
    {
        private readonly float _playerCharacterMaxHealth;
        private readonly List<string> _removePerkIds;
        private readonly HashSet<string> _ignorePerkIds;
        private readonly HashSet<string> _defaultPerkIds;
        private readonly IDictionary<string, object> _wipeResources;

        // PORTED_RVA: 0x603be98
        public WipePerksMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _defaultPerkIds = new HashSet<string>
            {
                "auto_mode_perk",
                "stealth_mode_perk"
            };
            _playerCharacterMaxHealth = node.GetFloat("player_character_max_health_amount", 0f);
            _ignorePerkIds = new HashSet<string>(node.GetStringList("ignore_perk_ids"));
            _removePerkIds = node.GetStringList("remove_perk_ids");
            _wipeResources = node.GetNode("wipe_resources");
        }

        // PORTED_RVA: 0x603c0a8
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> player = node.GetNode("player");
            IDictionary<string, object> resources = player.GetOrCreateNode("resources");
            if (player.ContainsKey("character"))
            {
                IDictionary<string, object> stats = player.GetNode("character").GetOrCreateNode("stats");
                if (stats.ContainsKey("health"))
                {
                    IDictionary<string, object> health = stats.GetNode("health");
                    int amount = health.GetInt("amount", 0);
                    if (_playerCharacterMaxHealth < (float)amount)
                    {
                        health["amount"] = _playerCharacterMaxHealth;
                    }

                    health["boost"] = 0f;
                }
            }

            foreach (string key in _wipeResources.Keys)
            {
                if (resources.ContainsKey(key))
                {
                    IDictionary<string, object> res = resources.GetNode(key);
                    res["amount"] = _wipeResources.GetFloat(key, 0f);
                }
            }

            if (!player.ContainsKey("perks"))
            {
                return;
            }

            IDictionary<string, object> perks = player.GetNode("perks");
            foreach (string removeId in _removePerkIds)
            {
                perks.Remove(removeId);
            }

            int claimedPerkPoints = 0;
            foreach (KeyValuePair<string, object> kvp in perks)
            {
                if (!_ignorePerkIds.Contains(kvp.Key))
                {
                    IDictionary<string, object> perkNode = perks.GetNode(kvp.Key);
                    perkNode["current_grade"] = 0;
                }
                else if (!_defaultPerkIds.Contains(kvp.Key))
                {
                    claimedPerkPoints += perks.GetNode(kvp.Key).GetInt("current_grade", 0);
                }
            }

            IDictionary<string, object> claimedPerkPointsNode = resources.GetOrCreateNode("claimed_perk_points");
            claimedPerkPointsNode["amount"] = claimedPerkPoints;
            resources["claimed_perk_points"] = claimedPerkPointsNode;
        }
    }
}
