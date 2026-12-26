// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.AlarmLightTriggerContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class AlarmLightTriggerContainer : LightTriggerContainer
    {
        public Animation AlarmAnimation;
        public List<GameObject> Projections;
        public Material AlertEmissionMaterial;
        public Transform RotatorRoot;

        // PORTED_RVA: 0x4abf650
        public AlarmLightTriggerContainer()
        {
        }
    }
}
