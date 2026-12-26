// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponFxController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public abstract class WeaponFxController : global::UnityEngine.MonoBehaviour
    {
        public abstract void Play();
        public abstract void Stop();

        // PORTED_RVA: 0x4aae408
        protected WeaponFxController()
        {
        }
    }
}
