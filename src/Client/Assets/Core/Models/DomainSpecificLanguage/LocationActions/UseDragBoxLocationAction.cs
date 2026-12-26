// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseDragBoxLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class UseDragBoxLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        public bool Success
        {
            // PORTED_RVA: 0x45c11bc
            get;
            // PORTED_RVA: 0x45c11c4
            private set;
        }

        public DragBoxObjectModel DragBoxObjectModel
        {
            // PORTED_RVA: 0x45c11cc
            get;
        }

        // PORTED_RVA: 0x45c11d4
        public UseDragBoxLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            DragBoxObjectModel = (DragBoxObjectModel)target;
        }

        // PORTED_RVA: 0x45c129c
        protected override void OnStart()
        {
            DragBoxObjectModel.Pause(2);
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            _character.SetRotation(direction.normalized.RotationVector());
            base.OnStart();
        }

        // PORTED_RVA: 0x45c15bc
        protected override void OnDelayComplete()
        {
            Success = DragBoxObjectModel.TakeCheck(_character);
            if (!Success)
            {
                Complete();
                return;
            }
            DragBoxObjectModel.Take(_character);
        }
    }
}
