// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetUsePointPathLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetUsePointPathLocationAction : SetPathLocationAction<SimplePathLocationActionDescription>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x459cdc4
        public SetUsePointPathLocationAction(
            SimplePathLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x459ce8c
        protected override Vector3[] GetPath()
        {
            Vector3 charPos = _character.Position;
            Vector3 usePoint = _target.GetProperty<IPrimitiveProperty<Vector3>>("use_point").Value;
            return _context.LocationModel.FindPath(new Vector3(charPos.x, 0f, charPos.z), usePoint);
        }
    }
}
