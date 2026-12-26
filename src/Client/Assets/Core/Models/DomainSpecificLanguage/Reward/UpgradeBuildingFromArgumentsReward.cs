// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UpgradeBuildingFromArgumentsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.Builder.Building.UpgradeResolvers;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UpgradeBuildingFromArgumentsReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.BaseUpgradeBuildingFromArgumentsReward
    {
        protected override string LogPrefix
        {
            // PORTED_RVA: 0x47349f0
            get => "[UpgradeBuildingFromArgumentsReward]";
        }

        // PORTED_RVA: 0x4734a30
        public UpgradeBuildingFromArgumentsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4734a38
        protected override async IAwaiter<IRewardResult> InnerAwardAsync(IEntity entity, IArguments arguments = null)
        {
            string buildingId = arguments?.GetString("building_id", string.Empty) ?? string.Empty;
            if (string.IsNullOrEmpty(buildingId))
            {
                LogAndSendError("There isn't 'building_id' in arguments");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }

            if (!TryFindBuilding(buildingId, entity, out IBuilding building, out LocationModel location))
            {
                LogAndSendError("There isn't 'building' with id from arguments");
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }

            IBuildingUpgraderDescription upgrader = entity.Context.References.BuildingUpgraders[building.Description.UpgraderId];
            Player player = entity.Context.Player;
            Arguments.Arguments upgraderArgs = GetUpgraderArguments(building, location, player);
            int checkResult = (int)upgrader.CheckUpgradeAvailability(building, player, location.BuilderModel, upgraderArgs, false);
            if (checkResult != 0)
            {
                LogAndSendError(string.Format("Error on update. Code:{0}", checkResult));
                await Compensate(entity, arguments);
                return EmptyRewardResult.Instance;
            }

            IEither<IValue, IBuilding> upgradeResult = await upgrader.Upgrade(building, location.BuilderModel, entity.Context.Player, true);
            if (upgradeResult.IsLeft)
            {
                LogAndSendError("Something went wrong during upgrade process.");
                await Compensate(entity, arguments);
            }

            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x4734b34
        private global::Assets.Core.Models.Arguments.Arguments GetUpgraderArguments(IEntity building, LocationModel locationModel, Player player)
        {
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("building", building);
            args.AddEntity("location", locationModel);
            args.AddEntity("player", player);
            return args;
        }
    }
}
