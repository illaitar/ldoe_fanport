// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DropStorageDragBoxLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DropStorageDragBoxLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x4555818
        public DropStorageDragBoxLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _characterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45558e0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45558e4
        protected override void OnStart()
        {
            Vector3 direction = (_target.GetProperty<ActualProperty<Vector3>>("position").Value - _characterModel.Position).normalized;
            _characterModel.SetRotation(direction.RotationVector(), true);
            _characterModel.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x4555ba4
        protected override void Disposed()
        {
        }
    }
}
