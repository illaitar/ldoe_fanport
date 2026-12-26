// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SelfRaidReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SelfRaidReward : Reward
    {
        private readonly string _raidDescriptionId;
        private readonly string _shareRevengeInventoryId;
        private readonly IRequirement _shareRequirement;
        private readonly IAmount _amount;
        private readonly IReward _failReward;

        // PORTED_RVA: 0x4721cbc
        public SelfRaidReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _raidDescriptionId = descrNode.GetString("raid_description_id", "");
            _shareRevengeInventoryId = descrNode.GetString("share_revenge_inventory_id", "");
            _shareRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("share_requirement"));
            _failReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("fail_reward"));
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 1));
        }

        // PORTED_RVA: 0x4721f40
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            double amount = _amount.Generate(entity);
            if (amount <= 0.0)
            {
                return _failReward.Award(entity, arguments);
            }

            Player player = (Player)entity;
            IInventories revengeInventory;
            if (!string.IsNullOrEmpty(_shareRevengeInventoryId) && _shareRequirement.Check(player, arguments))
            {
                revengeInventory = player.Get<PlayerInventoriesModel>("player_inventories").Get(_shareRevengeInventoryId);
                revengeInventory.ClearCells();
            }
            else
            {
                RaidDescription raidDescription = player.References.Raids[_raidDescriptionId];
                InventoryDescription inventoryDescription = player.References.Inventories[raidDescription.InventoryId];
                Dictionary<string, object> emptyDict = new Dictionary<string, object>();
                revengeInventory = new Inventories(null, true, emptyDict);
                revengeInventory.AddInventory(new Inventory(null, "inventory", 0, inventoryDescription, revengeInventory.Owned, emptyDict));
            }

            LocationModel location = (LocationModel)arguments.GetEntity("location");
            Raid raid = new Raid(player, location, _raidDescriptionId);
            raid.BuildGraph(false);
            HashSet<string> fullTollsSet = raid.GetFullTollsSet();
            raid.PlayOfflineRaids(revengeInventory, (int)amount, fullTollsSet);
            List<IDictionary<string, int>> lootStacks = new List<IDictionary<string, int>>(raid.Stat.OverallLooted);
            SelfRaidRewardResult result = new SelfRaidRewardResult("self_raid", lootStacks, raid.Stat.OverallStolenCost);
            location.EnqueueRaidResult(result);
            raid.Stat.OverallLooted.Clear();
            return result;
        }
    }
}
