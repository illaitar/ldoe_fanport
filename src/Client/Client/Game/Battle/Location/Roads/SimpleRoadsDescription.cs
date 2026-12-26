// PORTED_CLASS: Client.Game.Battle.Location.Roads.SimpleRoadsDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Client.Game.Battle.Location.Roads.TracesDrawer;
using Client.Game.Battle.Location.Roads.TracesLifetime;
using Extensions;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class SimpleRoadsDescription : RoadsDescriptionBase
    {
        // PORTED_RVA: 0x5256e68
        public TracesDrawerDescription TracesDrawerDescription { get; }

        // PORTED_RVA: 0x5256e70
        public ITracesLifetimeControllerDescription TracesLifetimeControllerDescription { get; }

        // PORTED_RVA: 0x5256e78
        public bool UseAdditionalChannelsForTraces { get; }

        // PORTED_RVA: 0x5256e80
        public SimpleRoadsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            UseAdditionalChannelsForTraces = descrNode.GetBool("use_additional_channels_for_traces", false);
            TracesDrawerDescription = new TracesDrawerDescription(descrNode.TryGetNode("traces_drawer_description"));
            IDictionary<string, object> lifetimeNode = descrNode.TryGetNode("traces_lifetime_controller_description");
            TracesLifetimeControllerDescription = FactoryManager.Factory.Build<ITracesLifetimeControllerDescription>(lifetimeNode.GetString("type", ""), lifetimeNode);
        }

        // PORTED_RVA: 0x52570c0
        public override IRoadsController CreateRoadsController(GameManager manager, LocationDescription description, Camera camera, Transform locationTransform)
        {
            return new SimpleRoadsController(manager, this, description, camera);
        }
    }
}
