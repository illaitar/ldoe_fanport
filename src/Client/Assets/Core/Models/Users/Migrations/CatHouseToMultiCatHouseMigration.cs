// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CatHouseToMultiCatHouseMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class CatHouseToMultiCatHouseMigration : Migration
    {
        private const string _oldFurnitureId = "furniture_cat_house";
        private const string _newFurnitureId = "furniture_multi_cat_house";
        private const int _targetRank = 4;
        private readonly Dictionary<string, (string, int)> _skipRewards;
        private readonly string _kittenBoxStackId;
        private readonly int _kittenBoxAmount;
        private readonly string _kittenGenerationData;

        // PORTED_RVA: 0x5fc3b78
        public CatHouseToMultiCatHouseMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _skipRewards = new Dictionary<string, (string, int)>();
            IDictionary<string, object> skipRewardsNode = node.TryGetNode("skip_rewards");
            foreach (KeyValuePair<string, object> kvp in skipRewardsNode)
            {
                IList<object> list = kvp.Value as IList<object>;
                _skipRewards[kvp.Key] = (list.GetString(0, ""), list.GetInt(1, 0));
            }
            _kittenBoxStackId = node.GetString("kitten_box_stack_id", "");
            _kittenBoxAmount = node.GetInt("kitten_box_amount", 0);
            _kittenGenerationData = node.GetString("kitten_generation_data", "");
        }

        // PORTED_RVA: 0x5fc4050
        public override void Migrate(IDictionary<string, object> node)
        {
            MultiWorkbenchFurnitureBuildingDescription furnitureDesc = (MultiWorkbenchFurnitureBuildingDescription)Context.References.BuilderFurnitures[_newFurnitureId];
            List<string> workbenchIds = furnitureDesc.WorkbenchIds;
            int workbenchesCount = workbenchIds.Count;
            IWorkbenchDescription workbenchDesc = Context.References.Workbenches[workbenchIds[0]];
            string inputInventoryId = workbenchDesc.InputInventory;
            string outputInventoryId = workbenchDesc.OutputInventory;

            IDictionary<string, object> locationsNode = node.TryGetNode("locations");
            IDictionary<string, object> playerNode = node.GetOrCreateNode("player");
            playerNode.GetOrCreateNode("shop_inbox");
            IDictionary<string, object> playerInventoriesNode = playerNode.GetOrCreateNode("player_inventories");
            List<MigrationsInboxItemInfo> inboxItems = new List<MigrationsInboxItemInfo>();

            bool kittenBoxAdded = false;
            bool catAdded = false;

            foreach (KeyValuePair<string, object> locKvp in locationsNode)
            {
                IDictionary<string, object> locationNode = locationsNode.GetNode(locKvp.Key);
                IDictionary<string, object> furnitureItems = locationNode.GetOrCreateNode("builder")
                    .GetOrCreateNode("furnitures")
                    .GetOrCreateNode("items");
                IDictionary<string, object> charactersItems = locationNode.GetOrCreateNode("characters")
                    .GetOrCreateNode("items");

                foreach (KeyValuePair<string, object> furnKvp in furnitureItems)
                {
                    IDictionary<string, object> furnitureNode = furnitureItems.GetNode(furnKvp.Key);
                    if (furnitureNode.GetString("description_id", "") == _oldFurnitureId)
                    {
                        furnitureNode["description_id"] = _newFurnitureId;
                        IDictionary<string, object> buildingNode = furnitureNode.GetOrCreateNode("building");
                        IDictionary<string, object> workbenchNode = buildingNode.TryGetNode("workbench");
                        RemoveOldCatCharacter(workbenchNode, charactersItems);

                        int catCellIndex;
                        if (catAdded)
                        {
                            catCellIndex = -1;
                        }
                        else
                        {
                            catCellIndex = AddReplacementCatToInventory(playerInventoriesNode);
                        }
                        if (!kittenBoxAdded)
                        {
                            AddKittenBoxesToInbox(inboxItems);
                        }
                        CollectSkipReward(workbenchNode, inboxItems);
                        CollectOutputRewards(workbenchNode, inboxItems);
                        RewriteWorkbench(workbenchNode, catCellIndex, outputInventoryId);
                        kittenBoxAdded = true;
                        ConvertToMultiWorkbench(buildingNode, workbenchNode, workbenchesCount, inputInventoryId, outputInventoryId);
                        catAdded = true;
                    }
                }
            }

            if (inboxItems.Count > 0)
            {
                MigrationHelper.AddToShopInboxItems(Context, node, inboxItems);
            }
        }

        // PORTED_RVA: 0x5fc4b68
        private static void RemoveOldCatCharacter(IDictionary<string, object> workbenchNode, IDictionary<string, object> charactersNode)
        {
            string catCharId = workbenchNode.GetString("cat_character_id", "");
            if (!string.IsNullOrEmpty(catCharId))
            {
                charactersNode.Remove(catCharId);
            }
        }

        // PORTED_RVA: 0x5fc4c74
        private int AddReplacementCatToInventory(IDictionary<string, object> playerInventoriesNode)
        {
            IDictionary<string, object> catsAtHomeNode = playerInventoriesNode.GetOrCreateNode("cats_at_home");
            IDictionary<string, object> invPartNode = catsAtHomeNode.GetOrCreateNode("0");
            IDictionary<string, object> cellsNode = invPartNode.GetOrCreateNode("inventory").GetOrCreateNode("cells");
            invPartNode["id"] = "cats_at_home";
            IDictionary<string, object> cellNode = cellsNode.GetOrCreateNode("0");
            cellNode["stack_id"] = "adult_cat_stack";
            cellNode["stack"] = CreateCatStackNode();
            cellsNode["0"] = cellNode;
            Dictionary<string, object> invNode = new Dictionary<string, object>
            {
                { "cells", cellsNode }
            };
            invPartNode["inventory"] = invNode;
            catsAtHomeNode["0"] = invPartNode;
            playerInventoriesNode["cats_at_home"] = catsAtHomeNode;
            return 0;
        }

        // PORTED_RVA: 0x5fc6408
        private IDictionary<string, object> CreateCatStackNode()
        {
            CatsDescription catsDesc = Context.References.CatsDescription;
            int exp = catsDesc.RankExperienceRanges[_targetRank - 1].Item1;
            List<object> rewards = GenerateCatRandomRewards(catsDesc);
            return new Dictionary<string, object>
            {
                { "name", "Leo" },
                { "gender", 0 },
                { "breed", 0 },
                { "color", 7 },
                { "experience", exp },
                { "rewards", rewards },
                { "in_house", true },
                { "busy", false }
            };
        }

        // PORTED_RVA: 0x5fc66bc
        private static List<object> GenerateCatRandomRewards(CatsDescription description)
        {
            List<object> result = new List<object>();
            for (int i = 1; i < 5; i++)
            {
                if (description.RewardsByRank.TryGetValue(i, out Dictionary<string, IWeightReward> rankRewards) && rankRewards.Count != 0)
                {
                    result.Add(PickWeightedReward(rankRewards));
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5fc5168
        private void AddKittenBoxesToInbox(List<MigrationsInboxItemInfo> inboxItems)
        {
            if (string.IsNullOrEmpty(_kittenBoxStackId) || _kittenBoxAmount <= 0)
            {
                return;
            }
            inboxItems.Add(new MigrationsInboxItemInfo(_kittenBoxStackId, _kittenBoxAmount, string.Empty, _kittenGenerationData));
        }

        // PORTED_RVA: 0x5fc6824
        private static string PickWeightedReward(Dictionary<string, IWeightReward> rankRewards)
        {
            List<(string, float)> weighted = new List<(string, float)>();
            float totalWeight = 0f;
            foreach (KeyValuePair<string, IWeightReward> kvp in rankRewards)
            {
                float weight = (float)kvp.Value.Weight.Generate(null, null);
                weighted.Add((kvp.Key, weight));
                totalWeight += weight;
            }
            if (weighted.Count == 0 || totalWeight <= 0f)
            {
                return null;
            }
            float roll = Random.Range(0f, totalWeight);
            float acc = 0f;
            foreach ((string key, float weight) in weighted)
            {
                acc += weight;
                if (acc > roll)
                {
                    return key;
                }
            }
            return weighted[weighted.Count - 1].Item1;
        }

        // PORTED_RVA: 0x5fc5274
        private void CollectSkipReward(IDictionary<string, object> workbenchNode, List<MigrationsInboxItemInfo> inboxItems)
        {
            bool isWorking = workbenchNode.GetBool("is_working", false);
            string recipe = workbenchNode.GetString("recipe", "");
            if (!isWorking)
            {
                return;
            }
            if (!_skipRewards.TryGetValue(recipe, out (string id, int count) reward))
            {
                return;
            }
            inboxItems.Add(new MigrationsInboxItemInfo(reward.id, reward.count, string.Empty, string.Empty));
        }

        // PORTED_RVA: 0x5fc541c
        private static void CollectOutputRewards(IDictionary<string, object> workbenchNode, List<MigrationsInboxItemInfo> inboxItems)
        {
            IDictionary<string, object> outputInventories = workbenchNode.TryGetNode("output_inventories");
            if (outputInventories == null)
            {
                return;
            }
            foreach (KeyValuePair<string, object> invKvp in outputInventories)
            {
                IDictionary<string, object> cellsNode = outputInventories.GetNode(invKvp.Key)
                    .GetOrCreateNode("inventory")
                    .GetOrCreateNode("cells");
                foreach (KeyValuePair<string, object> cellKvp in cellsNode)
                {
                    IDictionary<string, object> cellNode = cellsNode.GetNode(cellKvp.Key);
                    string stackId = cellNode.GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId))
                    {
                        IDictionary<string, object> stackNode = cellNode.GetOrCreateNode("stack");
                        int amount = stackNode.GetInt("amount", 1);
                        string slots = stackNode.GetString("slots", string.Empty);
                        string generationData = stackNode.GetString("generation_data", string.Empty);
                        inboxItems.Add(new MigrationsInboxItemInfo(stackId, amount, slots, generationData));
                        cellNode.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5fc5c64
        private static void RewriteWorkbench(IDictionary<string, object> workbenchNode, int catCellIndex, string outputInventoryId)
        {
            workbenchNode["cat_index"] = catCellIndex;
            workbenchNode["cat_character_id"] = "";
            workbenchNode["points"] = 0;
            workbenchNode["is_working"] = false;
            workbenchNode["recipe"] = "";
            IDictionary<string, object> outputInv0 = workbenchNode.GetOrCreateNode("output_inventories").GetOrCreateNode("0");
            outputInv0["id"] = outputInventoryId;
            Dictionary<string, object> invNode = new Dictionary<string, object>
            {
                { "cells", new Dictionary<string, object>() }
            };
            outputInv0["inventory"] = invNode;
        }

        // PORTED_RVA: 0x5fc617c
        private static void ConvertToMultiWorkbench(IDictionary<string, object> buildingNode, IDictionary<string, object> firstWorkbenchNode, int workbenchesCount, string inputInventoryId, string outputInventoryId)
        {
            List<object> workbenches = new List<object>(workbenchesCount);
            workbenches.Add(firstWorkbenchNode);
            for (int i = 1; i < workbenchesCount; i++)
            {
                workbenches.Add(CreateEmptyWorkbenchNode(inputInventoryId, outputInventoryId));
            }
            buildingNode.Remove("workbench");
            buildingNode["workbenches"] = workbenches;
        }

        // PORTED_RVA: 0x5fc6cf8
        private static IDictionary<string, object> CreateEmptyWorkbenchNode(string inputInventoryId, string outputInventoryId)
        {
            return new Dictionary<string, object>
            {
                { "cat_index", -1 },
                { "cat_character_id", "" },
                { "points", 0 },
                { "input_inventories", MigrationHelper.CreateEmptyInventoryPartNode(inputInventoryId) },
                { "output_inventories", MigrationHelper.CreateEmptyInventoryPartNode(outputInventoryId) }
            };
        }
    }
}
