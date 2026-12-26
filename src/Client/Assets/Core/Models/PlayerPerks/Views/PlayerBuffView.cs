// PORTED_CLASS: Assets.Core.Models.PlayerPerks.Views.PlayerBuffView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks.Views
{
    public class PlayerBuffView
    {
        // PORTED_RVA: 0x5c99820
        public string RequirementId { get; private set; }

        // PORTED_RVA: 0x5c99830
        public string Icon { get; private set; }

        // PORTED_RVA: 0x5c99840
        public string Caption { get; private set; }

        // PORTED_RVA: 0x5c99850
        public string Description { get; private set; }

        // PORTED_RVA: 0x5c99860
        public string AmountId { get; private set; }

        // PORTED_RVA: 0x5c99870
        public bool ShowArrow { get; private set; }

        // PORTED_RVA: 0x5c99880
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x5c99890
        public ItemPerkGroup? PerkGroup { get; private set; }

        // PORTED_RVA: 0x5c998a0
        public string DogPerkResourceId { get; private set; }

        // PORTED_RVA: 0x5c998b0
        public bool IsTrophyRoadPremium { get; private set; }

        // PORTED_RVA: 0x5c998c0
        public bool IsHudPermanent { get; private set; }

        // PORTED_RVA: 0x5c998d0
        public PlayerBuffView(IDictionary<string, object> descrNode)
        {
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
            Icon = descrNode.GetString("icon", string.Empty);
            Caption = descrNode.GetString("caption", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            AmountId = descrNode.GetString("amount_id", string.Empty);
            ShowArrow = descrNode.GetBool("show_arrow", false);
            ResourceId = descrNode.GetString("resource", string.Empty);
            PerkGroup = descrNode.GetEnum<ItemPerkGroup>("perk_group", null);
            DogPerkResourceId = descrNode.GetString("dog_perk_resource", string.Empty);
            IsTrophyRoadPremium = descrNode.GetBool("trophy_road_premium", false);
            IsHudPermanent = descrNode.GetBool("hud_permanent", false);
        }
    }
}
