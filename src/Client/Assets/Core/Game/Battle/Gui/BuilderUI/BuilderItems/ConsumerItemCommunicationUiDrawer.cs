// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ConsumerItemCommunicationUiDrawer
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public sealed class ConsumerItemCommunicationUiDrawer : ItemCommunicationUiDrawerBase<ConsumerCommunicationBuildingDescription>
    {
        // PORTED_RVA: 0x4cb9920
        public ConsumerItemCommunicationUiDrawer(GameManager manager, ConsumerCommunicationBuildingDescription description, ICommunicationsUiContainer itemContainer)
            : base(manager, description, itemContainer)
        {
        }

        // PORTED_RVA: 0x4cb9990
        protected override int GetUiState()
        {
            return 0;
        }

        // PORTED_RVA: 0x4cb9998
        protected override string GetAmountText()
        {
            int amount = (int)_description.ConsumeAmount.Generate(_manager.Player, _manager.Player.Context.Arguments);
            return string.Format("-{0}", amount);
        }
    }
}
