// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.InfoAgentsComponent
using System.Collections.Generic;
using Models.InventoryInfoAgent;
using Models.InventoryInfoController;
using Models.Model.CharacterDescription;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.InventoryInfoAgents;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class InfoAgentsComponent
    {
        private readonly ICharacterDescription _characterDescription;
        private readonly List<IInventoryInfoController> _controllers = new List<IInventoryInfoController>();
        private readonly IInventoryInfoAgents _infoAgents;
        private readonly string _entityId;
        private readonly IInventories _inventories;

        // PORTED_RVA: 0x8a52db8
        public InfoAgentsComponent(string entityId, IInventories inventories, IInventoryInfoAgents infoAgents, ICharacterDescription characterDescription)
        {
            _entityId = entityId;
            _inventories = inventories;
            _characterDescription = characterDescription;
            _infoAgents = infoAgents;
        }

        // PORTED_RVA: 0x8a52ea0
        public void Init()
        {
            foreach (IInventoryDescription inventoryDescription in _characterDescription.InfoInventories)
            {
                ISizeInventory inventory = _inventories.Get<ISizeInventory>(inventoryDescription.Id);
                InventoryInfoController controller = new InventoryInfoController(inventory);
                controller.Activate();
                _controllers.Add(controller);
                InventoryInfoAgent agent = new InventoryInfoAgent(_entityId, inventory, controller);
                _infoAgents.Add(inventoryDescription.InfoAgentField, agent);
            }
        }

        // PORTED_RVA: 0x8a53558
        public IInventoryInfoAgent GetInventoryInfoAgent(string id)
        {
            return _infoAgents[id];
        }

        // PORTED_RVA: 0x8a53600
        public void Dispose()
        {
            foreach (IInventoryInfoController controller in _controllers)
            {
                controller.Deactivate();
            }

            _controllers.Clear();
        }
    }
}
