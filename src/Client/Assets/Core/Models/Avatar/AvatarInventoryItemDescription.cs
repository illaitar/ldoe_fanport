// PORTED_CLASS: Assets.Core.Models.Avatar.AvatarInventoryItemDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar
{
    public class AvatarInventoryItemDescription
    {
        public readonly string ItemId;
        public readonly int MinAmount;
        public readonly int MaxAmount;

        // PORTED_RVA: 0x5f3c5d0
        public AvatarInventoryItemDescription(IList<object> descrNode)
        {
            ItemId = descrNode.GetString(0, string.Empty);
            List<int> amounts = descrNode.GetIntList(1);
            MinAmount = amounts[0];
            MaxAmount = amounts[1];
        }
    }
}
