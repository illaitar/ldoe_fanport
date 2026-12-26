// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnHordeLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LocationSpawnPosition;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnHordeLocationEventActionDescription : LocationEventActionDescription
    {
        private readonly string _avatar;
        private readonly ILocationSpawnPosition _position;
        private readonly int _count;
        private readonly float _radius;
        private readonly string _behaviour;
        private readonly string _locationObjectId;

        // PORTED_RVA: 0x5ce5318
        public string Avatar => _avatar;

        // PORTED_RVA: 0x5ce5320
        public SpawnHordeLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
            _behaviour = descrNode.GetString("behaviour", "");
            _locationObjectId = descrNode.GetString("location_object_id", "");
            IDictionary<string, object> node = descrNode.GetNode("position");
            _position = FactoryManager.Factory.Build<ILocationSpawnPosition>(node.GetString("type", ""), new object[] { node });
            _count = descrNode.GetInt("count", 0);
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x5ce55c0
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            Vector3 basePosition = _position.Generate(player, location);
            for (int i = 0; i < _count; i++)
            {
                Vector3 dir = (Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward).normalized;
                Vector3 position = basePosition + dir * Random.Range(0f, _radius);
                CharacterModel characterModel = characters.AddAvatar(_avatar, position, location, player);
                characterModel.InitPosition();
                if (!string.IsNullOrEmpty(_behaviour))
                {
                    characterModel.SetBehaviour(_behaviour);
                }
                if (!string.IsNullOrEmpty(_locationObjectId))
                {
                    characterModel.SetLocationObjectId(_locationObjectId);
                }
            }
        }
    }
}
