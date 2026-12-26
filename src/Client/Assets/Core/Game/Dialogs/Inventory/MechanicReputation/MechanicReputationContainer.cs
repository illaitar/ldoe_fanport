// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationContainer
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicReputationContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeController MechanicExchange;
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicPerksController MechanicPerks;
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangeBubble ExchangeBubble
        {
            // PORTED_RVA: 0x50b8404
            get;
            // PORTED_RVA: 0x50b840c
            private set;
        }
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.Dialogs.Inventory.Exchange.AnimatedExperienceBarController AnimatedExperienceBar
        {
            // PORTED_RVA: 0x50b8414
            get;
            // PORTED_RVA: 0x50b841c
            private set;
        }
        [field: global::UnityEngine.SerializeField]
        public global::Assets.Core.Game.UI.State.StateElementBase MechanicExchangeMaxLevel
        {
            // PORTED_RVA: 0x50b8424
            get;
            // PORTED_RVA: 0x50b842c
            private set;
        }

        // PORTED_RVA: 0x50b8434
        public MechanicReputationContainer()
        {
        }
    }
}
