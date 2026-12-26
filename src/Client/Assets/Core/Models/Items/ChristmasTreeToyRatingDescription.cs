// PORTED_CLASS: Assets.Core.Models.Items.ChristmasTreeToyRatingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Items
{
    public class ChristmasTreeToyRatingDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly IDictionary<string, object> _toysMap;
        private readonly global::Assets.Core.Models.Arguments.Arguments _args;

        // PORTED_RVA: 0x5d53ab0
        public ChristmasTreeToyRatingDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _toysMap = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("toys_map"));
            _args = new global::Assets.Core.Models.Arguments.Arguments();
        }

        // PORTED_RVA: 0x5d53b7c
        public bool ContainStack(string stackId)
        {
            return _toysMap.ContainsKey(stackId);
        }

        // PORTED_RVA: 0x5d53c28
        public double GetRatingPoints(Player player, IInventoryStack stack)
        {
            string amountId = _toysMap.GetString(stack.GetDescription().Id);
            IAmount amount = player.References.Amounts[amountId].Amount;
            _args.Set("grade", GetGrade(stack));
            return amount.Generate(player, _args);
        }

        // PORTED_RVA: 0x5d53ea8
        private double GetGrade(IInventoryStack stack)
        {
            return stack is DurabilityInventoryStack durabilityStack ? durabilityStack.Durability : 0d;
        }
    }
}
