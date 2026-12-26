// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsExchangeDialogContainer
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class TicketsExchangeDialogContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image NpcIcon;
        public global::UnityEngine.UI.Image TitleIcon;
        public global::TMPro.CustomText TitleLabel;
        public global::TMPro.CustomText DescriptionLabel;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button ExchangeButton;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketInfoController> Tickets;

        // PORTED_RVA: 0x50b28fc
        public TicketsExchangeDialogContainer()
        {
        }
    }
}
