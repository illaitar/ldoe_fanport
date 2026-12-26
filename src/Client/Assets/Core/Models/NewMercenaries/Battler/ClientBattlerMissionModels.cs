// PORTED_CLASS: Assets.Core.Models.NewMercenaries.Battler.ClientBattlerMissionModels
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Description;
using Models.Model.Battler.Transport.Data;
using Models.Model.Mercenaries;
using UnityEngine;

namespace Assets.Core.Models.NewMercenaries.Battler
{
    public class ClientBattlerMissionModels : IModel, ISerializableObject
    {
        private readonly SerializedDictionary<ClientBattlerMissionModel> _missions = new SerializedDictionary<ClientBattlerMissionModel>(CheckMissionDefault);
        private readonly Player _player;
        private readonly EntityContext _context;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5cc9ec0
            get => true;
        }

        // PORTED_RVA: 0x5cc9ec8
        public ClientBattlerMissionModels(Player player, EntityContext context, IDictionary<string, object> initNode)
        {
            _player = player;
            _context = context;
            foreach (string key in initNode.Keys)
            {
                _missions[key] = new ClientBattlerMissionModel(player.Context, key, initNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5cca34c
        private static bool CheckMissionDefault(ClientBattlerMissionModel mission)
        {
            return mission.AwardReceiveTs == 0 && mission.CompleteTs == 0;
        }

        // PORTED_RVA: 0x5cca378
        public bool HasMission(string missionName)
        {
            return _missions.ContainsKey(missionName);
        }

        // PORTED_RVA: 0x5cca3d0
        private void SendStartMissionAnalytics(string currentMissionId, string currentMode)
        {
            SendMissionAnalytics("start", currentMode, currentMissionId);
        }

        // PORTED_RVA: 0x5cca874
        private void SendEndMissionAnalytics(bool isWin, string currentMissionId, string currentMode)
        {
            SendMissionAnalytics(isWin ? "win" : "lose", currentMode, currentMissionId);
        }

        // PORTED_RVA: 0x5cca8fc
        private void SendLeaveMissionAnalytics(string currentMissionId, string currentMode)
        {
            SendMissionAnalytics("leave", currentMode, currentMissionId);
        }

        // PORTED_RVA: 0x5cc8ff4
        public void StartMission(BattlerMissionDescription description)
        {
            ClientBattlerMissionModel missionModel = GetMissionModel(description);
            SendStartMissionAnalytics(description.Id, missionModel.CurrentMode);
        }

        // PORTED_RVA: 0x5ccaaa4
        public bool TryAwardRegularMission(BattlerMissionDescription description)
        {
            return GetMissionModel(description).TryAwardRegular();
        }

        // PORTED_RVA: 0x5ccaabc
        public bool TryAwardCompleteMission(BattlerMissionDescription description)
        {
            ClientBattlerMissionModel missionModel = GetMissionModel(description);
            bool awarded = missionModel.TryAwardComplete();
            if (awarded)
            {
                SendEndMissionAnalytics(true, description.Id, missionModel.CurrentMode);
            }

            return awarded;
        }

        // PORTED_RVA: 0x5ccab40
        public bool TryAwardDefeatMission(BattlerMissionDescription description)
        {
            ClientBattlerMissionModel missionModel = GetMissionModel(description);
            bool awarded = missionModel.TryAwardDefeat();
            if (awarded)
            {
                SendEndMissionAnalytics(false, description.Id, missionModel.CurrentMode);
            }

            return awarded;
        }

        // PORTED_RVA: 0x5ccabc4
        public void AwardLeaveMission(BattlerMissionDescription description)
        {
            ClientBattlerMissionModel missionModel = GetMissionModel(description);
            SendLeaveMissionAnalytics(description.Id, missionModel.CurrentMode);
        }

        // PORTED_RVA: 0x5ccac30
        public void SyncMissionsRewards()
        {
            foreach (KeyValuePair<string, BattlerMissionDescription> pair in _player.References.BattlerMissions)
            {
                BattlerMissionDescription description = pair.Value;
                ClientBattlerMissionModel missionModel = GetMissionModel(description);
                if (description.IsRegular)
                {
                    missionModel.TryAwardRegular();
                }
                else if (missionModel.TryAwardComplete())
                {
                    SendEndMissionAnalytics(true, description.Id, missionModel.CurrentMode);
                }
            }
        }

        // PORTED_RVA: 0x5cca95c
        private ClientBattlerMissionModel GetMissionModel(BattlerMissionDescription description)
        {
            if (!_missions.TryGetValue(description.Id, out ClientBattlerMissionModel missionModel))
            {
                missionModel = new ClientBattlerMissionModel(_context, description.Id, EmptyRaw.Default);
                _missions[description.Id] = missionModel;
            }

            return missionModel;
        }

        // PORTED_RVA: 0x5cca430
        private void SendMissionAnalytics(string action, string mode, string missionId)
        {
            IMercenaries mercenaries = _context.SyncModels.UserEntities.UserEntity.Mercenaries;
            IEither<IValue, IBattlerTransport> current = mercenaries.TransportCollection.GetCurrent();
            if (current.IsLeft)
            {
                return;
            }

            int gearScore = (int)Mathf.Round(GearScoreCalculator.CalculateGearScorePack(mercenaries));
            _context.AnalyticsManager.CustomBattlerAnalytics(action, mode, missionId, gearScore, GetBattlerSlots(current.AsRight));
        }

        // PORTED_RVA: 0x5ccae20
        private Dictionary<string, object> GetBattlerSlots(IBattlerTransport transport)
        {
            IMercenaries mercenaries = _context.SyncModels.UserEntities.UserEntity.Mercenaries;
            Dictionary<string, object> result = new Dictionary<string, object>();
            List<IBattlerTransportSlot> slots = transport.ToList();
            for (int i = 0; i < slots.Count && i < 4; i++)
            {
                IBattlerTransportSlot slot = slots[i];
                string key = string.Format("slot_{0}", i + 1);
                if (slot.IsEmpty)
                {
                    result.Add(key, slot.MercenaryId);
                }
                else
                {
                    string value = string.Format("{0}_{1}", slot.MercenaryId, mercenaries.GetMercenary(slot.MercenaryId).AsRight.ExperienceResource.CurrentLevel);
                    result.Add(key, value);
                }
            }

            result.Add("slot_5", string.Format("{0}_{1}", transport.Description.Id, transport.Grade.Value));
            return result;
        }

        // PORTED_RVA: 0x5ccb5f4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_missions);
        }
    }
}
