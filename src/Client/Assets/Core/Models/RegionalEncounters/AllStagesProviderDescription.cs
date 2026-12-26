// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.AllStagesProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class AllStagesProviderDescription : TypedDescription, IStagesProviderDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5dff004
        public RegionDescription.ExecutionMode StagesExecutionMode { get; }

        // PORTED_RVA: 0x5dff00c
        public EncountersStageDescription EncountersStage { get; }

        // PORTED_RVA: 0x5dff014
        public BossStageDescription BossStage { get; }

        // PORTED_RVA: 0x5dff01c
        public AllStagesProviderDescription(string id, IDictionary<string, object> descrNode, RegionDescription region)
            : base(id, descrNode)
        {
            string mode = descrNode.GetString("stages_execution_mode", "single");
            switch (mode)
            {
                case "single":
                    StagesExecutionMode = RegionDescription.ExecutionMode.Single;
                    break;
                case "additive":
                    StagesExecutionMode = RegionDescription.ExecutionMode.Additive;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            EncountersStage = new EncountersStageDescription("encounters_stage", descrNode.GetNode("encounters_stage"), region);
            BossStage = new BossStageDescription("boss_stage", descrNode.GetNode("boss_stage"), region);
        }

        // PORTED_RVA: 0x5dffbec
        public IEncountersStageCompletionChecker CreateStageCompletionChecker(EncountersStageModel encountersStageModel)
        {
            return new BossPointsEncountersStageCompletionChecker(encountersStageModel);
        }
    }
}
