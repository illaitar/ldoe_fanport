// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingSpecialRewardViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingSpecialRewardViewDescription : Description
    {
        // PORTED_RVA: 0x5123acc
        public bool IsActive { get; }

        // PORTED_RVA: 0x5123ad4
        public string SpriteId { get; }

        // PORTED_RVA: 0x5123adc
        public IAmount Amount { get; }

        // PORTED_RVA: 0x5123ae4
        public string Description { get; }

        // PORTED_RVA: 0x5121dc0
        public ZombieHuntingSpecialRewardViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsActive = descrNode.GetBool("is_active", true);
            SpriteId = descrNode.GetString("sprite", "");
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
            Description = descrNode.GetString("description", "");
        }
    }
}
