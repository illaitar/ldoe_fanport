// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.BunkerLiftObjectModel
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class BunkerLiftObjectModel : LyingObjectModel
    {
        // PORTED_RVA: 0x6070160
        private static readonly IDictionary<string, LiftRequirement> _liаtRequirementMap = new Descriptions<LiftRequirement>
        {
            { "", LiftRequirement.True },
            { "true", LiftRequirement.True },
            { "code", LiftRequirement.Code },
            { "device", LiftRequirement.Device }
        };

        // PORTED_RVA: 0x606fdd4
        public BunkerLiftObjectModel(string uId, EntityContext context, BunkerLiftLocationObjectDescription description, IDictionary<string, object> initNode)
            : base(uId, context, description, initNode)
        {
            IDictionary<string, object> descrNode = description.DescriptionNode;
            SetAsPrimitiveProperty("entrance_point_id", descrNode.GetString("entrance_point_id", ""));
            SetAsPrimitiveProperty("level_indexes", descrNode.GetIntList("level_indexes"));
            SetAsPrimitiveProperty("code_location", descrNode.GetString("code_location", ""));
            SetAsPrimitiveProperty("lift_requirement", GetLiftRequirement(descrNode.GetString("lift_requirement", "")));
            _bounds.Value = new Bounds(Position, Vector3.one * descrNode.GetFloat("bounds_size", 1f));
        }

        // PORTED_RVA: 0x6070090
        private LiftRequirement GetLiftRequirement(string liftRequirementId)
        {
            return _liаtRequirementMap[liftRequirementId];
        }

        // PORTED_RVA: 0x65c4f94
        private PrimitiveProperty<T1> SetAsPrimitiveProperty<T1>(string key, T1 value)
        {
            NonSerializableProperty<T1> property = new NonSerializableProperty<T1>(value);
            _properties[key] = property;
            return property;
        }
    }
}
