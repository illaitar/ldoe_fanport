// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.OnlyEncountersStagesProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class OnlyEncountersStagesProviderDescription : TypedDescription, IStagesProviderDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        public RegionDescription.ExecutionMode StagesExecutionMode
        {
            // PORTED_RVA: 0x5e02040
            get => RegionDescription.ExecutionMode.OnlyEncounters;
        }

        // PORTED_RVA: 0x5e02048
        public EncountersStageDescription EncountersStage { get; }

        public BossStageDescription BossStage
        {
            // PORTED_RVA: 0x5e02050
            get => null;
        }

        // PORTED_RVA: 0x5e02058
        public OnlyEncountersStagesProviderDescription(string id, IDictionary<string, object> descrNode, RegionDescription region)
            : base(id, descrNode)
        {
            EncountersStage = new EncountersStageDescription("encounters_stage", descrNode.GetNode("encounters_stage"), region);
        }

        // PORTED_RVA: 0x5e0211c
        public IEncountersStageCompletionChecker CreateStageCompletionChecker(EncountersStageModel encountersStageModel)
        {
            return new BossPointsEncountersStageCompletionChecker(encountersStageModel);
        }
    }
}
