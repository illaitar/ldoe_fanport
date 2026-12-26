// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeContainer
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicExchangeContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.UI.Button Upgrade;
        public global::TMPro.CustomText Timer;
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangePanelController ExchangePanelController
        {
            // PORTED_RVA: 0x50b38e0
            get;
            // PORTED_RVA: 0x50b38e8
            private set;
        }

        // PORTED_RVA: 0x50b38f0
        public MechanicExchangeContainer()
        {
        }
    }
}
