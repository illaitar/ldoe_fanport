// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetLocationReward
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetLocationReward : Reward
    {
        private readonly int _levelId;
        private readonly string _globalMapLocationId;
        private readonly bool _clearStash;

        // PORTED_RVA: 0x4718548
        public ResetLocationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _levelId = descrNode.GetInt("level_id", 0);
            _globalMapLocationId = descrNode.GetString("global_map_location_id", "");
            _clearStash = descrNode.GetBool("clear_stash", true);
        }

        // PORTED_RVA: 0x471863c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GlobalMapModel globalMap = (GlobalMapModel)entity;
            if (globalMap.LocationAlive(_globalMapLocationId, _levelId))
            {
                globalMap.TryToFreeLocation(_globalMapLocationId, _levelId, true, _clearStash);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
