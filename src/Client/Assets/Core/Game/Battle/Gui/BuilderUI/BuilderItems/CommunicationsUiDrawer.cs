// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.CommunicationsUiDrawer
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public sealed class CommunicationsUiDrawer
    {
        private readonly ICommunicationsUiContainer _itemContainer;
        private readonly IList<IItemCommunicationUiDrawer> _communicationUiDrawers;

        // PORTED_RVA: 0x4cb8d5c
        public CommunicationsUiDrawer(IBuildingDescription description, GameManager manager, ICommunicationsUiContainer itemContainer)
        {
            _itemContainer = itemContainer;
            _communicationUiDrawers = new List<IItemCommunicationUiDrawer>(description.CommunicationsDescription.CommunicationDescriptions.Count);
            foreach (ICommunicationBuildingDescription communicationDescription in description.CommunicationsDescription.CommunicationDescriptions.Values)
            {
                _communicationUiDrawers.Add(FactoryManager.Factory.Build<IItemCommunicationUiDrawer>(communicationDescription.Type, manager, communicationDescription, itemContainer));
            }
        }

        // PORTED_RVA: 0x4cb9594
        public void DrawCommunications()
        {
            foreach (IItemCommunicationUiDrawer drawer in _communicationUiDrawers)
            {
                drawer.DrawCommunication();
            }
            _itemContainer.DisableUnusedSlots();
        }
    }
}
