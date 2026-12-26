// PORTED_CLASS: Assets.Core.Models.PlayerPerks.ItemPerkGradeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class ItemPerkGradeDescription : PlayerPerkGradeDescription
    {
        // PORTED_RVA: 0x5c94408
        public int Grade { get; }

        // PORTED_RVA: 0x5c94410
        public ItemPerkGradeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Grade = descrNode.GetInt("grade", 0);
        }
    }
}
