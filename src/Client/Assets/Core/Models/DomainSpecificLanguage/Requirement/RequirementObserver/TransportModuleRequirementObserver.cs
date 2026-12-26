// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TransportModuleRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TransportModuleRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportModuleRequirement>
    {
        private bool _state;
        private global::Assets.Core.Models.Transport.TransportModel _transport;

        // PORTED_RVA: 0x47c55c0
        public TransportModuleRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportModuleRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c5620
        protected override void OnAttach()
        {
            _state = Check();
            if (_entity is global::Assets.Core.Models.Transport.TransportModel transport)
            {
                _transport = transport;
                _transport.ModuleBox.StackAdded += OnModuleChanged;
                _transport.ModuleBox.StackRemoved += OnModuleChanged;
            }
        }

        // PORTED_RVA: 0x47c5798
        private void OnModuleChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            bool state = Check();
            if (_state != state)
            {
                _state = state;
                if (state)
                {
                    CallCompleted();
                }
                else
                {
                    CallIncompleted();
                }
            }
        }

        // PORTED_RVA: 0x47c584c
        protected override void OnDetach()
        {
            if (_transport != null)
            {
                _transport.ModuleBox.StackAdded -= OnModuleChanged;
                _transport.ModuleBox.StackRemoved -= OnModuleChanged;
            }
        }
    }
}
