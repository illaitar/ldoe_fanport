// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BaseUpgradeBuildingFromArgumentsReward
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class BaseUpgradeBuildingFromArgumentsReward : Reward
    {
        protected IReward _compensationReward;
        protected string _locationId;

        protected abstract string LogPrefix { get; }

        // PORTED_RVA: 0x46d5a3c
        protected BaseUpgradeBuildingFromArgumentsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _compensationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("compensation_reward"));
            _locationId = descrNode.GetString("location_id", "");
        }

        // PORTED_RVA: 0x46d5b2c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InnerAwardAsync(entity, arguments);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46d5bb4
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return InnerAwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x46d5bc4
        protected bool TryFindBuilding(string buildingUid, IEntity entity, out IBuilding building, out LocationModel location)
        {
            location = null;
            building = null;
            if (!entity.Context.GlobalMap.TryGetLocation(_locationId, out location))
            {
                return false;
            }
            return location.BuilderModel.Furnitures.TryGetBuilding(buildingUid, out building);
        }

        // PORTED_RVA: 0x46d5ddc
        protected IAwaiter<IRewardResult> Compensate(IEntity entity, IArguments arguments)
        {
            return _compensationReward.AwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x46d5e98
        protected void LogAndSendError(string message)
        {
            FirstCustomException exception = new FirstCustomException(LogPrefix, message, new StackTrace().ToString());
            if (CrashlyticsManager.Enabled)
            {
                CrashlyticsManager.LogException(exception);
            }
        }

        protected abstract IAwaiter<IRewardResult> InnerAwardAsync(IEntity entity, IArguments arguments = null);
    }
}
