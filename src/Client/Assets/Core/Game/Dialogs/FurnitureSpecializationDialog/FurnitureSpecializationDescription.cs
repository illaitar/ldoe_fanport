// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationDescription : Description
    {
        public string Sprite;
        public string Name;
        public string Description;
        public string LevelTerm;
        public string FailNotification;
        public IList<string> MercenaryIcons;
        public IDictionary<int, IList<FurnitureSpecializationConditionDescription>> Conditions = new Dictionary<int, IList<FurnitureSpecializationConditionDescription>>();
        public IDictionary<int, IList<FurnitureSpecializationRewardDescription>> Rewards = new Dictionary<int, IList<FurnitureSpecializationRewardDescription>>();

        // PORTED_RVA: 0x5178cfc
        public IReward OnShowReward { get; }

        // PORTED_RVA: 0x5178d04
        public FurnitureSpecializationDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Sprite = descrNode.GetString("sprite", "");
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            LevelTerm = descrNode.GetString("level_term", "");
            FailNotification = descrNode.GetString("fail_notification", "");
            MercenaryIcons = descrNode.GetStringList("mercenary_icons");

            foreach (IDictionary<string, object> levelNode in descrNode.GetNodeList("conditions"))
            {
                int level = levelNode.GetInt("level", 0);
                IList<IDictionary<string, object>> condNodes = levelNode.GetNodeList("conditions");
                IList<FurnitureSpecializationConditionDescription> conds = new List<FurnitureSpecializationConditionDescription>(condNodes.Count);
                foreach (IDictionary<string, object> condNode in condNodes)
                {
                    conds.Add(new FurnitureSpecializationConditionDescription(condNode));
                }
                Conditions.Add(level, conds);
            }

            foreach (IDictionary<string, object> levelNode in descrNode.GetNodeList("rewards"))
            {
                int level = levelNode.GetInt("level", 0);
                IList<IDictionary<string, object>> rewardNodes = levelNode.GetNodeList("rewards");
                IList<FurnitureSpecializationRewardDescription> rewards = new List<FurnitureSpecializationRewardDescription>(rewardNodes.Count);
                foreach (IDictionary<string, object> rewardNode in rewardNodes)
                {
                    rewards.Add(new FurnitureSpecializationRewardDescription(rewardNode));
                }
                Rewards.Add(level, rewards);
            }

            OnShowReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("on_show_reward"));
        }
    }
}
