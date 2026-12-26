// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.IndentPointPathLocationAction
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class IndentPointPathLocationAction : SetPathLocationAction<IndentPointPathLocationActionDescription>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4569644
        public IndentPointPathLocationAction(IndentPointPathLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x456970c
        private Vector3 GetSourcePosition(ILocationObject currentTarget)
        {
            return Description.GetModifiedTargetPosition(
                currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value,
                GetTargetRotation(currentTarget),
                _character.Position);
        }

        // PORTED_RVA: 0x45698ec
        private Vector3 GetTargetRotation(ILocationObject currentTarget)
        {
            if (currentTarget is IBuilding building)
            {
                return building.Get<ActualProperty<Vector3>>("rotation_on_scene").Value;
            }

            return currentTarget.GetProperty<Vector3Property>("rotation").Value;
        }

        // PORTED_RVA: 0x4569a94
        protected override Vector3[] GetPath()
        {
            return _context.LocationModel.FindPath(_character.Position, GetSourcePosition(_target));
        }
    }
}
