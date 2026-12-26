// PORTED_CLASS: LdoeClient.Models.BattlePass.ResourceBattlePassReward
using System.Collections.Generic;
using Framework.Legacy.Ecs.Resource;
using Models.Model.BattlePass;
using Models.Model.DescriptionCounter;

namespace LdoeClient.Models.BattlePass
{
    public class ResourceBattlePassReward : BattlePassRewardModel
    {
        private HashSet<string> _singleResources = new HashSet<string>
        {
            "energy_drinks",
            "auto_tokens",
            "coins"
        };

        // PORTED_RVA: 0x89fb5ec
        public override bool IsSync => !_singleResources.Contains(Resource.Id);

        // PORTED_RVA: 0x89fb6c4
        public IResourceDescription Resource { get; }

        // PORTED_RVA: 0x89fb6cc
        public int Count { get; }

        // PORTED_RVA: 0x89fb6d4
        public override RewardType RewardType => RewardType.Resource;

        // PORTED_RVA: 0x89fb3c0
        public ResourceBattlePassReward(IDescriptionCounter<IResourceDescription> reward, IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
            : base(battlePass, isPremium, level, battlePassLevel)
        {
            Resource = reward.Description;
            Count = reward.Count;
        }
    }
}
