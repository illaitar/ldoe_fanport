// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StaticTransportDriveLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StaticTransportDriveLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45b08f4
        public StaticTransportDriveLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b096c
        protected override void OnStart()
        {
            TransportModel transportModel = (TransportModel)_target;
            _character.ClearDpadSpeed();
            Vector3 usePoint = transportModel.GetProperty<ActualProperty<Vector3>>("use_point").Value;
            _character.SetPosition(new Vector3(usePoint.x, _character.Position.y, usePoint.z), true, true, true);
            _character.SetRotation(transportModel.RotationProperty.Value, true);
        }
    }
}
