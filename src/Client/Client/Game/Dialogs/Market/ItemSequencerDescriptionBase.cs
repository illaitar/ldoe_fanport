// PORTED_CLASS: Client.Game.Dialogs.Market.ItemSequencerDescriptionBase
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Client.Game.Dialogs.Market
{
    public abstract class ItemSequencerDescriptionBase : TypedDescription, IItemSequencerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5126594
        protected ItemSequencerDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x0
        public abstract IEnumerable<int> GetIndicesSequence(
            GameManager manager,
            int slotsCount,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems);

        // PORTED_RVA: 0x5126c88
        protected int SelectItemFromGroup(
            GameManager manager,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems,
            int index)
        {
            string groupId = items[index].GroupId;
            bool found = false;
            int bestIndex = -1;
            int bestPriority = int.MinValue;

            for (int i = index; i < items.Count; i++)
            {
                if (items[i].GroupId == groupId &&
                    CheckCanUseItemFromGroup(manager, items[i], exceededItems) &&
                    items[i].PriorityInGroup > bestPriority)
                {
                    bestPriority = items[i].PriorityInGroup;
                    bestIndex = i;
                    found = true;
                }
            }

            return found ? bestIndex : -1;
        }

        // PORTED_RVA: 0x51272e0
        private bool CheckCanUseItemFromGroup(
            GameManager manager,
            IBlackMarketItemDescription itemDescription,
            HashSet<string> exceededItems)
        {
            if (exceededItems.Contains(itemDescription.GetTrackingId(manager)))
            {
                return false;
            }

            return itemDescription.CheckGroupRequirement(manager);
        }
    }
}
