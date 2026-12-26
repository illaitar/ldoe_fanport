// PORTED_CLASS: Assets.Core.Game.Views.BlockReasons.TrophyRoadResearchViewBlockReasonDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Views.BlockReasons
{
    public class TrophyRoadResearchViewBlockReasonDescription : ViewBlockReasonDescriptionBase<IRequirement>
    {
        // PORTED_RVA: 0x47f9fcc
        public string Research { get; }

        // PORTED_RVA: 0x47f9fd4
        public TrophyRoadResearchViewBlockReasonDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Research = descrNode.GetString("research", string.Empty);
        }

        // PORTED_RVA: 0x47fa080
        public override bool Check(Player player, Arguments args)
        {
            if (!base.Check(player, args))
            {
                return false;
            }

            return player.Researches[Research].Discovered;
        }

        // PORTED_RVA: 0x47fa18c
        public override string GetReasonDescriptionLocalized(Player player, Arguments args)
        {
            if (!TryGetQuestIdWithResearchReward(player, out string questId))
            {
                return string.Empty;
            }

            string questName = LocalizationManager.GetTermTranslation(player.References.Quests[questId].QuestName);
            return string.Format(LocalizationManager.GetTermTranslation(_description), questName);
        }

        // PORTED_RVA: 0x47fa2c0
        private bool TryGetQuestIdWithResearchReward(Player player, out string questId)
        {
            questId = null;
            foreach (ITrophyRoadChapter chapter in player.TrophyRoad.AllChapters)
            {
                foreach (PartDescription part in chapter.Description.Parts.Values)
                {
                    if (ContainsResearchReward(part.Reward, player.References)
                        || ContainsResearchReward(part.PremiumReward, player.References))
                    {
                        questId = part.QuestId;
                        break;
                    }
                }
            }

            return questId != null;
        }

        // PORTED_RVA: 0x47fa828
        private bool ContainsResearchReward(IReward targetReward, References references)
        {
            return targetReward.ExtractReward<RecipeUnlockReward>(references)
                       .Any(reward => references.Recipes[reward.Recipe].Research == Research)
                || targetReward.ExtractReward<RecipesBundleUnlockReward>(references)
                       .Any(rewardBundle => rewardBundle.Recipes.Any(recipe => references.Recipes[recipe].Research == Research));
        }
    }
}
