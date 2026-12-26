// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RecountCharactersMoveSpeedMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RecountCharactersMoveSpeedMigration : Migration
    {
        private readonly IDictionary<string, float> _avatars = new Dictionary<string, float>();

        // PORTED_RVA: 0x6009d80
        public RecountCharactersMoveSpeedMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var avatarsNode = node.GetNode("avatars");
            foreach (var avatarPair in avatarsNode)
            {
                _avatars[avatarPair.Key] = avatarsNode.GetFloat(avatarPair.Key, 0f);
            }
        }

        // PORTED_RVA: 0x600a174
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var effectsNode = characterNode.GetOrCreateNode("effects");
            var effectsList = effectsNode.GetNodeList("effects");

            double maximumMoveBlend = 1.0;
            foreach (var effectNode in effectsList)
            {
                if (effectNode.GetString("id", "") == "move_deceleration")
                {
                    maximumMoveBlend = 0.5;
                    break;
                }
            }

            var statsNode = characterNode.GetOrCreateNode("stats");
            var maxMoveBlendNode = statsNode.GetOrCreateNode("maximum_move_blend");
            maxMoveBlendNode["amount"] = maximumMoveBlend;
            statsNode["maximum_move_blend"] = maxMoveBlendNode;

            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var charactersNode = locationNode.GetOrCreateNode("characters");
                var itemsNode = charactersNode.GetOrCreateNode("items");
                foreach (var itemKey in itemsNode.Keys)
                {
                    var itemEntry = itemsNode.GetNode(itemKey);
                    var itemNode = itemEntry.GetOrCreateNode("item");
                    var avatarId = itemNode.GetString("avatar_id", "");
                    if (!_avatars.ContainsKey(avatarId))
                    {
                        continue;
                    }

                    var itemStatsNode = itemNode.GetOrCreateNode("stats");
                    if (!itemStatsNode.ContainsKey("move_speed"))
                    {
                        continue;
                    }

                    var moveSpeed = itemStatsNode.GetOrCreateNode("move_speed").GetDouble("amount", 0.0);
                    if (itemNode.GetOrCreateNode("states").GetOrCreateNode("player_stealth").GetBool("activated", false))
                    {
                        moveSpeed /= 0.363;
                    }

                    var avatarMoveSpeed = _avatars[avatarId];
                    double charMaxMoveBlend = 0.0;
                    if (avatarMoveSpeed != 0f)
                    {
                        charMaxMoveBlend = moveSpeed / avatarMoveSpeed;
                    }

                    var charMaxMoveBlendNode = itemStatsNode.GetOrCreateNode("maximum_move_blend");
                    charMaxMoveBlendNode["amount"] = charMaxMoveBlend;
                    itemStatsNode["maximum_move_blend"] = charMaxMoveBlendNode;
                }
            }
        }
    }
}
