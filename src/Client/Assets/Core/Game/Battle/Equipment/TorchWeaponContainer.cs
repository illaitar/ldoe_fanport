// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.TorchWeaponContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class TorchWeaponContainer : global::Assets.Core.Game.Battle.Equipment.WeaponContainer
    {
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> FireEffects;

        // PORTED_RVA: 0x4aad760
        public override void AddEffect(global::UnityEngine.GameObject go)
        {
            FireEffects.Add(go);
        }

        // PORTED_RVA: 0x4aad810
        public override void RemoveDestroySFX(global::UnityEngine.GameObject go)
        {
            FireEffects.Remove(go);
            global::UnityEngine.Object.Destroy(go);
        }

        // PORTED_RVA: 0x4aad8c8
        public TorchWeaponContainer()
        {
        }
    }
}
