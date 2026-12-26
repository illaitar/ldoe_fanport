// PORTED_CLASS: Assets.Core.Game.Dialogs.RefillRewardCellViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs
{
    public class RefillRewardCellViewDescription
    {
        public string StackId { get; private set; }
        public int StackToResourceConvertion { get; private set; }

        // PORTED_RVA: 0x4d2eee8
        public RefillRewardCellViewDescription(IDictionary<string, object> descrNode)
        {
            StackId = descrNode.GetString("stack_id", "");
            StackToResourceConvertion = descrNode.GetInt("stack_convertion");
        }
    }
}
