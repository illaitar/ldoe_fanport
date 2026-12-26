// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDialogViewDescription
    {
        // PORTED_RVA: 0x4ecf928
        public float MarkerMaxSpeed { get; }

        // PORTED_RVA: 0x4ecf930
        public float MarkerAcceleration { get; }

        // PORTED_RVA: 0x4ecf938
        // PORTED_RVA: 0x4ecf940
        public Dictionary<string, RadioStateViewDescription> States { get; private set; }

        // PORTED_RVA: 0x4ecd000
        public RadioDialogViewDescription(IDictionary<string, object> descrNode)
        {
            MarkerMaxSpeed = descrNode.GetFloat("marker_max_speed");
            MarkerAcceleration = descrNode.GetFloat("marker_acceleration");
            States = new Dictionary<string, RadioStateViewDescription>();
            IDictionary<string, object> points = descrNode.GetNode("points");
            foreach (KeyValuePair<string, object> pair in points)
            {
                States[pair.Key] = new RadioStateViewDescription(points.GetNode(pair.Key));
            }
        }
    }
}
