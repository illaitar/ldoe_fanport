// PORTED_CLASS: Assets.Core.Models.StackToResourceConverters.StackToLimitedResourceExchange
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.StackToResourceConverters
{
    public class StackToLimitedResourceExchange : TypedDescription, IStackToResourceExchange, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IReward _reward;

        public IStackToResourceCost StackCost { get; }
        public string Resource { get; }
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5bc7d6c
        public StackToLimitedResourceExchange(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> costNode = descrNode.TryGetNode("cost");
            string costType = costNode.GetString("type");
            StackCost = FactoryManager.Factory.Build<IStackToResourceCost>(costType, costType, costNode);
            Resource = descrNode.GetString("resource");
            AnalyticsCategory = descrNode.GetString("analytics_category");
            _reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }

        // PORTED_RVA: 0x5bc8004
        public double Make(IEntity entity, IInventoryCell cell)
        {
            LimitedResource resource = entity.Get<IResourceCollection>("resources").Get<LimitedResource>(Resource);
            float maximum = resource.Maximum;
            double currentAmount = resource.GetAmount();
            if (currentAmount >= maximum)
            {
                return 0d;
            }

            int needItems = (int)Math.Ceiling((float)((maximum - currentAmount) / StackCost.GetAmount(entity, 1)));
            int stackAmount = cell.Stack.GetAmount();
            int count = Math.Min(needItems, stackAmount);
            cell.Stack.ChangeAmount(-count);
            if (stackAmount - count <= 0)
            {
                cell.Clear();
            }

            double addedAmount = StackCost.GetAmount(entity, count);
            resource.SetAmount(currentAmount + addedAmount);
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.Set("value", count);
            args.Set("added_resource_amount", addedAmount.ToString(CultureInfo.InvariantCulture));
            args.Set("added_resource_amount_double", addedAmount);
            _reward.Award(entity, args);
            return addedAmount;
        }

        // PORTED_RVA: 0x5bc8784
        public double Make(IEntity entity, IInventoryCell cell, int maxItems)
        {
            LimitedResource resource = entity.Get<IResourceCollection>("resources").Get<LimitedResource>(Resource);
            float maximum = resource.Maximum;
            double currentAmount = resource.GetAmount();
            if (currentAmount >= maximum)
            {
                return 0d;
            }

            int needItems = (int)Math.Ceiling((float)((maximum - currentAmount) / StackCost.GetAmount(entity, 1)));
            int stackAmount = cell.Stack.GetAmount();
            int count = Math.Min(Math.Min(needItems, stackAmount), maxItems);
            cell.Stack.ChangeAmount(-count);
            if (stackAmount - count <= 0)
            {
                cell.Clear();
            }

            double addedAmount = StackCost.GetAmount(entity, count);
            resource.SetAmount(currentAmount + addedAmount);
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.Set("value", count);
            args.Set("added_resource_amount", addedAmount.ToString(CultureInfo.InvariantCulture));
            args.Set("added_resource_amount_double", addedAmount);
            _reward.Award(entity, args);
            return addedAmount;
        }
    }
}
