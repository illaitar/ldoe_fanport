// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.CatrinasDialogViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class CatrinasDialogViewDescription
    {
        // PORTED_RVA: 0x50c984c
        // PORTED_RVA: 0x50c9854
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x50c985c
        // PORTED_RVA: 0x50c9864
        public string ActionId { get; private set; }

        // PORTED_RVA: 0x50c986c
        // PORTED_RVA: 0x50c9874
        public string AvatarImage { get; private set; }

        // PORTED_RVA: 0x50c987c
        // PORTED_RVA: 0x50c9884
        public string ButtonLabel { get; private set; }

        // PORTED_RVA: 0x50c988c
        // PORTED_RVA: 0x50c9894
        public string PointsCaption { get; private set; }

        // PORTED_RVA: 0x50c989c
        // PORTED_RVA: 0x50c98a4
        public string DialogDescription { get; private set; }

        // PORTED_RVA: 0x50c98ac
        // PORTED_RVA: 0x50c98b4
        public string CompleteMessage { get; private set; }

        // PORTED_RVA: 0x50c98bc
        // PORTED_RVA: 0x50c98c4
        public int MaxResourceAmount { get; private set; }

        // PORTED_RVA: 0x50c98cc
        // PORTED_RVA: 0x50c98d4
        public string LocationActionId { get; private set; }

        // PORTED_RVA: 0x50c8c98
        public CatrinasDialogViewDescription(IDictionary<string, object> descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
            AvatarImage = descrNode.GetString("avatar_image", string.Empty);
            ButtonLabel = descrNode.GetString("button_label", string.Empty);
            PointsCaption = descrNode.GetString("points_caption", string.Empty);
            DialogDescription = descrNode.GetString("dialog_description", string.Empty);
            CompleteMessage = descrNode.GetString("complete_message", string.Empty);
            LocationActionId = descrNode.GetString("location_action", string.Empty);
            MaxResourceAmount = descrNode.GetInt("max_resource_amount", 0);
        }
    }
}
