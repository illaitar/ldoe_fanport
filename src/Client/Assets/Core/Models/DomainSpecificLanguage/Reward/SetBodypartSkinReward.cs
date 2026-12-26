// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBodypartSkinReward
using System.Collections.Generic;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBodypartSkinReward : SetSkinReward
    {
        // PORTED_RVA: 0x4722de4
        public SetBodypartSkinReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4722e78
        protected override void SetSkinBoolFlag(IEntity entity, string skinInventoryStackId)
        {
            CharacterSkin skin = entity.Context.Player.Character.Skins.GetSkin(skinInventoryStackId);
            entity.Get<BoolFlags.BoolFlags>("bool_flags")[skin.Description.BoolFlagId].SetActive(true);
        }
    }
}
