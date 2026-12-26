// PORTED_CLASS: Assets.Core.Models.Analytics.ClanCoopMissionFailAnalyticsMonitor
using Assets.Core.Any;
using Assets.Core.Manager;
using LdoeClient.Models.Battle.Entities;
using Models.BattleType;
using Models.Entities.PartyRoom;

namespace Assets.Core.Models.Analytics
{
    public class ClanCoopMissionFailAnalyticsMonitor : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly AnalyticsCoopController _analyticsCoopController;
        private PlayerEntityModel _currentPlayerEntityModel;

        // PORTED_RVA: 0x5f482bc
        public ClanCoopMissionFailAnalyticsMonitor(GameManager manager, AnalyticsCoopController analyticsCoopController)
        {
            _manager = manager;
            _analyticsCoopController = analyticsCoopController;
        }

        // PORTED_RVA: 0x5f49784
        protected override void OnActivate()
        {
            _manager.SyncGameManager.Models.BattleModel.BattleStarted += BattleModelOnBattleStarted;
        }

        // PORTED_RVA: 0x5f49908
        private void BattleModelOnBattleStarted()
        {
            if (_manager.SyncGameManager.Models.BattleModel.CurrentBattleType != BattleType.CoopParty)
            {
                return;
            }
            _currentPlayerEntityModel = _manager.Player.Context.SyncContext.SyncGameManager.Models.EntitiesModel.PlayerContainer.Server<PlayerEntityModel>();
            _currentPlayerEntityModel.HealthModel.Died += PlayerOnDied;
        }

        // PORTED_RVA: 0x5f49d2c
        private void PlayerOnDied(string entityId)
        {
            _currentPlayerEntityModel.HealthModel.Died -= PlayerOnDied;
            _currentPlayerEntityModel = null;
            ClanCoopMissionFailPersonal();
            foreach (IBattleEntityContainer container in _manager.Player.Context.SyncContext.SyncGameManager.Models.EntitiesModel.Containers)
            {
                if (container.Description.Type == "battle_character" && container.Server<IBattleCharacterEntityModel>().HealthModel.IsLive)
                {
                    return;
                }
            }
            ClanCoopMissionFail();
        }

        // PORTED_RVA: 0x5f4a510
        private void ClanCoopMissionFailPersonal()
        {
            if (!_analyticsCoopController.GetCurrentBattleLocationId(out string locationId))
            {
                return;
            }
            if (!_analyticsCoopController.GetSelfPartyMemberModel(out PartyMemberModel selfMember))
            {
                return;
            }
            string subLabel = $"{locationId}-{_analyticsCoopController.LastCompletedMissionPart}";
            _analyticsCoopController.SendClanCoopEvent("mission_fail_personal", locationId, 1, subLabel, selfMember.EquipmentSet);
        }

        // PORTED_RVA: 0x5f4a610
        private void ClanCoopMissionFail()
        {
            if (!_analyticsCoopController.GetCurrentBattleLocationId(out string locationId))
            {
                return;
            }
            string subLabel = $"{locationId}-{_analyticsCoopController.LastCompletedMissionPart}";
            _analyticsCoopController.SendClanCoopEvent("mission_fail", locationId, 1, subLabel, string.Empty);
        }

        // PORTED_RVA: 0x5f4a6d0
        protected override void OnDeactivate()
        {
            _manager.SyncGameManager.Models.BattleModel.BattleStarted -= BattleModelOnBattleStarted;
            if (_currentPlayerEntityModel != null)
            {
                _currentPlayerEntityModel.HealthModel.Died -= PlayerOnDied;
            }
        }
    }
}
