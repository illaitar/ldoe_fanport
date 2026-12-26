// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ArgumentPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ArgumentPointOfInterest : PointOfInterest
    {
        private readonly string _xArgument;
        private readonly string _yArgument;
        private readonly string _zArgument;

        // PORTED_RVA: 0x46a6468
        public ArgumentPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _xArgument = descrNode.GetString("x_argument", string.Empty);
            _yArgument = descrNode.GetString("y_argument", string.Empty);
            _zArgument = descrNode.GetString("z_argument", string.Empty);
        }

        // PORTED_RVA: 0x46a6614
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            float x = (float)arguments.GetDouble(_xArgument, 0.0);
            float y = (float)arguments.GetDouble(_yArgument, 0.0);
            float z = (float)arguments.GetDouble(_zArgument, 0.0);
            return new Vector3(x, y, z);
        }
    }
}
