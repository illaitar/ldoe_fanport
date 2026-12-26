// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DelaySawmillProcessingAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DelaySawmillProcessingAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private const string ProcessingStateComponentKey = "processing_state";
        private const sbyte StateWork = (sbyte)2;

        // PORTED_RVA: 0x454c0e8
        public DelaySawmillProcessingAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x454c160
        protected override void OnStart()
        {
            if (_character.States.ContainsKey("player_stealth"))
            {
                _character.States.Deactivate("player_stealth");
            }

            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            base.OnStart();
        }

        // PORTED_RVA: 0x454c4fc
        protected override void OnDelayComplete()
        {
            _character.DragBox.InventoryParts[0].Cells[0].Clear();
            LocationObjectModel locationObject = (LocationObjectModel)_target;
            LocationSbyteObjectComponentDescription component = locationObject.Description.Components.Get<LocationSbyteObjectComponentDescription>(ProcessingStateComponentKey);
            component.GetLocationResource(_context.LocationModel, locationObject).SetValue(StateWork);
        }
    }
}
