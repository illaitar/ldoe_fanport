// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.BattlerData;
using Models.Model.Battler.Missions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionDescription : Description
    {
        public new string Id { get; }
        public string ExpeditionLabelTerm { get; }
        public string ExpeditionDescriptionTerm { get; }
        public string ExpeditionBlockedTerm { get; }
        public string ExpeditionImage { get; }
        public string SequenceId { get; }
        public IRequirement ShowRequirement { get; }

        // PORTED_RVA: 0x518735c
        public ExpeditionDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Id = descrNode.GetString("id", "");
            ExpeditionLabelTerm = descrNode.GetString("expedition_label", "");
            ExpeditionDescriptionTerm = descrNode.GetString("expedition_description", "");
            ExpeditionBlockedTerm = descrNode.GetString("expedition_blocked_label", "");
            ExpeditionImage = descrNode.GetString("expedition_image", "");
            SequenceId = descrNode.GetString("sequence_id", "");
            ShowRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_requirement", Consts.FalseRequirementNode));
        }

        // PORTED_RVA: 0x51857f4
        public string GetCurrentMissionId(IBattlerModel battlerModel)
        {
            if (!BattlerMissionSequenceDescription.Enum.TryFromId(SequenceId, out BattlerMissionSequenceDescription sequence))
            {
                return null;
            }

            foreach (IBattlerMissionDescription missionDesc in sequence.Missions)
            {
                IEither<IValue, IBattlerMission> mission = battlerModel.Get(missionDesc.Id);
                if (mission.IsLeft || !mission.AsRight.IsOnceCompleted)
                {
                    return missionDesc.Id;
                }
            }

            return sequence.Missions.Last().Id;
        }

        // PORTED_RVA: 0x5185ee8
        public bool IsLastMissionsCompleted(IBattlerModel battlerModel)
        {
            if (!BattlerMissionSequenceDescription.Enum.TryFromId(SequenceId, out BattlerMissionSequenceDescription sequence))
            {
                return false;
            }

            IEither<IValue, IBattlerMission> mission = battlerModel.Get(sequence.Missions.Last().Id);
            return mission.IsRight && mission.AsRight.IsOnceCompleted;
        }
    }
}
