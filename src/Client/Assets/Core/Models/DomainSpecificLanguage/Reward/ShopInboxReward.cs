// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ShopInboxReward
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ShopInboxReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly IAmount _amount;

        public string Stack
        {
            // PORTED_RVA: 0x4729798
            get => _stack;
        }

        public string StackId
        {
            // PORTED_RVA: 0x47297a0
            get => _stack;
        }

        public IAmount RawAmount
        {
            // PORTED_RVA: 0x47297a8
            get => _amount;
        }

        // PORTED_RVA: 0x47297b0
        public RewardInfoData RewardInfoData { get; }

        // PORTED_RVA: 0x47297b8
        public ShopInboxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            RewardInfoData = new RewardInfoData("reward_info_data", descrNode.TryGetNode("reward_info_data"));
            _stack = descrNode.GetString("stack", string.Empty);
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 1));
        }

        // PORTED_RVA: 0x47299e8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IShopInbox shopInbox = entity.Get<IShopInbox>("shop_inbox");
            ShopInboxItemDescription itemDescription = entity.Context.References.ShopInboxItemsDescription.Items[_stack];
            ShopInboxItemGroupDescription groupDescription = entity.Context.References.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
            int count = GetAmount(entity, arguments);
            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                { "count", count },
                { "is_new", true }
            };
            IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(groupDescription.Type, initNode, groupDescription, itemDescription);
            shopInbox.Add(item, entity);
            ShopInboxRewardResult result = new ShopInboxRewardResult(Type, _stack, count);
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x472a094
        public IInventoryStack GetInventoryStack(IEntity entity, IArguments arguments = null)
        {
            InventoryStackDescription description = entity.Context.References.InventoryStacks[_stack];
            IInventoryStack inventoryStack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
            inventoryStack.ChangeAmount(GetAmount(entity, arguments));
            inventoryStack.SetAdditionalData(AdditionalData);
            return inventoryStack;
        }

        // PORTED_RVA: 0x4729f18
        public int GetAmount(IEntity entity, IArguments arguments = null)
        {
            return Convert.ToInt32(_amount.Generate(entity, arguments));
        }
    }
}
