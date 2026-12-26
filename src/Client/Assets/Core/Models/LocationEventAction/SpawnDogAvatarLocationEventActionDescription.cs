// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnDogAvatarLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnDogAvatarLocationEventActionDescription : SpawnAvatarLocationEventActionDescription
    {
        private readonly IAmount _dogBreedAmount;

        // PORTED_RVA: 0x5ce4d88
        public SpawnDogAvatarLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dogBreedAmount = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("dog_breed_amount", (object)0) });
        }

        // PORTED_RVA: 0x5ce4ef0
        protected override void SpawnAvatar(IEntity entity, IEntity location, IArguments arguments)
        {
            LocationModel locationModel = (LocationModel)location;
            Vector3 position = _position.Generate(entity, location);
            int breedNumber = (int)_dogBreedAmount.Generate(entity);
            CharacterModel characterModel = entity.Context.Player.DogsModel.SpawnDog(locationModel, null, _avatar, breedNumber, position, _rotation, _behaviour);
            foreach (string party in _parties)
            {
                locationModel.AddToParty(party, characterModel);
            }
            characterModel.SetTriggerAssociations(_triggers);
            if (!string.IsNullOrEmpty(_locationObjectId))
            {
                characterModel.SetLocationObjectId(_locationObjectId);
            }
            _reward.Award(characterModel, arguments);
        }
    }
}
