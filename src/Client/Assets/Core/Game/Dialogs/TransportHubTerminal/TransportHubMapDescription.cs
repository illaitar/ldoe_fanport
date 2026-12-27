// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubMapDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubMapDescription : Description
    {
        // PORTED_RVA: 0x4dd1418
        public float MinX { get; }

        // PORTED_RVA: 0x4dd1420
        public float MaxX { get; }

        // PORTED_RVA: 0x4dd1428
        public float MinY { get; }

        // PORTED_RVA: 0x4dd1430
        public float MaxY { get; }

        // PORTED_RVA: 0x4dd0968
        public TransportHubMapDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            MinX = descrNode.GetFloat("min_x");
            MaxX = descrNode.GetFloat("max_x");
            MinY = descrNode.GetFloat("min_y");
            MaxY = descrNode.GetFloat("max_y");
        }
    }
}
