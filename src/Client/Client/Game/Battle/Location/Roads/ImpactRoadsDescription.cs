// PORTED_CLASS: Client.Game.Battle.Location.Roads.ImpactRoadsDescription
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
    public class ImpactRoadsDescription : RoadsDescriptionBase
    {
        // PORTED_RVA: 0x5254fac
        public TracesDrawerDescription TracesDrawerDescription { get; }

        // PORTED_RVA: 0x5254fb4
        public ITracesLifetimeControllerDescription TracesLifetimeControllerDescription { get; }

        // PORTED_RVA: 0x5254fbc
        public bool UseAdditionalChannelsForTraces { get; }

        // PORTED_RVA: 0x5254fc4
        public string Particle { get; }

        // PORTED_RVA: 0x5254fcc
        public int MaxTraceCount { get; }

        // PORTED_RVA: 0x5254fd4
        public int CountGridElementsInLine { get; }

        // PORTED_RVA: 0x5254fdc
        public byte ParticleChannelMask { get; }

        // PORTED_RVA: 0x5254fe4
        public ImpactRoadsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            UseAdditionalChannelsForTraces = descrNode.GetBool("use_additional_channels_for_traces", false);
            TracesDrawerDescription = new TracesDrawerDescription(descrNode.TryGetNode("traces_drawer_description"));
            IDictionary<string, object> lifetimeNode = descrNode.TryGetNode("traces_lifetime_controller_description");
            TracesLifetimeControllerDescription = FactoryManager.Factory.Build<ITracesLifetimeControllerDescription>(lifetimeNode.GetString("type", ""), lifetimeNode);
            Particle = descrNode.GetString("particle", "");
            MaxTraceCount = descrNode.GetInt("max_trace_count", 0);
            CountGridElementsInLine = descrNode.GetInt("count_grid_elements_in_line", 0);
            ParticleChannelMask = (byte)RoadsHelper.ConvertStringToChannelMask(descrNode.GetString("particle_channel_mask", ""));
        }

        // PORTED_RVA: 0x52556e0
        public override IRoadsController CreateRoadsController(GameManager manager, LocationDescription description, Camera camera, Transform locationTransform)
        {
            return new ImpactRoadsController(manager, this, description, camera, locationTransform);
        }
    }
}
