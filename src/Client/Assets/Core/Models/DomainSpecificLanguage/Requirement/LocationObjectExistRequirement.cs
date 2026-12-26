// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationObjectExistRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LocationObjectExistRequirement : Requirement
    {
        private readonly string _locationObject;
        private readonly Vector3 _position;
        private readonly bool _needCheckPosition;

        // PORTED_RVA: 0x4768fa0
        public LocationObjectExistRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _locationObject = descrNode.GetString("location_object", "");
            _position = descrNode.GetVector3("position");
            _needCheckPosition = descrNode.ContainsKey("position");
        }

        // PORTED_RVA: 0x4769118
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location == null)
            {
                return false;
            }
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (string.Equals(locationObject.Description.Id, _locationObject) && (!_needCheckPosition || locationObject.Position == _position))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x47694a4
        protected override void Validate(IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("location_object");
        }

        // PORTED_RVA: 0x4769560
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.LocationObjectDescriptions.ContainsKey(_locationObject);
            if (!exists)
            {
                logFunc(this, "There is no " + _locationObject + " location object");
            }
            return exists;
        }
    }
}
