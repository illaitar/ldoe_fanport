// PORTED_CLASS: Assets.Core.Models.Analytics.AnalyticsCoopController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Manager;
using LdoeClient.Models.Clan;
using Models.Entities.PartyRoom;
using Models.Model.BattleDescription;

namespace Assets.Core.Models.Analytics
{
    public class AnalyticsCoopController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IClanModel _clanModel;
        private ClanCoopMissionStartAnalyticsMonitor _missionStartAnalyticsMonitor;
        private ClanCoopMissionFailAnalyticsMonitor _missionFailAnalyticsMonitor;
        private ClanCoopReadyCheckAnalyticsMonitor _readyCheckAnalyticsMonitor;
        private ClanCoopGiftsAnalyticsMonitor _giftsAnalyticsMonitor;

        // PORTED_RVA: 0x5f47260
        // PORTED_RVA: 0x5f47268
        public string LastCompletedMissionPart { get; private set; }

        // PORTED_RVA: 0x5f47270
        public AnalyticsCoopController(GameManager manager)
        {
            _manager = manager;
            _clanModel = _manager.SyncGameManager.Models.ClanModel;
        }

        // PORTED_RVA: 0x5f4735c
        public bool GetCurrentBattleLocationId(out string locationId)
        {
            IBattleDescription currentBattle = _manager.SyncGameManager.Models.BattleModel.FieldCurrentBattle;
            locationId = currentBattle == null ? null : currentBattle.LocationDescription.Id;
            return !string.IsNullOrEmpty(locationId);
        }

        // PORTED_RVA: 0x5f475b8
        public bool GetSelfPartyMemberModel(out PartyMemberModel partyMemberModel)
        {
            partyMemberModel = CoopHelper.GetSelfPartyMemberModel(_manager);
            return partyMemberModel != null;
        }

        // PORTED_RVA: 0x5f475f0
        public void ClanCoopMissionComplete()
        {
            if (GetCurrentBattleLocationId(out string locationId) && GetSelfPartyMemberModel(out PartyMemberModel partyMemberModel))
            {
                SendClanCoopEvent("mission_complete", locationId, 1, string.Empty, partyMemberModel.EquipmentSet);
            }
        }

        // PORTED_RVA: 0x5f477e0
        public void ClanCoopMissionCompletePart(string doorId)
        {
            LastCompletedMissionPart = doorId;
            if (GetCurrentBattleLocationId(out string locationId) && GetSelfPartyMemberModel(out PartyMemberModel partyMemberModel))
            {
                SendClanCoopEvent("mission_complete_part", locationId, 1, doorId, partyMemberModel.EquipmentSet);
            }
        }

        // PORTED_RVA: 0x5f4789c
        public void ClanCoopUseSpell()
        {
            if (GetCurrentBattleLocationId(out string locationId) && GetSelfPartyMemberModel(out PartyMemberModel partyMemberModel))
            {
                SendClanCoopEvent("active_skill", locationId, 1, $"{locationId}-{LastCompletedMissionPart}", partyMemberModel.EquipmentSet);
            }
        }

        // PORTED_RVA: 0x5f47980
        public void ClanCoopUseFurniture(string furnitureId)
        {
            if (GetCurrentBattleLocationId(out string locationId))
            {
                SendClanCoopEvent("furniture_use", locationId, 1, furnitureId, string.Empty);
            }
        }

        // PORTED_RVA: 0x5f47a0c
        public void ClanCoopMissionStart(int equipmentPrice)
        {
            if (GetCurrentBattleLocationId(out string locationId) && GetSelfPartyMemberModel(out PartyMemberModel partyMemberModel))
            {
                SendClanCoopEvent("coop_lobby", "mission_start", equipmentPrice, locationId, partyMemberModel.EquipmentSet);
            }
        }

        // PORTED_RVA: 0x5f47acc
        public void ClanCoopLobbyEnter(bool isLeader, string singleLocationId)
        {
            SendClanCoopEvent("coop_lobby", "lobby_enter", 1, singleLocationId, isLeader ? "leader" : "member");
        }

