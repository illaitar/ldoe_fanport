// PORTED_CLASS: Assets.Core.Models.NewMercenaries.Battler.ClientBattlerMissionModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.BattlerData;

namespace Assets.Core.Models.NewMercenaries.Battler
{
    public class ClientBattlerMissionModel : IModel, ISerializableObject
    {
        public long AwardReceiveTs;
        public long CompleteTs;
        private readonly string _missionId;
        private readonly EntityContext _context;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5cc9288
            get => true;
        }

        public string CurrentMode
        {
            // PORTED_RVA: 0x5cc9290
            get => "expeditions";
        }

        // PORTED_RVA: 0x5cc92d0
        public ClientBattlerMissionModel(EntityContext context, string missionId, IDictionary<string, object> initNode)
        {
            _context = context;
            _missionId = missionId;
            AwardReceiveTs = initNode.GetLong("receive_ts", 0L);
            CompleteTs = initNode.GetLong("complete_ts", 0L);
        }

        // PORTED_RVA: 0x5cc939c
        public bool TryAwardRegular()
        {
            if (!TryGetInfoForAward(out IBattlerMission missionSyncModel, out BattlerMissionDescription missionSingleDescription))
            {
                return false;
            }

            long lastGetRewardTs = missionSyncModel.LastGetRewardTs;
            if (!missionSyncModel.IsOnceCompleted || lastGetRewardTs <= AwardReceiveTs)
            {
                return false;
            }

            AwardReceiveTs = lastGetRewardTs;
            missionSingleDescription.RegularReward.Award(_context.Player, _context.Arguments);
            return true;
        }

        // PORTED_RVA: 0x5cc992c
        public bool TryAwardComplete()
        {
            if (!TryGetInfoForAward(out IBattlerMission missionSyncModel, out BattlerMissionDescription missionSingleDescription))
            {
                return false;
            }

            long completeTs = missionSyncModel.CompleteTs;
            if (!missionSyncModel.IsOnceCompleted || completeTs <= CompleteTs)
            {
                return false;
            }

            CompleteTs = completeTs;
            missionSingleDescription.CompleteReward.Award(_context.Player, _context.Arguments);
            return true;
        }

        // PORTED_RVA: 0x5cc9b3c
        public bool TryAwardDefeat()
        {
            if (!TryGetInfoForAward(out IBattlerMission _, out BattlerMissionDescription missionSingleDescription))
            {
                return false;
            }

            missionSingleDescription.DefeatReward.Award(_context.Player, _context.Arguments);
            return true;
        }

        // PORTED_RVA: 0x5cc95ac
        private bool TryGetInfoForAward(out IBattlerMission missionSyncModel, out BattlerMissionDescription missionSingleDescription)
        {
            missionSyncModel = null;
            missionSingleDescription = null;
            IEither<IValue, IBattlerMission> missionEither = _context.SyncModels.UserEntities.UserEntity.BattlerModel.Get(_missionId);
            if (missionEither.IsLeft)
            {
                return false;
            }

            missionSyncModel = missionEither.AsRight;
            return _context.References.BattlerMissions.TryGetValue(_missionId, out missionSingleDescription);
        }

        // PORTED_RVA: 0x5cc9c54
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("receive_ts", AwardReceiveTs);
            writer.NextValue();
            writer.WriteKeyValue("complete_ts", CompleteTs);
            writer.WriteDictionaryEnd();
        }
    }
}
