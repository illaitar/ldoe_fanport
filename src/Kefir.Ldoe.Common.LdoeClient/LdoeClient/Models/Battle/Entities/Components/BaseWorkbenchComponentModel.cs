// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.BaseWorkbenchComponentModel
using LdoeClient.Models.Inventories;
using Models.InventoryInfoAgent;
using Models.Model.InventoryInfoAgents;
using Models.Model.WorkbenchDescription;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public abstract class BaseWorkbenchComponentModel : IWorkbenchComponentModel
    {
        private readonly IInventoryModel _sourceInventory;
        private readonly IInventoryModel _resultInventory;
        protected readonly IWorkbenchDescription _workbenchDescription;
        protected IWorkbenchProcessModel _processModel;
        protected readonly IInventoryInfoAgents _infoAgents;

        // PORTED_RVA: 0x8a50aec
        public IWorkbenchProcessModel ProcessModel
        {
            get
            {
                return _processModel;
            }
        }

        // PORTED_RVA: 0x8a50af4
        public IInventoryModel SourceInventory
        {
            get
            {
                return _sourceInventory;
            }
        }

        // PORTED_RVA: 0x8a50afc
        public IInventoryModel ResultInventory
        {
            get
            {
                return _resultInventory;
            }
        }

        // PORTED_RVA: 0x8a50b04
        public IInventoryInfoAgent SourceInventoryInfoAgent
        {
            get
            {
                return _infoAgents[_sourceInventory.Description.InfoAgentField];
            }
        }

        public abstract IWorkbenchDescription WorkbenchDescription { get; }
        public abstract string WorkbenchType { get; }

        // PORTED_RVA: 0x8a50a78
        protected BaseWorkbenchComponentModel(
            IInventoryInfoAgents infoAgents,
            IWorkbenchDescription workbenchDescription,
            IInventoryModel sourceInventory,
            IInventoryModel resultInventory)
        {
            _workbenchDescription = workbenchDescription;
            _sourceInventory = sourceInventory;
            _resultInventory = resultInventory;
            _infoAgents = infoAgents;
        }

        // PORTED_RVA: 0x8a50c9c
        public virtual void AddListeners()
        {
            _processModel.AddListener();
        }

        // PORTED_RVA: 0x8a50d3c
        public virtual void RemoveListeners()
        {
            _processModel.RemoveListener();
        }
    }
}
