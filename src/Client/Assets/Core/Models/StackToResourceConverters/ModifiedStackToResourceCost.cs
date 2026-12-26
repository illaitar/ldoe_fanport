// PORTED_CLASS: Assets.Core.Models.StackToResourceConverters.ModifiedStackToResourceCost
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.StackToResourceConverters
{
    public class ModifiedStackToResourceCost : TypedDescription, IStackToResourceCost, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IStackToResourceCost _cost;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x5bc5fb8
        public ModifiedStackToResourceCost(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> costNode = descrNode.GetNode("cost");
            string costType = costNode.GetString("type");
            _cost = FactoryManager.Factory.Build<IStackToResourceCost>(costType, costType, costNode);
            _amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x5bc6244
        public double GetAmount(IEntity entity, int itemsCount)
        {
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.Set("value", itemsCount);
            args.Set("added_resource_amount_double", _cost.GetAmount(entity, itemsCount));
            return _amount.Generate(entity, args);
        }
    }
}
