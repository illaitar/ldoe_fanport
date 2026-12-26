// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public static class MigrationHelper
    {
        // PORTED_RVA: 0x5fed490
        public static void AddSortItem(Dictionary<string, List<IDictionary<string, object>>> sortedItems, IDictionary<string, object> newItem, int stackMaxAmount)
        {
            string id = newItem.GetString("id", "");
            if (!sortedItems.TryGetValue(id, out List<IDictionary<string, object>> list))
            {
                list = new List<IDictionary<string, object>>();
                sortedItems[id] = list;
            }
            else
            {
                IDictionary<string, object> lastItem = list.Last();
                int lastCount = lastItem.GetInt("count", 0);
                int freeSpace = GetStackFreeSpace(newItem, lastItem, stackMaxAmount, lastCount);
                int newCount = newItem.GetInt("count", 0);
                if (freeSpace > 0)
                {
                    if (newCount - freeSpace == 0 || newCount < freeSpace)
                    {
                        lastItem["count"] = newCount + lastCount;
                        return;
                    }
                    lastItem["count"] = freeSpace + lastCount;
                    newItem["count"] = newCount - freeSpace;
                }
            }
            list.Add(newItem);
        }

        // PORTED_RVA: 0x5fed880
        private static int GetStackFreeSpace(IDictionary<string, object> newItem, IDictionary<string, object> lastItem, int stackMaxAmount, int count)
        {
            string lastSlots = lastItem.GetString("slots", "");
            string newSlots = newItem.GetString("slots", "");
            if (lastSlots != newSlots)
            {
                return 0;
            }
            return stackMaxAmount - count;
        }

        // PORTED_RVA: 0x5fed938
        public static double GetResourceValue(IDictionary<string, object> node, string resourceId)
        {
            return node.GetOrCreateNode("player")
                .GetOrCreateNode("resources")
                .GetOrCreateNode(resourceId)
                .GetDouble("amount", 0d);
        }

        // PORTED_RVA: 0x5fed9f4
        public static bool GetBoolFlagValue(IDictionary<string, object> node, string boolFlagId)
        {
            return node.GetOrCreateNode("player")
                .GetObjectList("bool_flags")
                .Contains(boolFlagId);
        }

        // PORTED_RVA: 0x5fedaf0
        public static bool GetTrophyRoadChapterPartCompletedState(IDictionary<string, object> node, string chapterId, string partId)
        {
            IDictionary<string, object> targetNode = node.GetOrCreateNode("player")
                .TryGetNode("trophy_road")
                .TryGetNode("chapters")
                .TryGetNode(chapterId);
            if (!string.IsNullOrEmpty(partId))
            {
                targetNode = targetNode.TryGetNode("parts").TryGetNode(partId);
            }
            return targetNode.GetBool("completed", false);
        }

        // PORTED_RVA: 0x5fedc14
        public static int GetQuestState(IDictionary<string, object> node, string questId)
        {
            IDictionary<string, object> questsNode = node.GetOrCreateNode("player").GetOrCreateNode("quests_new");
            if (!questsNode.ContainsKey(questId))
            {
                return 0;
            }
            return questsNode.GetNode(questId).GetInt("state", 0);
        }

        // PORTED_RVA: 0x5fe2044
        public static void AddToShopInboxItems(MigrationContext context, IDictionary<string, object> node, IEnumerable<MigrationsInboxItemInfo> items)
        {
            IDictionary<string, object> playerNode = node.GetOrCreateNode("player");
            IDictionary<string, object> shopInboxNode = playerNode.GetOrCreateNode("shop_inbox");
            IList<object> itemsList = shopInboxNode.GetObjectList("items");
            int index = shopInboxNode.GetInt("index", 0);
            IDictionary<string, int> existentItems = GetExistentInboxItemsWithIds(itemsList);

            foreach (MigrationsInboxItemInfo item in items)
            {
                if (existentItems.ContainsKey(item.Id))
                {
                    IDictionary<string, object> itemNode = itemsList[existentItems[item.Id]].AsNode();
                    bool slotsMatch = (!itemNode.ContainsKey("slots") && string.IsNullOrEmpty(item.Slots)) ||
                                      itemNode.GetString("slots", "") == item.Slots;
                    bool generationDataMatch = (!itemNode.ContainsKey("generation_data") && string.IsNullOrEmpty(item.GenerationData)) ||
                                               itemNode.GetString("generation_data", "") == item.GenerationData;
                    if (slotsMatch && generationDataMatch)
                    {
                        itemNode["count"] = itemNode.GetLong("count", 0L) + item.Count;
                        continue;
                    }
                }

                Dictionary<string, object> newItem = new Dictionary<string, object>();
                newItem["id"] = item.Id;
                newItem["count"] = item.Count;
                newItem["uid"] = index;
                newItem["start_ts"] = context.TsNow.Now;
                if (!string.IsNullOrEmpty(item.Slots))
                {
                    newItem["slots"] = item.Slots;
                }
                if (!string.IsNullOrEmpty(item.GenerationData))
                {
                    newItem["generation_data"] = item.GenerationData;
                }
                existentItems[item.Id] = itemsList.Count;
                itemsList.Add(newItem);
                index++;
            }

            shopInboxNode["index"] = index;
            shopInboxNode["items"] = itemsList;
        }

        // PORTED_RVA: 0x5fedd60
        public static IDictionary<string, int> GetExistentInboxItemsWithIds(IList<object> shopInboxItems)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            for (int i = 0; i < shopInboxItems.Count; i++)
            {
                string id = shopInboxItems[i].AsNode().GetString("id", "");
                if (!result.ContainsKey(id))
                {
                    result[id] = i;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5fedf7c
        public static void ApplyToAllCharacters(IDictionary<string, object> node, Action<IDictionary<string, object>> action)
        {
            IDictionary<string, object> characterNode = node.GetNode("player").GetOrCreateNode("character");
            action(characterNode);
            IDictionary<string, object> locationsNode = node.GetOrCreateNode("locations");
            foreach (KeyValuePair<string, object> locationKvp in locationsNode)
            {
                IDictionary<string, object> itemsNode = locationsNode.GetNode(locationKvp.Key)
                    .GetOrCreateNode("characters")
                    .GetOrCreateNode("items");
                foreach (KeyValuePair<string, object> charKvp in itemsNode)
                {
                    IDictionary<string, object> itemNode = itemsNode.GetNode(charKvp.Key).GetOrCreateNode("item");
                    action(itemNode);
                }
            }
        }

        // PORTED_RVA: 0x5fe149c
        public static void ApplyToStashedCharacters(IDictionary<string, object> node, Action<IDictionary<string, object>> action)
        {
            IDictionary<string, object> stashNode = node.GetNode("player").GetOrCreateNode("stash");
            foreach (KeyValuePair<string, object> stashKvp in stashNode)
            {
                IDictionary<string, object> itemsNode = stashNode.GetNode(stashKvp.Key).GetOrCreateNode("items");
                foreach (KeyValuePair<string, object> itemKvp in itemsNode)
                {
                    IDictionary<string, object> itemNode = itemsNode.GetNode(itemKvp.Key).GetOrCreateNode("item");
                    action(itemNode);
                }
            }
        }

        // PORTED_RVA: 0x5fee598
        public static IDictionary<string, object> CreateInboxItemFromInventoryStack(string stackId, IDictionary<string, object> stack, ITsNow now)
        {
            int amount = stack.GetInt("amount", 1);
            string slots = stack.GetString("slots", string.Empty);
            Dictionary<string, object> result = new Dictionary<string, object>();
            result["id"] = stackId;
            result["count"] = amount;
            result["start_ts"] = now.Now;
            if (!string.IsNullOrEmpty(slots))
            {
                result["slots"] = slots;
            }
            return result;
        }

        // PORTED_RVA: 0x5fee7e0
        public static void MoveFromInventoryToInbox(IDictionary<string, object> inventoryNode, IList<object> inboxItemsList, ITsNow tsNow)
        {
            IDictionary<string, object> cellsNode = inventoryNode.GetOrCreateNode("inventory").GetOrCreateNode("cells");
            foreach (KeyValuePair<string, object> kvp in cellsNode)
            {
                IDictionary<string, object> cellNode = cellsNode.GetNode(kvp.Key);
                string stackId = cellNode.GetString("stack_id", "");
                if (!string.IsNullOrEmpty(stackId))
                {
                    IDictionary<string, object> stackNode = cellNode.GetOrCreateNode("stack");
                    IDictionary<string, object> inboxItem = CreateInboxItemFromInventoryStack(stackId, stackNode, tsNow);
                    inboxItemsList.Add(inboxItem);
                    cellNode.Clear();
                }
            }
        }

        // PORTED_RVA: 0x5feec9c
        public static IDictionary<string, object> CreateEmptyInventoryPartNode(string inventoryId)
        {
            Dictionary<string, object> root = new Dictionary<string, object>();
            Dictionary<string, object> part = new Dictionary<string, object>();
            part["id"] = inventoryId;
            Dictionary<string, object> inventory = new Dictionary<string, object>();
            inventory["cells"] = new Dictionary<string, object>();
            part["inventory"] = inventory;
            root["0"] = part;
            return root;
        }
    }
}
