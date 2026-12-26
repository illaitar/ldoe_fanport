// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingRewardDescriptionAccordingThreat
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    public sealed class ProcessingRewardDescriptionAccordingThreat
    {
        // PORTED_RVA: 0x4f7f418
        public IAmount BpPointsAmount { get; }

        // PORTED_RVA: 0x4f7f420
        public IAmount LootResourceAmount { get; }

        // PORTED_RVA: 0x4f7f428
        public IAmount ThirdResourceAmount { get; }

        // PORTED_RVA: 0x4f7f430
        public IRequirement ThirdResourceRequirement { get; }

        // PORTED_RVA: 0x4f7b464
        public ProcessingRewardDescriptionAccordingThreat(GameManager manager, IDictionary<string, object> descrNode)
        {
            string thirdResourceAmountId = descrNode.GetString("third_resource_amount_id", "0");
            ThirdResourceAmount = manager.References.Amounts[thirdResourceAmountId].Amount;
            string bpPointsAmountId = descrNode.GetString("bp_points_amount_id", "0");
            BpPointsAmount = manager.References.Amounts[bpPointsAmountId].Amount;
            string lootResourceAmountId = descrNode.GetString("loot_resource_amount_id", "0");
            LootResourceAmount = manager.References.Amounts[lootResourceAmountId].Amount;
            string thirdResourceRequirementId = descrNode.GetString("third_resource_requirement_id", "true_requirement");
            ThirdResourceRequirement = manager.References.Requirements[thirdResourceRequirementId].Requirement;
        }
    }
}
