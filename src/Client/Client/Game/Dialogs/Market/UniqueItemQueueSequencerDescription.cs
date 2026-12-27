// PORTED_CLASS: Client.Game.Dialogs.Market.UniqueItemQueueSequencerDescription
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Client.Game.Dialogs.Market
{
    public sealed class UniqueItemQueueSequencerDescription : ItemSequencerDescriptionBase
    {
        // PORTED_RVA: 0x512819c
        public UniqueItemQueueSequencerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x51281c8
        public override IEnumerable<int> GetIndicesSequence(
            GameManager manager,
            int slotsCount,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems)
        {
            HashSet<int> alreadyUsedIndexes = new HashSet<int>();
            HashSet<int> fallbackQueue = new HashSet<int>();
            HashSet<string> usedGroups = new HashSet<string>();
            int yielded = 0;

            for (int i = 0; i < items.Count && yielded < slotsCount; i++)
            {
                if (alreadyUsedIndexes.Contains(i))
                {
                    continue;
                }

                if (items[i].NextRewardIndex >= 0)
                {
                    int selected = FindItemIndexInQueue(manager, items, exceededItems, i, alreadyUsedIndexes);
                    if (selected != i)
                    {
                        fallbackQueue.Add(i);
                    }

                    alreadyUsedIndexes.Add(selected);
                    yielded++;
                    yield return selected;
                }
                else if (string.IsNullOrEmpty(items[i].GroupId))
                {
                    alreadyUsedIndexes.Add(i);
                    yielded++;
                    yield return i;
                }
                else if (usedGroups.Add(items[i].GroupId))
                {
                    int selected = SelectItemFromGroup(manager, items, exceededItems, i);
                    if (selected >= 0)
                    {
                        yielded++;
                        yield return selected;
                    }
                }
            }

            foreach (int fallbackIndex in fallbackQueue)
            {
                if (yielded >= slotsCount)
                {
                    break;
                }

                yielded++;
                yield return fallbackIndex;
            }
        }

        // PORTED_RVA: 0x51282d0
        private int FindItemIndexInQueue(
            GameManager manager,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems,
            int index,
            HashSet<int> alreadyUsedIndexes)
        {
            HashSet<int> visited = new HashSet<int>();
            int cur = index;
            while (cur >= 0 && cur < items.Count && visited.Add(cur))
            {
                if (!alreadyUsedIndexes.Contains(cur) && CheckCanUseItem(manager, items[cur], exceededItems))
                {
                    return cur;
                }

                cur = items[cur].NextRewardIndex;
            }

            return index;
        }

        // PORTED_RVA: 0x51285c0
        private bool CheckCanUseItem(
            GameManager manager,
            IBlackMarketItemDescription itemDescription,
            HashSet<string> exceededItems)
        {
            if (itemDescription.NextRewardIndex < 0)
            {
                return true;
            }

            return !exceededItems.Contains(itemDescription.GetTrackingId(manager));
        }
    }
}
