// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public class AnimalFarmDialogViewDescription
    {
        // PORTED_RVA: 0x48710c8
        public string ItemsInfoDialogView { get; }

        // PORTED_RVA: 0x48710d0
        public string WaitingDescriptionTerm { get; }

        // PORTED_RVA: 0x48710d8
        public string WorkingDescriptionTerm { get; }

        // PORTED_RVA: 0x48710e0
        public string ReadyDescriptionTerm { get; }

        // PORTED_RVA: 0x48710e8
        public string SpawnCountTerm { get; }

        // PORTED_RVA: 0x48710f0
        public string LimitReachedTerm { get; }

        // PORTED_RVA: 0x48710f8
        public string WrongSeedTerm { get; }

        // PORTED_RVA: 0x4871100
        public string SpawnPointMissingTerm { get; }

        // PORTED_RVA: 0x4871108
        public string SpawnFailedTerm { get; }

        // PORTED_RVA: 0x4871110
        public string SpawnSuccessTerm { get; }

        // PORTED_RVA: 0x4871118
        public AnimalFarmDialogViewDescription(IDictionary<string, object> descrNode)
        {
            ItemsInfoDialogView = descrNode.GetString("items_info_dialog_view", string.Empty);
            WaitingDescriptionTerm = descrNode.GetString("waiting_description_term", "waiting_description_term");
            WorkingDescriptionTerm = descrNode.GetString("working_description_term", "working_description_term");
            ReadyDescriptionTerm = descrNode.GetString("ready_description_term", "ready_description_term");
            SpawnCountTerm = descrNode.GetString("spawn_count_term", "spawn_count_term");
            LimitReachedTerm = descrNode.GetString("limit_reached_term", "limit_reached_term");
            WrongSeedTerm = descrNode.GetString("wrong_seed_term", "wrong_seed_term");
            SpawnPointMissingTerm = descrNode.GetString("spawn_point_missing_term", "spawn_point_missing_term");
            SpawnFailedTerm = descrNode.GetString("spawn_failed_term", "spawn_failed_term");
            SpawnSuccessTerm = descrNode.GetString("spawn_success_term", "spawn_success_term");
        }
    }
}
