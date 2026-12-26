// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.WorkbenchCommunicationExtension
using Assets.Core.Any;
using Assets.Core.Models.Builder.Workbench;
using Common.ReactCore;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions
{
    public class WorkbenchCommunicationExtension : BaseCoreController, ICommunicationExtensionController, IController
    {
        private readonly IBuilding _workbenchBuilding;
        private readonly IBuildingCommunication _communication;
        private IWorkbench _workbench;

        // PORTED_RVA: 0x5f28b5c
        public WorkbenchCommunicationExtension(IBuilding workbenchBuilding, IBuildingCommunication communication)
        {
            _workbenchBuilding = workbenchBuilding;
            _communication = communication;
        }

        // PORTED_RVA: 0x5f2a104
        protected override void OnActivate()
        {
            _workbench = _workbenchBuilding.Get<IWorkbench>("workbench");
            _workbench.Changed += OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x5f2a2b8
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x5f2a2bc
        public void UpdateState()
        {
            if (_workbench.Working)
            {
                _communication.Enable();
            }
            else
            {
                _communication.Disable();
            }
        }

        // PORTED_RVA: 0x5f2a430
        protected override void OnDeactivate()
        {
            _workbench.Changed -= OnWorkbenchChanged;
        }
    }
}
