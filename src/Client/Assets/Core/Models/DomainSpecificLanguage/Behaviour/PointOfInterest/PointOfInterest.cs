// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public abstract class PointOfInterest : TypedDescription, IPointOfInterest, ITypedDescription, IDescription, IIdentified, ITyped
    {
        protected static readonly Vector3 IncorrectVector3;
        protected readonly Vector3 _offset;

        // PORTED_RVA: 0x46a6590
        protected PointOfInterest(IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
            _offset = descrNode.GetVector3("offset");
        }

        // PORTED_RVA: 0x46a8b9c
        public Vector3 Generate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return OnGenerate(player, location, owner, arguments) + GetOffset(player, location, owner, arguments);
        }

        // PORTED_RVA: 0x46b0fdc
        protected virtual Vector3 GetOffset(Player player, LocationModel location, CharacterModel owner, IArguments arguments)
        {
            return _offset;
        }

        protected abstract Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null);

        // PORTED_RVA: 0x46b0fe8
        static PointOfInterest()
        {
            IncorrectVector3 = Vector3.one * float.MaxValue;
        }
    }
}
