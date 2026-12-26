// PORTED_CLASS: Assets.Core.Models.Analytics.ClanCoopMissionStartAnalyticsMonitor
using Assets.Core.Any;
using Assets.Core.Manager;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models;
using Models.BattleType;

namespace Assets.Core.Models.Analytics
{
    public class ClanCoopMissionStartAnalyticsMonitor : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly AnalyticsCoopController _analyticsCoopController;
        private IResource _coopKeysResource;
        private int _coopKeysSpentCount;

        // PORTED_RVA: 0x5f4a92c
        public ClanCoopMissionStartAnalyticsMonitor(GameManager manager, AnalyticsCoopController analyticsCoopController)
        {
            _manager = manager;
            _analyticsCoopController = analyticsCoopController;
        }

        // PORTED_RVA: 0x5f4a970
        protected override void OnActivate()
        {
            _coopKeysResource = _manager.EntityContext.SyncModels.UserModel.Resources["coop_keys"];
            _coopKeysResource.AmountChanged += CoopResourceOnAmountChanged;
            _manager.SyncGameManager.Models.BattleModel.BattleStarted += BattleModelOnBattleStarted;
        }

        // PORTED_RVA: 0x5f4ad50
        private void CoopResourceOnAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            if (newAmount < oldAmount)
            {
                _coopKeysSpentCount = (int)(oldAmount - newAmount);
            }
        }

        // PORTED_RVA: 0x5f4ad64
        private void BattleModelOnBattleStarted()
        {
            if (_manager.SyncGameManager.Models.BattleModel.CurrentBattleType == BattleType.CoopParty && _coopKeysSpentCount > 0)
            {
                _analyticsCoopController.ClanCoopMissionStart(_coopKeysSpentCount);
                _coopKeysSpentCount = 0;
            }
            if (_manager.SyncGameManager.Models.BattleModel.CurrentBattleType == BattleType.WaitingRoom)
            {
                IUserModel userModel = _manager.SyncGameManager.Models.UserModel;
                bool isLeader = _manager.SyncGameManager.Models.UserEntities.UserTempEntity.PartyMembers.IsLeader(userModel.TagName, userModel.TagIndex);
                string locationId = _manager.LocationsManager.GetCurrentLocationId();
                _analyticsCoopController.ClanCoopLobbyEnter(isLeader, locationId);
            }
        }

        // PORTED_RVA: 0x5f4b2d0
        protected override void OnDeactivate()
        {
            _coopKeysResource.AmountChanged -= CoopResourceOnAmountChanged;
            _manager.SyncGameManager.Models.BattleModel.BattleStarted -= BattleModelOnBattleStarted;
        }
    }
}
