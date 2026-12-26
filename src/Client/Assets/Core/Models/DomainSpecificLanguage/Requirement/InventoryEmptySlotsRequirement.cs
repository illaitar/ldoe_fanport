// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryEmptySlotsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InventoryEmptySlotsRequirement : InventoryEmptySlotsRequirementBase
    {
        private readonly IDictionary<string, IntPrivate> _rewardStacksAmounts;

        // PORTED_RVA: 0x475b590
        public InventoryEmptySlotsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _rewardStacksAmounts = new Dictionary<string, IntPrivate>();
            IDictionary<string, object> amountsNode = descrNode.TryGetNode("reward_stacks_amounts");
            foreach (string key in amountsNode.Keys)
            {
                _rewardStacksAmounts.Add(key, new IntPrivate(amountsNode.GetInt(key, 1)));
            }
        }

        // PORTED_RVA: 0x47645f0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetCountNecessaryFreeCells(entity, RequiredStacksCollection(entity)) <= GetCountFreeCells(entity);
        }

        // PORTED_RVA: 0x47646dc
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Context.Player.Get<IInventories>(_inventory);
        }

        // PORTED_RVA: 0x4764640
        private IEnumerable<IInventoryStack> RequiredStacksCollection(IEntity entity)
        {
            foreach (KeyValuePair<string, IntPrivate> pair in _rewardStacksAmounts)
            {
                IInventoryStack stack = entity.Context.References.GetInventoryStack(pair.Key, pair.Value.GetValue());
                if (stack.DefaultMaxAmount() == 1)
                {
                    for (int i = 0; i < pair.Value.GetValue(); i++)
                    {
                        yield return stack;
                    }
                }
                else
                {
                    yield return stack;
                }
            }
        }
    }
}
