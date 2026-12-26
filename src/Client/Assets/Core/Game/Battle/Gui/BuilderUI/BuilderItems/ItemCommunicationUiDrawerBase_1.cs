// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ItemCommunicationUiDrawerBase`1
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Builder.Building.Views;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public abstract class ItemCommunicationUiDrawerBase<TDescription> : IItemCommunicationUiDrawer
        where TDescription : ICommunicationBuildingDescription
    {
        protected readonly TDescription _description;
        protected readonly GameManager _manager;
        private readonly ICommunicationsUiContainer _itemContainer;

        // PORTED_RVA: 0x6df9ae0
        protected ItemCommunicationUiDrawerBase(GameManager manager, TDescription description, ICommunicationsUiContainer itemContainer)
        {
            _description = description;
            _manager = manager;
            _itemContainer = itemContainer;
        }

        // PORTED_RVA: 0x6df9b40
        public void DrawCommunication()
        {
            CommunicationUiSlot slot = _itemContainer.GetCommunicationViewSlot();
            if (slot == null)
            {
                return;
            }

            slot.RootGo.SetSafeActive(true);
            string amountText = GetAmountText();
            CommunicationView communicationView = _manager.References.CommunicationViews[_description.SupplyId];
            slot.Amount.SetText(amountText);
            slot.Icon.sprite = _manager.LoadManager.GetSprite(communicationView.UiIconSmall);
            slot.State.State = GetUiState();
        }

        protected abstract int GetUiState();

        protected abstract string GetAmountText();
    }
}
