// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateKittenBoxInboxReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CreateKittenBoxInboxReward : Reward
    {
        private readonly string _stack;
        private readonly string _generationData;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x46e0828
        public string StackId => _stack;

        // PORTED_RVA: 0x46e0830
        public string GenerationDataKey => _generationData;

        // PORTED_RVA: 0x46e0838
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x46e0840
        public CreateKittenBoxInboxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _generationData = descrNode.GetString("generation_data", "");
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 1));
        }

        // PORTED_RVA: 0x46e0a3c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IShopInbox shopInbox = entity.Get<IShopInbox>("shop_inbox");
            ShopInboxItemDescription itemDescription = entity.Context.References.ShopInboxItemsDescription.Items[_stack];
            ShopInboxItemGroupDescription groupDescription = entity.Context.References.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
            KittenBoxInventoryStackDescription stackDescription = entity.Context.References.InventoryStacks.Get<KittenBoxInventoryStackDescription>(itemDescription.StackId);
            string generationData = string.IsNullOrEmpty(_generationData) ? stackDescription.GenerationDataKey : _generationData;
            int amount = (int)_amount.Generate(entity, arguments);
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "count", amount },
                { "is_new", true },
                { "generation_data", generationData }
            };
            IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(groupDescription.Type, data, groupDescription, itemDescription);
            shopInbox.Add(item, entity);
            entity.Context.AnalyticsManager.SendGetKittenBox(item.Description.Id + "_" + generationData, "create_kitten_box_inbox_reward", amount);
            return new CreateKittenBoxInboxRewardResult(this, data);
        }
    }
}
