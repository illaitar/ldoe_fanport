// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PickByIndexPointOfInterest
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class PickByIndexPointOfInterest : PointOfInterest
    {
        private readonly List<IPointOfInterest> _points;
        private readonly IAmount _index;

        // PORTED_RVA: 0x46b03c0
        public PickByIndexPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _points = new List<IPointOfInterest>();
            foreach (object raw in descrNode.GetObjectList("points"))
            {
                _points.Add(ParsePoint(raw));
            }
            _index = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("index", 0));
        }

        // PORTED_RVA: 0x46b0c64
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (_points.Count == 0)
            {
                return Vector3.zero;
            }
            int idx = Mathf.Clamp((int)_index.Generate(owner, arguments), 0, _points.Count - 1);
            return _points[idx].Generate(player, location, owner, arguments);
        }

        // PORTED_RVA: 0x46b08a0
        private static IPointOfInterest ParsePoint(object raw)
        {
            if (raw is IDictionary<string, object> dict)
            {
                return FactoryManager.Factory.Build<IPointOfInterest>(dict.GetString("type", string.Empty), dict);
            }

            return new SimplePointOfInterest(new Dictionary<string, object>
            {
                ["point"] = raw ?? new List<object> { 0, 0, 0 }
            });
        }
    }
}
