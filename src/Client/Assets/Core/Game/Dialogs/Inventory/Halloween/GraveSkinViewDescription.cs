// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.GraveSkinViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class GraveSkinViewDescription : Description
    {
        // PORTED_RVA: 0x50cb138
        // PORTED_RVA: 0x50cb140
        public int Amount { get; private set; }

        // PORTED_RVA: 0x50cb148
        // PORTED_RVA: 0x50cb150
        public string StackId { get; private set; }

        // PORTED_RVA: 0x50cb158
        // PORTED_RVA: 0x50cb160
        public string GraveRewardId { get; private set; }

        // PORTED_RVA: 0x50cb168
        // PORTED_RVA: 0x50cb170
        public string OnceGraveRewardId { get; private set; }

        // PORTED_RVA: 0x50caff4
        public GraveSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
            StackId = descrNode.GetString("stack_id", string.Empty);
            GraveRewardId = descrNode.GetString("grave_reward_id", string.Empty);
            OnceGraveRewardId = descrNode.GetString("once_grave_reward_id", string.Empty);
        }
    }
}
