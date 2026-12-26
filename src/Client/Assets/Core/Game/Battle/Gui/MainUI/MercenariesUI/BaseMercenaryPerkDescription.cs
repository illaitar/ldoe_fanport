// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.BaseMercenaryPerkDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class BaseMercenaryPerkDescription : Description
    {
        // PORTED_RVA: 0x4cf6770
        public ILabel PerkSpriteIdLabel { get; }

        // PORTED_RVA: 0x4cf6778
        public IAmount ProgressBarColorNumber { get; }

        // PORTED_RVA: 0x4cf6780
        public IRequirement CheckActive { get; }

        // PORTED_RVA: 0x4cf6788
        public IRequirement CheckAvailable { get; }

        // PORTED_RVA: 0x4cf6790
        public IReward UpReward { get; }

        // PORTED_RVA: 0x4cf6798
        public List<string> TrackingResourceIds { get; }

        // PORTED_RVA: 0x4cf67a0
        public List<string> TrackingLocationResourceIds { get; }

        // PORTED_RVA: 0x4cf67a8
        public List<string> TrackingTriggerIds { get; }

        // PORTED_RVA: 0x4cf67b0
        protected BaseMercenaryPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PerkSpriteIdLabel = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue("perk_sprite_id_label", string.Empty) });
            ProgressBarColorNumber = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("progress_bar_color_number", string.Empty) });
            CheckActive = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("check_active"));
            CheckAvailable = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("check_available"));
            UpReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("up_reward"));
            TrackingResourceIds = descrNode.GetStringList("tracking_resource_ids");
            TrackingLocationResourceIds = descrNode.GetStringList("tracking_location_resource_ids");
            TrackingTriggerIds = descrNode.GetStringList("tracking_trigger_ids");
        }
    }
}
