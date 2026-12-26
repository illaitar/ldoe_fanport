// PORTED_CLASS: Assets.Core.Game.Battle.Target.MarckController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class MarckController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Target.TargetCheckerContainer Container;
        protected bool Inited;

        // PORTED_RVA: 0x4a7450c
        // PORTED_RVA: 0x4a745bc
        public event global::System.Action<global::UnityEngine.Collider> TriggerEnter;

        // PORTED_RVA: 0x4a7466c
        // PORTED_RVA: 0x4a7471c
        public event global::System.Action<global::UnityEngine.Collider> TriggerExit;

        // PORTED_RVA: 0x4a73394
        public void Init()
        {
            Inited = true;
        }

        // PORTED_RVA: 0x4a747cc
        public void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (Inited && TriggerEnter != null)
            {
                TriggerEnter(other);
            }
        }

        // PORTED_RVA: 0x4a747f0
        public void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (Inited && TriggerExit != null)
            {
                TriggerExit(other);
            }
        }

        // PORTED_RVA: 0x4a73630
        public override void Dispose()
        {
            Inited = false;
            TriggerEnter = null;
            TriggerExit = null;
        }

        // PORTED_RVA: 0x4a7366c
        public MarckController()
        {
        }
    }
}
