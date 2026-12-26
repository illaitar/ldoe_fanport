// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AvatarsInRectangleChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AvatarsInRectangleChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _avatars;
        private readonly Vector2 _extends;

        // PORTED_RVA: 0x604f1f0
        public AvatarsInRectangleChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatars = descrNode.GetHashSetString("avatars");
            _extends = descrNode.GetVector2("extends");
        }

        // PORTED_RVA: 0x604f2a8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            foreach (CharacterModel character in context.LocationModel.Characters)
            {
                if (_avatars.Contains(character.AvatarDescription.Id))
                {
                    Vector3 ownerPos = owner.GetProperty<Vector3Property>("position").Value;
                    Vector3 characterPos = character.GetProperty<Vector3Property>("position").Value;
                    if (IsPointInsideRectangle(ownerPos, _extends, characterPos))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x604f6d0
        private bool IsPointInsideRectangle(Vector3 center, Vector2 extends, Vector3 point)
        {
            return point.x >= center.x - extends.x && point.x <= center.x + extends.x && point.z >= center.z - extends.y && point.z <= center.z + extends.y;
        }
    }
}
