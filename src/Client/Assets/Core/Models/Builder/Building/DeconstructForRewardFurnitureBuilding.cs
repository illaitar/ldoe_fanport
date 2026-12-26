// PORTED_CLASS: Assets.Core.Models.Builder.Building.DeconstructForRewardFurnitureBuilding
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class DeconstructForRewardFurnitureBuilding : FurnitureBuilding<DeconstructForRewardBuildingDescription>
    {
        private readonly IResource _durabilityResource;
        private string _cooldownTimerId;

        // PORTED_RVA: 0x5ee9d40
        public DeconstructForRewardFurnitureBuilding(string id, EntityContext context, DeconstructForRewardBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            _durabilityResource = _resources.Get<IResource>("durability");
        }

        // PORTED_RVA: 0x5ee9e74
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ee9e78
        public void Deconstruct()
        {
            if (_durabilityResource.GetAmount() <= 0.0 || !CheckCooldownTimer())
            {
                return;
            }

            Context.Player.LocalTimersStorage.RentObserverTimer(GetCooldownTimerId(), _innerDescription.CooldownGlobalTimerId, true);
            _durabilityResource.AddAmount(_innerDescription.LossDurabilityPerUse.Generate(this, Context.Arguments));
            IRewardResult rewardResult = _innerDescription.DeconstructReward.Award(this, Context.Arguments);
            if (rewardResult.RewardData.Count > 0)
            {
                SingleRewardInfo rewardInfo = rewardResult.RewardData.First();
                Context.AnalyticsManager.CustomTrack(true, true, "builder", "use_furniture", Id, (int)rewardInfo.Amount, rewardInfo.Id);
            }

            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5eea370
        public bool CheckCooldownTimer()
        {
            if (string.IsNullOrEmpty(Guid))
            {
                return false;
            }

            return !Context.Player.LocalTimersStorage.TryGetTimer(GetCooldownTimerId(), out _);
        }

        // PORTED_RVA: 0x5eea408
        private string GetCooldownTimerId()
        {
            if (string.IsNullOrEmpty(_cooldownTimerId))
            {
                _cooldownTimerId = _innerDescription.CooldownTimerPrefix + "_" + Guid;
            }

            return _cooldownTimerId;
        }

        // PORTED_RVA: 0x5eea49c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
