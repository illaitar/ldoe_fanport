// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.BunkerHardReputationRewardViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class BunkerHardReputationRewardViewDescription
    {
        // PORTED_RVA: 0x50c3974
        // PORTED_RVA: 0x50c397c
        public bool IsModification { get; private set; }

        // PORTED_RVA: 0x50c3984
        // PORTED_RVA: 0x50c398c
        public string StackId { get; private set; }

        // PORTED_RVA: 0x50c3994
        // PORTED_RVA: 0x50c399c
        public string RewardIcon { get; private set; }

        // PORTED_RVA: 0x50c39a4
        // PORTED_RVA: 0x50c39ac
        public string Caption { get; private set; }

        // PORTED_RVA: 0x50c39b4
        // PORTED_RVA: 0x50c39bc
        public string Description { get; private set; }

        // PORTED_RVA: 0x50c39c4
        public BunkerHardReputationRewardViewDescription(IDictionary<string, object> descrNode)
        {
            IsModification = descrNode.GetBool("is_modification", false);
            StackId = descrNode.GetString("stack_id", string.Empty);
            RewardIcon = descrNode.GetString("reward_icon", string.Empty);
            Caption = descrNode.GetString("caption", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
        }
    }
}
