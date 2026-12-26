// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ProducerItemCommunicationUiDrawer
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public sealed class ProducerItemCommunicationUiDrawer : ItemCommunicationUiDrawerBase<ProducerCommunicationBuildingDescription>
    {
        // PORTED_RVA: 0x4cb9aec
        public ProducerItemCommunicationUiDrawer(GameManager manager, ProducerCommunicationBuildingDescription description, ICommunicationsUiContainer itemContainer)
            : base(manager, description, itemContainer)
        {
        }

        // PORTED_RVA: 0x4cb9b5c
        protected override int GetUiState()
        {
            return 1;
        }

        // PORTED_RVA: 0x4cb9b64
        protected override string GetAmountText()
        {
            int amount = (int)_description.ProduceAmount.Generate(_manager.Player, _manager.Player.Context.Arguments);
            return string.Format("+{0}", amount);
        }
    }
}
