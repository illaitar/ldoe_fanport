// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PerksRebalanceMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PerksRebalanceMigration : Migration
    {
        private readonly IList<PerkGroup> _groups = new List<PerkGroup>();

        // PORTED_RVA: 0x60006c8
        public PerksRebalanceMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var perkGroups = node.GetNodeList("perk_groups");
            foreach (var groupNode in perkGroups)
            {
                _groups.Add(new PerkGroup(groupNode));
            }
        }

        // PORTED_RVA: 0x6000bf0
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var perksNode = playerNode.GetOrCreateNode("perks");
            foreach (var perkGroup in _groups)
            {
                MigratePerk(resourcesNode, perksNode, perkGroup);
            }

            playerNode["resources"] = resourcesNode;
            playerNode["perks"] = perksNode;
        }

        // PORTED_RVA: 0x6001014
        private static void MigratePerk(IDictionary<string, object> resourcesNode, IDictionary<string, object> perksNode, PerkGroup perkGroup)
        {
            int totalGrades = 0;
            foreach (var perkId in perkGroup.Perks)
            {
                var perkNode = perksNode.GetOrCreateNode(perkId);
                totalGrades += perkNode.GetInt("current_grade", 0);
            }

            double maxExperience = perkGroup.ExperienceTable[perkGroup.ExperienceTable.Count - 1];
            var experienceNode = resourcesNode.GetOrCreateNode(perkGroup.ExperienceResource);
            var experienceAmount = experienceNode.GetDouble("amount", 0.0);

            int currentLevel;
            if (experienceAmount <= maxExperience)
            {
                currentLevel = 0;
                for (int i = 0; i < perkGroup.ExperienceTable.Count; i++)
                {
                    currentLevel = i;
                    if (experienceAmount < perkGroup.ExperienceTable[i])
                    {
                        break;
                    }
                }
            }
            else
            {
                currentLevel = perkGroup.ExperienceTable.Count - 1;
            }

            if (currentLevel < totalGrades)
            {
                experienceNode["amount"] = (double)perkGroup.ExperienceTable[totalGrades - 1];
                resourcesNode[perkGroup.ExperienceResource] = experienceNode;
            }
            else if (maxExperience < experienceAmount)
            {
                experienceNode["amount"] = maxExperience;
                resourcesNode[perkGroup.ExperienceResource] = experienceNode;
            }

            var usedPointsNode = resourcesNode.GetOrCreateNode(perkGroup.UsedPointsResource);
            var usedPointsAmount = usedPointsNode.GetDouble("amount", 0.0);
            if (totalGrades < 1 && usedPointsAmount == totalGrades)
            {
                return;
            }

            usedPointsNode["amount"] = totalGrades;
            resourcesNode[perkGroup.UsedPointsResource] = usedPointsNode;
        }
    }
}
