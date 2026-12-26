// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnAvatarLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LocationSpawnPosition;
using Assets.Core.Models.Users;
using Extensions;
using LocalPackages.Producer.Common.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnAvatarLocationEventActionDescription : LocationEventActionDescription
    {
        protected readonly ILocationSpawnPosition _position;
        protected readonly float _rotation;
        private readonly ILabel _relativeToPointOfInterestId;
        private readonly ILabel _setPositionToPointOfInterestEntranceSlot;
        protected readonly string _avatar;
        protected readonly string _behaviour;
        protected readonly List<string> _parties;
        protected readonly IAmount _amount;
        protected readonly IReward _reward;
        protected Dictionary<string, string> _triggers;
        protected readonly string _locationObjectId;
        private readonly List<BlackboardInjectionEntry> _blackboardInjections = new List<BlackboardInjectionEntry>();

        // PORTED_RVA: 0x5ce2c3c
        public string AvatarId => _avatar;

        // PORTED_RVA: 0x5ce2c44
        public SpawnAvatarLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
            IDictionary<string, object> positionNode = descrNode.GetNode("position");
            _position = FactoryManager.Factory.Build<ILocationSpawnPosition>(positionNode.GetString("type", ""), new object[] { positionNode });
            _rotation = descrNode.GetFloat("rotation", 0f);
            _relativeToPointOfInterestId = FactoryManager.Factory.Build<ILabel>(new object[] { descrNode.GetValue("relative_to_point_of_interest_id", (object)"") });
            _setPositionToPointOfInterestEntranceSlot = FactoryManager.Factory.Build<ILabel>(new object[] { descrNode.GetValue("set_position_to_point_of_interest_entrance_slot", (object)"") });
            _parties = descrNode.GetStringList("parties");
            _behaviour = descrNode.GetString("behaviour", "");
            _amount = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("amount", (object)1) });
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            _reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), new object[] { rewardNode });
            _triggers = descrNode.TryGetDictionary("triggers");
            _locationObjectId = descrNode.GetString("location_object_id", "");
            foreach (object obj in descrNode.GetObjectList("blackboard"))
            {
                if (obj is IDictionary<string, object> node)
                {
                    _blackboardInjections.Add(new BlackboardInjectionEntry(node));
                }
            }
        }

        // PORTED_RVA: 0x5ce3660
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            int num = (int)_amount.Generate(location);
            if (_position is PointOfInterestPointSpawnPosition poiSpawnPosition)
            {
                string label = _relativeToPointOfInterestId.GetLabel(location, arguments);
                poiSpawnPosition.PreparePositions((LocationModel)location, label);
            }
            for (int i = 0; i < num; i++)
            {
                SpawnAvatar(player, location, arguments);
            }
        }

        // PORTED_RVA: 0x5ce387c
        protected virtual void SpawnAvatar(IEntity entity, IEntity location, IArguments arguments)
        {
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            LocationModel locationModel = (LocationModel)location;
            string relativeToPointOfInterestId = _relativeToPointOfInterestId.GetLabel(locationModel, arguments);
            Vector3 avatarPosition = GetAvatarPosition(entity, locationModel, arguments, relativeToPointOfInterestId);
            float rotation = locationModel.AdjustRotationRelativeToPointOfInterest(_rotation, relativeToPointOfInterestId);
            CharacterModel characterModel = characters.AddAvatar(_avatar, avatarPosition, locationModel, entity, rotation);
            foreach (string party in _parties)
            {
                locationModel.AddToParty(party, characterModel);
            }
            characterModel.SetTriggerAssociations(_triggers);
            _reward.Award(characterModel, arguments);
            if (!string.IsNullOrEmpty(_behaviour))
            {
                characterModel.SetBehaviour(_behaviour);
            }
            foreach (BlackboardInjectionEntry blackboardInjection in _blackboardInjections)
            {
                blackboardInjection.ApplyTo(characterModel, (global::Kefir.Blackboard.Blackboard)null);
            }
            if (!string.IsNullOrEmpty(_locationObjectId))
            {
                characterModel.SetLocationObjectId(_locationObjectId);
            }
            characterModel.InitPosition();
        }

        // PORTED_RVA: 0x5ce3da4
        private Vector3 GetAvatarPosition(IEntity entity, LocationModel locationModel, IArguments arguments, string relativeToPointOfInterestId)
        {
            Vector3 position;
            if (_position is PointOfInterestPointSpawnPosition poiSpawnPosition)
            {
                position = poiSpawnPosition.GenerateFromSpawnPoints();
            }
            else
            {
                string entranceSlot = _setPositionToPointOfInterestEntranceSlot.GetLabel(locationModel, arguments);
                if (!string.IsNullOrEmpty(entranceSlot))
                {
                    return locationModel.GetPointOfInterestEntranceSlot(relativeToPointOfInterestId, entranceSlot);
                }
                position = _position.Generate(entity, locationModel);
            }
            return locationModel.AdjustPositionRelativeToPointOfInterest(position, relativeToPointOfInterestId);
        }
    }
}
