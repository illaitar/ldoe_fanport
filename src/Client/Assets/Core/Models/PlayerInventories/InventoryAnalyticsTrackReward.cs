// PORTED_CLASS: Assets.Core.Models.PlayerInventories.InventoryAnalyticsTrackReward
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class InventoryAnalyticsTrackReward : Reward
    {
        private readonly string _inventory;
        private readonly string _category;
        private readonly string _action;
        private readonly string _label;
        private readonly bool _sendToDb;
        private readonly bool _sendToDevToDev;

        // PORTED_RVA: 0x5c9b42c
        public InventoryAnalyticsTrackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _category = descrNode.GetString("category", "");
            _action = descrNode.GetString("action", "");
            _label = descrNode.GetString("label", "");
            _sendToDb = descrNode.GetBool("send_to_db", true);
            _sendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
        }

        // PORTED_RVA: 0x5c9b5e0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            string category = arguments != null && arguments.ContainsKey("category")
                ? arguments.GetString("category", "")
                : _category;
            string action = arguments != null && arguments.ContainsKey("action")
                ? arguments.GetString("action", "")
                : _action;
            string label = arguments != null && arguments.ContainsKey("label")
                ? arguments.GetString("label", "")
                : _label;

            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            HashSet<string> blackList = new HashSet<string>();
            if (arguments != null && arguments.ContainsKey("black_list"))
            {
                blackList = (HashSet<string>)arguments.GetObject("black_list");
            }

            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty() && !blackList.Contains(cell.Id))
                    {
                        string stackId = cell.Stack.Id;
                        int amount = cell.Stack.GetAmount();
                        GameManager.Instance.AnalyticsManager.CustomTrack(_sendToDb, _sendToDevToDev, category, action, label, amount, stackId);
                    }
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
