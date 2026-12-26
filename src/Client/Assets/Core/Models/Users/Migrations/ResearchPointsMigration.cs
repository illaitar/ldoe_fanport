// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ResearchPointsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Research;
using Assets.Core.Models.Resources.Description;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ResearchPointsMigration : Migration
    {
        private readonly Descriptions<IResourceDescription> _resourceDescriptions;
        private readonly Descriptions<ResearchDescription> _researchDescriptions;
        private readonly int _version;
        private readonly List<int> _points;

        // PORTED_RVA: 0x602b834
        public ResearchPointsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _resourceDescriptions = context.References.ResourceDescriptions;
            _researchDescriptions = context.References.Researches;
            _version = node.GetInt("version", int.MaxValue);
            _points = node.GetIntList("research_points");
        }

        // PORTED_RVA: 0x602b918
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var resourcesNode = playerNode.GetOrCreateNode("resources");
            var experience = resourcesNode.GetOrCreateNode("experience").GetDouble("experience", 0.0);

            var expDescription = _resourceDescriptions.Get<ExperienceResourceDescription>("experience");
            var levels = expDescription.LevelsProgression[0].Levels;
            int levelIndex = 0;
            bool found = false;
            for (int i = 0; i < levels.Count; i++)
            {
                if (experience < levels[i].ExperienceAmount)
                {
                    levelIndex = i;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                levelIndex = 0;
            }

            int researchPoints = _points[levelIndex];
            var researchesNode = playerNode.GetOrCreateNode("researches").GetOrCreateNode("researches");
            foreach (var researchKey in researchesNode.Keys)
            {
                var researchNode = researchesNode.GetNode(researchKey);
                if (researchNode.GetBool("is_bought", false) && _researchDescriptions.ContainsKey(researchKey))
                {
                    var researchDescription = _researchDescriptions[researchKey];
                    if (researchDescription.Price is ResourcePrice resourcePrice)
                    {
                        researchPoints -= resourcePrice.GetAmountValue(null, null);
                    }
                }
            }

            var pointsNode = resourcesNode.GetOrCreateNode("research_points");
            pointsNode["amount"] = Math.Max(0, researchPoints);
            resourcesNode["research_points"] = pointsNode;
            playerNode["resources"] = resourcesNode;
        }
    }
}
