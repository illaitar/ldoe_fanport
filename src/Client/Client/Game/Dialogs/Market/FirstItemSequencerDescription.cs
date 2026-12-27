// PORTED_CLASS: Client.Game.Dialogs.Market.FirstItemSequencerDescription
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Client.Game.Dialogs.Market
{
    public sealed class FirstItemSequencerDescription : ItemSequencerDescriptionBase
    {
        // PORTED_RVA: 0x5126570
        public FirstItemSequencerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x512659c
        public override IEnumerable<int> GetIndicesSequence(
            GameManager manager,
            int slotsCount,
            IReadOnlyList<IBlackMarketItemDescription> items,
            HashSet<string> exceededItems)
        {
            HashSet<string> usedGroups = new HashSet<string>();
            int yielded = 0;

            for (int i = 0; i < items.Count && yielded < slotsCount; i++)
            {
                string groupId = items[i].GroupId;
                if (string.IsNullOrEmpty(groupId))
                {
                    yielded++;
                    yield return i;
                }
                else if (!usedGroups.Contains(groupId))
                {
                    usedGroups.Add(groupId);
                    int selected = SelectItemFromGroup(manager, items, exceededItems, i);
                    if (selected >= 0)
                    {
                        yielded++;
                        yield return selected;
                    }
                }
            }
        }
    }
}
