// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualStageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualStageDescription : Description
    {
        private readonly string _randomId;

        // PORTED_RVA: 0x4f42228
        public IAmount BattlePassPointsRewardAmount { get; }

        // PORTED_RVA: 0x4f42230
        public IAmount ExperiencePointsRewardAmount { get; }

        // PORTED_RVA: 0x4f42238
        public IActionDescription StartButtonAction { get; }

        // PORTED_RVA: 0x4f42240
        public IRequirement TakeButtonAvailabilityRequirement { get; }

        // PORTED_RVA: 0x4f42248
        public IReward ExperienceReward { get; }

        // PORTED_RVA: 0x4f42250
        public IReward ExperienceGradeReward { get; }

        // PORTED_RVA: 0x4f42258
        public IReward SecondResourceReward { get; }

        // PORTED_RVA: 0x4f42260
        public IReward SecondResourceGradeReward { get; }

        // PORTED_RVA: 0x4f42268
        public IActionDescription TakeButtonAction { get; }

        // PORTED_RVA: 0x4f42270
        public string MechanicDescriptionTerm { get; }

        // PORTED_RVA: 0x4f42278
        public IList<string> ThreatsList { get; }

        // PORTED_RVA: 0x4f42280
        public int RewardsOnStageCount { get; }

        // PORTED_RVA: 0x4f42288
        public WeaponModulesTooltipRarityViewDescription WeaponRarityDescription { get; }

        // PORTED_RVA: 0x4f42290
        public IDictionary<string, RitualRewardItemDescription> ItemRewards { get; } = new Dictionary<string, RitualRewardItemDescription>();

        // PORTED_RVA: 0x4f3e380
        public RitualStageDescription(string randomId, GameManager manager, IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _randomId = randomId;
            RewardsOnStageCount = descrNode.GetInt("rewards_on_stage_count", 0);
            IDictionary<string, object> itemRewardsNode = descrNode.GetNode("item_rewards");
            foreach (string key in itemRewardsNode.Keys.ToList())
            {
                ItemRewards.Add(key, new RitualRewardItemDescription(key, itemRewardsNode.GetNode(key)));
            }

            WeaponRarityDescription = manager.References.WeaponModulesTooltipRarityViewDescription;
            MechanicDescriptionTerm = descrNode.GetString("mechanic_description_term", "");
            ThreatsList = descrNode.GetStringList("threats_list");
            BattlePassPointsRewardAmount = Description.BuildTypedDescription<IAmount>(descrNode.GetValue("battle_pass_points_reward_amount", 0));
            ExperiencePointsRewardAmount = Description.BuildTypedDescription<IAmount>(descrNode.GetValue("experience_points_reward_amount", 0));
            StartButtonAction = manager.References.Actions[descrNode.GetString("start_button_action_id", "")];
            TakeButtonAvailabilityRequirement = manager.References.Requirements[descrNode.GetString("take_button_availability_requirement_id", "")].Requirement;
            TakeButtonAction = manager.References.Actions[descrNode.GetString("take_reward_action_id", "")];
            ExperienceReward = manager.References.Rewards[descrNode.GetString("experience_reward_id", "null")].Reward;
            ExperienceGradeReward = manager.References.Rewards[descrNode.GetString("experience_grade_reward_id", "null")].Reward;
            SecondResourceReward = manager.References.Rewards[descrNode.GetString("second_resource_reward", "null")].Reward;
            SecondResourceGradeReward = manager.References.Rewards[descrNode.GetString("second_resource_grade_reward", "null")].Reward;
        }

        // PORTED_RVA: 0x4f42298
        public List<string> GetRandomRewards(IEntity entity, IArguments arguments = null)
        {
            List<string> result = new List<string>();
            for (int i = 0; i < RewardsOnStageCount; i++)
            {
                string reward = GetRandomRewardItem(result, entity, arguments);
                if (!result.Contains(reward))
                {
                    result.Add(reward);
                }
                else
                {
                    i--;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4f42404
        public string GetRandomRewardItem(ICollection<string> filterRewards, IEntity entity, IArguments arguments = null)
        {
            List<RitualRewardItemDescription> available = new List<RitualRewardItemDescription>();
            float totalWeight = 0.0f;
            foreach (RitualRewardItemDescription item in ItemRewards.Values)
            {
                if (!filterRewards.Contains(item.Id) && item.Requirement.Check(entity, arguments))
                {
                    available.Add(item);
                    totalWeight += (float)item.Weight.Generate(entity, arguments);
                }
            }

            float randomValue = entity.Context.Player.Get<RandomModels>("randoms")[_randomId].FromRange(0.0f, 1.0f);
            float cumulativeWeight = 0.0f;
            for (int i = 0; i < available.Count; i++)
            {
                RitualRewardItemDescription item = available[i];
                cumulativeWeight += (float)item.Weight.Generate(entity, arguments);
                if (cumulativeWeight / totalWeight >= randomValue)
                {
                    return item.Id;
                }
            }

            return ItemRewards.Values.Last().Id;
        }

        // PORTED_RVA: 0x4f42d40
        public string GetRandomThreat(GameManager manager, RitualDialogViewDescription viewDescription)
        {
            IRandomModel random = manager.Player.Get<RandomModels>("randoms")[_randomId];
            int[] indices = new int[ThreatsList.Count];
            for (int i = 0; i < indices.Length; i++)
            {
                indices[i] = i;
            }

            Shuffle(indices, random);
            for (int i = 0; i < indices.Length; i++)
            {
                string threatId = ThreatsList[indices[i]];
                if (viewDescription.Threats[threatId].Requirement.Check(manager.Player, RitualDialogController.GetArgs(manager)))
                {
                    return threatId;
                }
            }

            throw new Exception("There is no trait available but we continue try get it");
        }

        // PORTED_RVA: 0x4f43108
        private void Shuffle(IList<int> array, IRandomModel random)
        {
            int count = array.Count;
            while (count > 1)
            {
                int randomIndex = random.FromRange(0, count);
                count--;
                int temp = array[count];
                array[count] = array[randomIndex];
                array[randomIndex] = temp;
            }
        }
    }
}
