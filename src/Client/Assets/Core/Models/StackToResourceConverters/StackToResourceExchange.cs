// PORTED_CLASS: Assets.Core.Models.StackToResourceConverters.StackToResourceExchange
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.StackToResourceConverters
{
    public class StackToResourceExchange : TypedDescription, IStackToResourceExchange, ITypedDescription, IDescription, IIdentified, ITyped
    {
        protected readonly IReward _reward;

        public IStackToResourceCost StackCost { get; }
        public string Resource { get; }
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5bc657c
        public StackToResourceExchange(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> costNode = descrNode.TryGetNode("cost");
            string costType = costNode.GetString("type");
            StackCost = FactoryManager.Factory.Build<IStackToResourceCost>(costType, costType, costNode);
            Resource = descrNode.GetString("resource");
            AnalyticsCategory = descrNode.GetString("analytics_category");
            _reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }

        // PORTED_RVA: 0x5bc6b10
        public virtual double Make(IEntity entity, IInventoryCell cell)
        {
            IInventoryStack stack = cell.Stack;
            cell.Clear();
            int count = stack.GetAmount();
            double addedAmount = StackCost.GetAmount(entity, count);
            IResource resource = entity.Get<IResourceCollection>("resources")[Resource];
            resource.SetAmount(resource.GetAmount() + addedAmount);
            global::Assets.Core.Models.Arguments.Arguments args = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
            args.Set("value", count);
            args.Set("added_resource_amount", addedAmount.ToString(CultureInfo.InvariantCulture));
            args.Set("added_resource_amount_double", addedAmount);
            args.AddEntity("player", entity.Context.Player);
            args.AddEntity("character", entity.Context.Player.Character);
            args.AddEntity("location", entity.Context.Location);
            _reward.Award(entity, args);
            args.Release();
            return addedAmount;
        }

        // PORTED_RVA: 0x5bc7628
        public virtual double Make(IEntity entity, IInventoryCell cell, int maxItems)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[Resource];
            int stackAmount = cell.Stack.GetAmount();
            int count = Math.Min(maxItems, stackAmount);
            cell.Stack.ChangeAmount(-count);
            if (stackAmount - count <= 0)
            {
                cell.Clear();
            }

            double addedAmount = StackCost.GetAmount(entity, count);
            resource.SetAmount(resource.GetAmount() + addedAmount);
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.Set("value", count);
            args.Set("added_resource_amount", addedAmount.ToString(CultureInfo.InvariantCulture));
            args.Set("added_resource_amount_double", addedAmount);
            _reward.Award(entity, args);
            return addedAmount;
        }
    }
}
