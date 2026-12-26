// PORTED_CLASS: Assets.Core.Game.Battle.PointDistanceNodeCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using fastJSON;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class PointDistanceNodeCondition : TypedDescription, IBehaviourConditionDescription
    {
        public float Distance;
        public string RawData;
        private readonly IPointOfInterest _point;

        // PORTED_RVA: 0x4a49194
        public PointDistanceNodeCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            Distance = descrNode.GetFloat("distance", 0f);
            RawData = descrNode.GetString("raw_data", "");
            IDictionary<string, object> node = EmptyRaw.Default;
            if (!string.IsNullOrEmpty(RawData))
            {
                node = JSON.Parse(RawData) as Dictionary<string, object>;
            }

            _point = BuildTypedDescription<IPointOfInterest>(node);
        }

        // PORTED_RVA: 0x4a493b4
        public bool Check(Player player)
        {
            EntityContext context = player.Context;
            Vector3 pointPos = _point.Generate(context.Player, context.Location, context.Player.Character, context.Player.Context.Arguments);
            Vector3 playerPos = player.Character.Position;
            float dx = playerPos.x - pointPos.x;
            float dz = playerPos.z - pointPos.z;
            return dx * dx + dz * dz <= Distance * Distance;
        }
    }
}
