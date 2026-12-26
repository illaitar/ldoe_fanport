// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TargetAvatarPathLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TargetAvatarPathLocationAction : SetPathLocationAction<SimplePathLocationActionDescription>
    {
        // PORTED_RVA: 0x45b629c
        public TargetAvatarPathLocationAction(SimplePathLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b6314
        protected override Vector3[] GetPath()
        {
            return _context.LocationModel.FindPath(
                _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value,
                _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value,
                Description.Indent);
        }
    }
}
