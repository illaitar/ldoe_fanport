// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionDescription : Description.Description
    {
        public enum ExecutionMode
        {
            Single = 0,
            Additive = 1,
            OnlyEncounters = 2,
        }

        public enum TransitionMode
        {
            Auto = 0,
            Manual = 1,
        }

        // PORTED_RVA: 0x5e022c8
        public string AdditionalResource { get; }

        // PORTED_RVA: 0x5e022d0
        public TransitionMode NextCycleTransitionMode { get; }

        // PORTED_RVA: 0x5e022d8
        public string CycleCompletionBoolFlag { get; }

        // PORTED_RVA: 0x5e022e0
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5e022e8
        public IStagesProviderDescription StagesProvider { get; }

        public ExecutionMode StagesExecutionMode
        {
            // PORTED_RVA: 0x5e022f0
            get => StagesProvider.StagesExecutionMode;
        }

        public EncountersStageDescription EncountersStage
        {
            // PORTED_RVA: 0x5e02390
            get => StagesProvider.EncountersStage;
        }

        public BossStageDescription BossStage
        {
            // PORTED_RVA: 0x5e02434
            get => StagesProvider.BossStage;
        }

        public bool HasAdditionalResource
        {
            // PORTED_RVA: 0x5e024d8
            get => !string.IsNullOrEmpty(AdditionalResource);
        }

        // PORTED_RVA: 0x5e024f8
        public RegionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AdditionalResource = descrNode.GetString("additional_resource", string.Empty);
            string transitionMode = descrNode.GetString("next_cycle_transition_mode", "auto");
            switch (transitionMode)
            {
                case "auto":
                    NextCycleTransitionMode = TransitionMode.Auto;
                    break;
                case "manual":
                    NextCycleTransitionMode = TransitionMode.Manual;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            CycleCompletionBoolFlag = descrNode.GetString("cycle_completion_bool_flag", string.Empty);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
            StagesProvider = CreateStagesProvider(descrNode, "stages_provider");
        }

        // PORTED_RVA: 0x5e02700
        private IStagesProviderDescription CreateStagesProvider(IDictionary<string, object> descrNode, string key)
        {
            IDictionary<string, object> node = descrNode.GetNode(key);
            return global::Assets.Core.Factory.FactoryManager.Factory.Build<IStagesProviderDescription>(node.GetString("type", string.Empty), key, node, this);
        }

        // PORTED_RVA: 0x5e028cc
        public bool TryGetAdditionalResource(EntityContext context, out IResource resource)
        {
            resource = null;
            if (string.IsNullOrEmpty(AdditionalResource))
            {
                return false;
            }

            resource = context.Player.Resources[AdditionalResource];
            return true;
        }

        // PORTED_RVA: 0x5dffeb4
        public bool TryGetAdditionalResourceView(out ResourceViewDescription resourceView)
        {
            resourceView = null;
            if (string.IsNullOrEmpty(AdditionalResource))
            {
                return false;
            }

            resourceView = References.Instance.ResourceViewDescriptions[AdditionalResource];
            return true;
        }
    }
}
