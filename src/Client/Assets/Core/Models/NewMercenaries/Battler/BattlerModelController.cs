// PORTED_CLASS: Assets.Core.Models.NewMercenaries.Battler.BattlerModelController
using System;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.BattlerData;
using Models.Model.Mercenaries;

namespace Assets.Core.Models.NewMercenaries.Battler
{
    public class BattlerModelController : BaseCoreController, IModel, ISerializableObject
    {
        private readonly Player _player;
        private readonly IMercenaries _mercenaries;
        private readonly IBattlerModel _battlerMissionCollection;
        private long _lastStartTs;
        private string _currentMissionId;

        public event Action Changed;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5cc8628
            get => false;
        }

        // PORTED_RVA: 0x5cc8630
        public BattlerModelController(Player player)
        {
            _player = player;
            _mercenaries = _player.Context.SyncModels.UserEntities.UserEntity.Mercenaries;
            _battlerMissionCollection = _player.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
        }

        // PORTED_RVA: 0x5cc8958
        protected override void OnActivate()
        {
            UpdateCurrentMission();
            _battlerMissionCollection.Changed += OnChanged;
            _battlerMissionCollection.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x5cc8b0c
        private bool UpdateCurrentMission()
        {
            string missionId = _battlerMissionCollection.LastStartedMission;
            if (string.IsNullOrEmpty(missionId))
            {
                return false;
            }

            IEither<IValue, IBattlerMission> missionEither = _battlerMissionCollection.Get(missionId);
            if (missionEither.IsLeft)
            {
                return false;
            }

            IBattlerMission mission = missionEither.AsRight;
            if (missionId == _currentMissionId && _lastStartTs != 0 && mission.StartTs == _lastStartTs)
            {
                return false;
            }

            _currentMissionId = missionId;
            _lastStartTs = mission.StartTs;
            return true;
        }

        // PORTED_RVA: 0x5cc8e38
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5cc8e54
        private void OnUpdated()
        {
            ReactOnChanged();
            CallChanged();
        }

        // PORTED_RVA: 0x5cc8e90
        private void ReactOnChanged()
        {
            if (UpdateCurrentMission())
            {
                StartMission();
            }
        }

        // PORTED_RVA: 0x5cc8eb4
        private void StartMission()
        {
            if (!_player.Context.References.BattlerMissions.TryGetValue(_currentMissionId, out BattlerMissionDescription description))
            {
                return;
            }

            _player.BattlerBattlerMissionModels.StartMission(description);
            description.ChangeLocationReward.Award(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x5cc9060
        private void OnChanged(IProperty property)
        {
            ReactOnChanged();
            CallChanged();
        }

        // PORTED_RVA: 0x5cc909c
        protected override void OnDeactivate()
        {
            _battlerMissionCollection.Changed -= OnChanged;
            _battlerMissionCollection.Updated -= OnUpdated;
        }

        // PORTED_RVA: 0x5cc9250
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
