// PORTED_CLASS: Assets.Core.Models.Analytics.ClanCoopGiftsAnalyticsMonitor
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Gifts;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.References;
using Models.Entities.Gifts;
using Models.Rewards;

namespace Assets.Core.Models.Analytics
{
    public class ClanCoopGiftsAnalyticsMonitor : BaseCoreController
    {
        private readonly IncomingGifts _incomingGifts;
        private readonly SeenGiftsHistory _seenGiftsHistory;
        private readonly IReferences _references;
        private readonly GameManager _manager;
        private readonly AnalyticsCoopController _analyticsCoopController;

        // PORTED_RVA: 0x5f48300
        public ClanCoopGiftsAnalyticsMonitor(GameManager manager, AnalyticsCoopController analyticsCoopController)
        {
            _manager = manager;
            _incomingGifts = manager.EntityContext.SyncModels.UserEntities.UserEntity.IncomingGifts;
            _seenGiftsHistory = manager.Player.SeenGiftsHistory;
            _references = ((Framework.Legacy.Ecs.Entity.IEntity)manager.EntityContext.SyncModels.UserEntities.UserEntity).Context.References;
            _analyticsCoopController = analyticsCoopController;
        }

        // PORTED_RVA: 0x5f48a70
        protected override void OnActivate()
        {
            UpdateSeenGifts();
            _incomingGifts.PropertyAdded += OnIncomingGiftsPropertyAdded;
            _incomingGifts.PropertyRemoved += OnIncomingGiftsPropertyRemoved;
        }

        // PORTED_RVA: 0x5f48b50
        private void UpdateSeenGifts()
        {
            if (!_seenGiftsHistory.FirstInitPassed)
            {
                foreach (GiftProperty gift in _incomingGifts.GetProperties<GiftProperty>())
                {
                    _seenGiftsHistory.Add(gift.Id);
                }
                _seenGiftsHistory.MarkFirstInitPassed();
            }
            else
            {
                foreach (GiftProperty gift in _incomingGifts.GetProperties<GiftProperty>())
                {
                    TryAddNewSeenGift(gift.Id);
                }
            }
        }

        // PORTED_RVA: 0x5f49548
        private void OnIncomingGiftsPropertyAdded(IProperty property)
        {
            TryAddNewSeenGift(property.Id);
        }

        // PORTED_RVA: 0x5f495f4
        private void OnIncomingGiftsPropertyRemoved(IProperty property)
        {
            _seenGiftsHistory.Remove(property.Id);
        }

        // PORTED_RVA: 0x5f490b4
        private void TryAddNewSeenGift(string giftId)
        {
            if (!_seenGiftsHistory.Add(giftId))
            {
                return;
            }
            if (!_incomingGifts.TryGetProperty(giftId, out GiftProperty gift))
            {
                return;
            }
            ISyncReward reward = _references.Get<ISyncReward>("rewards").Get<ISyncReward>(gift.ExternalReward);
            ISyncRewardInfo rewardInfo = FactoryManager.Factory.Build<ISyncRewardInfo>(reward.Type, _manager.EntityContext, reward, _manager.EntityContext.Arguments);
            SingleRewardInfo singleReward = rewardInfo.GetInfo().FirstOrDefault();
            if (singleReward != null && singleReward.Id == "coop_keys")
            {
                _analyticsCoopController.GiftReceived((int)singleReward.Amount);
            }
        }

        // PORTED_RVA: 0x5f496ac
        protected override void OnDeactivate()
        {
            _incomingGifts.PropertyAdded -= OnIncomingGiftsPropertyAdded;
            _incomingGifts.PropertyRemoved -= OnIncomingGiftsPropertyRemoved;
        }
    }
}