        // PORTED_RVA: 0x5f47b88
        public void ClanCoopReadyCheck(ClanCoopReadyCheckAnalyticsMark invite)
        {
            string partyId = _manager.Player.Context.SyncModels.UserEntities.UserEntity.Party.PartyId ?? string.Empty;
            string role = invite == ClanCoopReadyCheckAnalyticsMark.Leader ? "leader" : "member";
            SendClanCoopEvent("coop_lobby", "ready_check", (int)invite, partyId, role);
        }

        // PORTED_RVA: 0x5f476ac
        public void SendClanCoopEvent(string action, string label, int value, string subLabel, string subLabel2)
        {
            Dictionary<string, object> additionalFields = null;
            if (!string.IsNullOrEmpty(subLabel2))
            {
                additionalFields = new Dictionary<string, object>
                {
                    { "sublabel_2", subLabel2 }
                };
            }
            _manager.AnalyticsManager.CustomTrack(true, true, "coop_event", action, label, value, subLabel, additionalFields);
        }

        // PORTED_RVA: 0x5f47de4
        public void GiftReceived(int keysCount)
        {
            SendClanCoopEvent("key_get", "friend_send", keysCount, null, null);
        }

        // PORTED_RVA: 0x5f47e5c
        protected override void OnActivate()
        {
            if (_clanModel.IsFirstInitPassed)
            {
                OnClanSet();
            }
            else
            {
                _clanModel.Inited += ClanModelOnInited;
            }
        }

        // PORTED_RVA: 0x5f482b0
        private void ClanModelOnInited(bool firstTimeInited)
        {
            if (firstTimeInited)
            {
                OnClanSet();
            }
        }

        // PORTED_RVA: 0x5f47fcc
        private void OnClanSet()
        {
            _missionStartAnalyticsMonitor = new ClanCoopMissionStartAnalyticsMonitor(_manager, this);
            _missionStartAnalyticsMonitor.Activate();
            _missionFailAnalyticsMonitor = new ClanCoopMissionFailAnalyticsMonitor(_manager, this);
            _missionFailAnalyticsMonitor.Activate();
            _readyCheckAnalyticsMonitor = new ClanCoopReadyCheckAnalyticsMonitor(_manager, this);
            _readyCheckAnalyticsMonitor.Activate();
            _giftsAnalyticsMonitor = new ClanCoopGiftsAnalyticsMonitor(_manager, this);
            _giftsAnalyticsMonitor.Activate();
            SendCoopInitAnalytics();
            _manager.SyncGameManager.Models.UserBattleModel.RoomChanged += UserBattleModelOnRoomChanged;
        }

        // PORTED_RVA: 0x5f48784
        private void UserBattleModelOnRoomChanged(string room)
        {
            LastCompletedMissionPart = null;
        }

        // PORTED_RVA: 0x5f486ec
        private void SendCoopInitAnalytics()
        {
            _manager.AnalyticsManager.SendInitEventAsync(_manager.References.InitAnalytics["coop_init"]);
        }

        // PORTED_RVA: 0x5f48790
        protected override void OnDeactivate()
        {
            _clanModel.Inited -= ClanModelOnInited;
            _manager.SyncGameManager.Models.UserBattleModel.RoomChanged -= UserBattleModelOnRoomChanged;
            if (_missionStartAnalyticsMonitor != null)
            {
                _missionStartAnalyticsMonitor.Deactivate();
                _missionStartAnalyticsMonitor = null;
            }
            if (_missionFailAnalyticsMonitor != null)
            {
                _missionFailAnalyticsMonitor.Deactivate();
                _missionFailAnalyticsMonitor = null;
            }
            if (_readyCheckAnalyticsMonitor != null)
            {
                _readyCheckAnalyticsMonitor.Deactivate();
                _readyCheckAnalyticsMonitor = null;
            }
            if (_giftsAnalyticsMonitor != null)
            {
                _giftsAnalyticsMonitor.Deactivate();
                _giftsAnalyticsMonitor = null;
            }
        }
    }
}
