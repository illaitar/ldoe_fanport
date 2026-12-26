// PORTED_CLASS: Assets.Core.Models.Users.Migrations.BikeRefactorMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class BikeRefactorMigration : Migration
    {
        private readonly int _gradeToExp;
        private readonly List<string> _gradeResourceIds;
        private readonly Dictionary<string, string> _unlockPatterns;

        // PORTED_RVA: 0x5fba974
        public BikeRefactorMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _gradeToExp = node.GetInt("grade_to_exp", 100);
            _gradeResourceIds = node.GetStringList("grade_resource_ids");
            _unlockPatterns = node.TryGetDictionary("unlock_patterns_for_chopper_unlock");
        }

        // PORTED_RVA: 0x5fbaa5c
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> playerNode = node.GetOrCreateNode("player");
            IDictionary<string, object> transportNode = playerNode.GetOrCreateNode("transport");
            if (transportNode.Count == 0)
            {
                return;
            }

            List<IDictionary<string, object>> cellNodesList = new List<IDictionary<string, object>>();
            List<string> transportKeys = transportNode.Keys.ToList();
            List<string> unlockedPatterns = new List<string>();
            int totalGrade = 0;

            foreach (string transportKey in transportKeys)
            {
                IDictionary<string, object> itemNode = transportNode.GetNode(transportKey);
                FillCellNodeList(itemNode.GetOrCreateNode("slots"), cellNodesList);
                FillCellNodeList(itemNode.GetOrCreateNode("inventories"), cellNodesList);
                IDictionary<string, object> resourcesNode = itemNode.GetOrCreateNode("resources");
                foreach (string gradeResourceId in _gradeResourceIds)
                {
                    if (resourcesNode.ContainsKey(gradeResourceId))
                    {
                        int amount = resourcesNode.GetNode(gradeResourceId).GetInt("amount", 0);
                        totalGrade += amount;
                        if (amount > 0 && _unlockPatterns.TryGetValue(transportKey, out string patternId))
                        {
                            unlockedPatterns.Add(patternId);
                        }
                    }
                }
            }

            int motorcycleAmount = playerNode.GetOrCreateNode("resources").GetOrCreateNode("motorcycle").GetInt("amount", 0);
            IDictionary<string, object> shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            IList<object> shopItems = shopInboxNode.GetObjectList("items");
            while (cellNodesList.Count > 0)
            {
                IDictionary<string, object> cellNode = cellNodesList[0];
                string stackId = cellNode.GetString("stack_id", "");
                IDictionary<string, object> stackNode = cellNode.GetOrCreateNode("stack");
                shopItems.Add(GetShopItemNode(stackId, stackNode));
                cellNodesList.RemoveAt(0);
            }
            if (shopItems.Count > 0)
            {
                shopInboxNode["items"] = shopItems;
                playerNode["shop_inbox"] = shopInboxNode;
            }

            TransportDescription motorcycleDesc = Context.References.Transport["motorcycle"];
            string currentPattern = transportNode.GetOrCreateNode("motorcycle").GetString("paint_pattern", "");
            foreach (string transportKey in transportKeys)
            {
                transportNode.Remove(transportKey);
            }

            IDictionary<string, object> motorcycleNode = transportNode.GetOrCreateNode("motorcycle");
            IDictionary<string, object> motorcycleResources = motorcycleNode.GetOrCreateNode("resources");
            motorcycleNode["paint_pattern"] = "bikepattern_default";

            IList<object> boolFlags = playerNode.GetObjectList("bool_flags");
            if (!boolFlags.Contains("bike_painted_default"))
            {
                boolFlags.Add("bike_painted_default");
            }
            if (!string.IsNullOrEmpty(currentPattern) && currentPattern != "bike_painted_default")
            {
                if (motorcycleDesc.PaintPatterns.TryGetValue(currentPattern, out PaintPatternDescription patternDesc))
                {
                    if (!boolFlags.Contains(patternDesc.RepaintFlag))
                    {
                        boolFlags.Add(patternDesc.RepaintFlag);
                    }
                }
            }
            foreach (string patternId in unlockedPatterns)
            {
                PaintPatternDescription patternDesc = motorcycleDesc.PaintPatterns[patternId];
                if (!boolFlags.Contains(patternDesc.RequirementFlag))
                {
                    boolFlags.Add(patternDesc.RequirementFlag);
                }
                if (!boolFlags.Contains(patternDesc.RepaintFlag))
                {
                    boolFlags.Add(patternDesc.RepaintFlag);
                }
            }
            playerNode["bool_flags"] = boolFlags;

            if (motorcycleAmount > 0)
            {
                IDictionary<string, object> fuelNode = motorcycleResources.GetOrCreateNode("motorcycle_fuel");
                fuelNode["amount"] = motorcycleDesc.Resources.Get<LimitedResourceDescription>("motorcycle_fuel").MaxAmount.GetValue();
                motorcycleResources["motorcycle_fuel"] = fuelNode;
            }

            int exp = _gradeToExp * totalGrade;
            if (exp > 0)
            {
                IDictionary<string, object> expNode = motorcycleResources.GetOrCreateNode("experience");
                expNode["experience"] = exp;
                motorcycleResources["experience"] = expNode;
            }

            motorcycleNode["resources"] = motorcycleResources;
            transportNode["motorcycle"] = motorcycleNode;
            playerNode["transport"] = transportNode;
        }

        // PORTED_RVA: 0x5fbc678
        private Dictionary<string, object> GetShopItemNode(string itemId, IDictionary<string, object> stackNode)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> kvp in stackNode)
            {
                result[kvp.Key] = kvp.Value;
            }
            result["id"] = itemId;
            result["count"] = stackNode.GetInt("amount", 1);
            result["start_ts"] = Context.TsNow.Now;
            return result;
        }

        // PORTED_RVA: 0x5fbbfa0
        private void FillCellNodeList(IDictionary<string, object> inventoriesNode, List<IDictionary<string, object>> cellNodesList)
        {
            foreach (KeyValuePair<string, object> invKvp in inventoriesNode)
            {
                IDictionary<string, object> invNode = (IDictionary<string, object>)invKvp.Value;
                IDictionary<string, object> cellsNode = invNode.GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (string cellKey in cellsNode.Keys)
                {
                    IDictionary<string, object> cellNode = cellsNode.GetNode(cellKey);
                    string stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId) && !Context.References.DragBoxes.ContainsKey(stackId))
                    {
                        cellNodesList.Add(cellNode);
                    }
                }
            }
        }
    }
}
