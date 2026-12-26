// PORTED_CLASS: Assets.Core.Models.Location.CustomLocationCharacterDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class CustomLocationCharacterDescription : LocationCharacterDescription
    {
        private readonly string _behaviour;
        private readonly Dictionary<string, Vector3> _points;
        private readonly IReward _reward;

        // PORTED_RVA: 0x5cef5c8
        public override string Behaviour => _behaviour;

        // PORTED_RVA: 0x5cef5d0
        public override bool HasPoints => _points.Count > 0;

        // PORTED_RVA: 0x5cef684
        public override bool HasReward => _reward != null;

        // PORTED_RVA: 0x5cef62c
        public override bool HasPoint(string key)
        {
            return _points.ContainsKey(key);
        }

        // PORTED_RVA: 0x5cef694
        public CustomLocationCharacterDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _behaviour = descrNode.GetString("behaviour", string.Empty);
            _points = new Dictionary<string, Vector3>();
            IDictionary<string, object> pointsNode = descrNode.TryGetNode("points");
            if (pointsNode != null)
            {
                foreach (string key in pointsNode.Keys)
                {
                    List<float> coords = pointsNode.GetFloatList(key);
                    _points.Add(key, new Vector3(coords[0], coords[1], coords[2]));
                }
            }
            if (descrNode.ContainsKey("reward"))
            {
                IDictionary<string, object> rewardNode = descrNode.GetNode("reward");
                _reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
            }
        }

        // PORTED_RVA: 0x5cf0318
        public override CharacterModel Generate(LocationModel location, Vector3 position, float rotation)
        {
            CharacterModel character = base.Generate(location, position, rotation);
            _reward?.Award(character);
            foreach (KeyValuePair<string, Vector3> point in _points)
            {
                character.SetPointOfInterest(point.Key, point.Value);
            }
            character.SetBehaviour(_behaviour);
            return character;
        }
    }
}
