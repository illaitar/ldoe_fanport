// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LevelUpBuildingFromArgumentsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LevelUpBuildingFromArgumentsReward : BaseUpgradeBuildingFromArgumentsReward
    {
        // PORTED_RVA: 0x46fbc58
        protected override string LogPrefix => "[LevelUpBuildingFromArgumentsReward]";

        // PORTED_RVA: 0x46fbc98
        public LevelUpBuildingFromArgumentsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46fbca0
        protected override async IAwaiter<IRewardResult> InnerAwardAsync(IEntity entity, IArguments arguments = null)
        {
            string buildingUid = arguments?.GetString("building_id", string.Empty) ?? string.Empty;
            if (string.IsNullOrEmpty(buildingUid))
            {
                LogAndSendError("There isn't 'building_id' in arguments");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }
            if (!TryFindBuilding(buildingUid, entity, out IBuilding building, out LocationModel location))
            {
                LogAndSendError("There isn't 'building' with id from arguments");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }
            if (!(building is ImprovableContainerFurnitureBuilding improvable))
            {
                LogAndSendError("Building '" + building.Id + "' isn't improvable");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }
            if (!improvable.CheckLevelUp(improvable, location.BuilderModel, arguments))
            {
                LogAndSendError("Error on LevelUp");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }
            improvable.LevelUp(improvable, arguments, true);
            return EmptyRewardResult.Instance;
        }
    }
}
