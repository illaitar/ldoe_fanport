// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AvatarsNearChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AvatarsNearChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _avatars;
        private readonly float _distance;

        // PORTED_RVA: 0x604fcbc
        public AvatarsNearChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatars = descrNode.GetHashSetString("avatars");
            _distance = descrNode.GetFloat("distance", 0f);
        }

        // PORTED_RVA: 0x604fd70
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            foreach (CharacterModel character in context.LocationModel.Characters)
            {
                if (_avatars.Contains(character.AvatarDescription.Id))
                {
                    Vector3 characterPos = character.GetProperty<Vector3Property>("position").Value;
                    Vector3 ownerPos = owner.GetProperty<Vector3Property>("position").Value;
                    if ((characterPos - ownerPos).sqrMagnitude < _distance * _distance)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
