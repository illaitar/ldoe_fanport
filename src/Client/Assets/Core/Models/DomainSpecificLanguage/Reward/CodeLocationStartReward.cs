// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CodeLocationStartReward
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CodeLocationStartReward : Reward
    {
        private readonly string _codeLocationId;

        // PORTED_RVA: 0x46db4e0
        public CodeLocationStartReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _codeLocationId = descrNode.GetString("code_location_id", "");
        }

        // PORTED_RVA: 0x46db570
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = (Player)entity;
            CodeLocation codeLocation = player.GlobalMapMovement.CodeLocationsCollection.Dictionary[_codeLocationId];
            if (!codeLocation.CheckUnlocked())
            {
                List<int> code = codeLocation.GetActualCode();
                codeLocation.Enter(code, player);
                if (codeLocation.Description.GlobalMapLocation == "Shelter_01_8")
                {
                    GameManager.Instance.AnalyticsManager.BunkerAStart();
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
