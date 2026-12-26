// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActPremiumImageDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActPremiumImageDescription : Description
    {
        public string SpriteId;
        public float OffsetX;
        public float OffsetY;

        // PORTED_RVA: 0x52e4e08
        public ActPremiumImageDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpriteId = descrNode.GetString("sprite_id", "");
            OffsetX = descrNode.GetFloat("offset_x", 0f);
            OffsetY = descrNode.GetFloat("offset_y", 0f);
        }
    }
}
