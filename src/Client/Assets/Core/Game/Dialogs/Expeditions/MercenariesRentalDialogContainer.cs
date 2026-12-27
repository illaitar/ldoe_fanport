// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesRentalDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesRentalDialogContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _itemsRoot;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController> _mercenaryRentalItemControllers;
        // PORTED_RVA: 0x519430c
        public global::UnityEngine.Transform ItemsRoot => _itemsRoot;

        // PORTED_RVA: 0x5194314
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController> MercenaryRentalItemControllers => _mercenaryRentalItemControllers;

        // PORTED_RVA: 0x519431c
        public MercenariesRentalDialogContainer() { }
    }
}
