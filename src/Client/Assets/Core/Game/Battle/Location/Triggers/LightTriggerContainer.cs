// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.LightTriggerContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class LightTriggerContainer : MonoBehaviour
    {
        public bool InvertTrigger;
        public float LifeTime;
        public CustomPointLight CustomPointLight;

        // PORTED_RVA: 0x4abf658
        public LightTriggerContainer()
        {
        }
    }
}
