// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.StartFishingMinigameLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class StartFishingMinigameLocationActionDescription : DelayLocationActionDescription
    {
        public string ChestProbabilityAmount
        {
            // PORTED_RVA: 0x45e49b8
            get;
        }

        public string CancelActionTrigger
        {
            // PORTED_RVA: 0x45e49c0
            get;
        }

        public double StopDelay
        {
            // PORTED_RVA: 0x45e49c8
            get;
        }

        public List<FishingChestRewardInfo> FishingChestRewardInfo
        {
            // PORTED_RVA: 0x45e49d0
            get;
        }

        public double LooseStopDelay
        {
            // PORTED_RVA: 0x45e49d8
            get;
        }

        public Vector2 StartNibbling
        {
            // PORTED_RVA: 0x45e49e0
            get;
        }

        public Vector2 NibblingDuration
        {
            // PORTED_RVA: 0x45e49e8
            get;
        }

        public string NibblingLocationTrigger
        {
            // PORTED_RVA: 0x45e49f0
            get;
        }

        public string LoseChestReward
        {
            // PORTED_RVA: 0x45e49f8
            get;
        }

        public string LoseReward
        {
            // PORTED_RVA: 0x45e4a00
            get;
        }

        public string WinChestReward
        {
            // PORTED_RVA: 0x45e4a08
            get;
        }

        public string WinReward
        {
            // PORTED_RVA: 0x45e4a10
            get;
        }

        public string StartFishingReward
        {
            // PORTED_RVA: 0x45e4a18
            get;
        }

        public string RandomId
        {
            // PORTED_RVA: 0x45e4a20
            get;
        }

        public string RodStackTag
        {
            // PORTED_RVA: 0x45e4a28
            get;
        }

        // PORTED_RVA: 0x45e4a30
        public StartFishingMinigameLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChestProbabilityAmount = descrNode.GetString("chest_probability_amount");
            StopDelay = descrNode.GetDouble("stop_delay");
            LooseStopDelay = descrNode.GetDouble("loose_stop_delay");
            StartNibbling = descrNode.GetVector2("start_nibbling");
            NibblingDuration = descrNode.GetVector2("nibbling_duration");
            NibblingLocationTrigger = descrNode.GetString("nibbling_location_trigger");
            CancelActionTrigger = descrNode.GetString("cancel_action_trigger");
            RodStackTag = descrNode.GetString("rod_stack_tag", "fishing_rod");
            FishingChestRewardInfo = new List<FishingChestRewardInfo>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("fishing_chest_reward_info"))
            {
                FishingChestRewardInfo.Add(new FishingChestRewardInfo(node));
            }
            StartFishingReward = descrNode.GetString("start_fishing_reward");
            WinReward = descrNode.GetString("win_reward");
            WinChestReward = descrNode.GetString("win_chest_reward");
            LoseReward = descrNode.GetString("lose_reward");
            LoseChestReward = descrNode.GetString("lose_chest_reward");
            RandomId = descrNode.GetString("random_id");
        }
    }
}
