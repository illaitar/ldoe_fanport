// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerkDescription : Description
    {
        // PORTED_RVA: 0x51ee638
        public string Type { get; }

        // PORTED_RVA: 0x51ee640
        public string TitleTerm { get; }

        // PORTED_RVA: 0x51ee648
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x51ee650
        public string[] DescriptionParameters { get; }

        // PORTED_RVA: 0x51ee658
        public string IconPath { get; }

        // PORTED_RVA: 0x51ee660
        public string ActivationFlagId { get; }

        // PORTED_RVA: 0x51ee668
        public IRequirement AccessRequirement { get; }

        // PORTED_RVA: 0x51ee670
        public IReward AcceptReward { get; }

        // PORTED_RVA: 0x51ee678
        public IReward ResetReward { get; }

        // PORTED_RVA: 0x51ee680
        public PerkDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Type = descrNode.GetString("type", "");
            TitleTerm = descrNode.GetString("title", "");
            DescriptionTerm = descrNode.GetString("description", "");
            DescriptionParameters = descrNode.GetStringList("description_parameters").ToArray();
            IconPath = descrNode.GetString("icon", "");
            ActivationFlagId = descrNode.GetString("activation_flag_id", "");
            AccessRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            AcceptReward = BuildTypedDescription<IReward>(descrNode.GetNode("accept_reward"));
            ResetReward = BuildTypedDescription<IReward>(descrNode.GetNode("reset_reward"));
        }

        // PORTED_RVA: 0x51ed810
        public bool IsApplied(IEntity entity)
        {
            BoolFlags boolFlags = entity.TryGet<BoolFlags>("bool_flags");
            if (boolFlags != null && boolFlags.TryGetValue(ActivationFlagId, out var flag))
            {
                return flag.IsActive;
            }
            return false;
        }

        // PORTED_RVA: 0x51ee364
        public string GetDescriptionTextWithParameters()
        {
            string translation = LocalizationManager.GetTermTranslation(DescriptionTerm);
            if (DescriptionParameters.Length == 0)
            {
                return translation;
            }
            return string.Format(translation, DescriptionParameters);
        }
    }
}
