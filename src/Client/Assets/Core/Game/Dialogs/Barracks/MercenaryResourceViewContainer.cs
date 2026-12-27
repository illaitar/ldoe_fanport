// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryResourceViewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public sealed class MercenaryResourceViewContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController _contractItemController;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController> tokenControllers;

        public global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController ContractItemController
        {
            // PORTED_RVA: 0x52c0a30
            get => _contractItemController;
        }

        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController> TokenControllers
        {
            // PORTED_RVA: 0x52c0a38
            get => tokenControllers;
        }

        public MercenaryResourceViewContainer() { }
    }
}
