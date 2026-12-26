// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.WorkbenchHasFreeSkipsRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class WorkbenchHasFreeSkipsRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.WorkbenchHasFreeSkipsRequirement>
    {
        private readonly global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::Assets.Core.Models.Builder.Workbench.IWorkbench _workbench;

        // PORTED_RVA: 0x47c698c
        public WorkbenchHasFreeSkipsRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.WorkbenchHasFreeSkipsRequirement requirement)
            : base(entity, requirement)
        {
            _characterModel = entity.Get<global::Assets.Core.Models.Characters.CharacterModel>("character");
        }

        // PORTED_RVA: 0x47c6aa4
        protected override void OnAttach()
        {
            _characterModel.UseTarget.Selected += OnTargetChanged;
            UpdateTarget(_characterModel.UseTarget.Item);
        }

        // PORTED_RVA: 0x47c6c00
        protected override void OnDetach()
        {
            _characterModel.UseTarget.Selected -= OnTargetChanged;
            DetachWorkbench();
        }

        // PORTED_RVA: 0x47c6dc0
        private void OnTargetChanged(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Users.LocationObject.ILocationObject> self, global::Assets.Core.Models.Users.LocationObject.ILocationObject oldItem, global::Assets.Core.Models.Users.LocationObject.ILocationObject newItem)
        {
            DetachWorkbench();
            UpdateTarget(newItem);
        }

        // PORTED_RVA: 0x47c6b70
        private void UpdateTarget(global::Assets.Core.Models.Users.LocationObject.ILocationObject newItem)
        {
            if (newItem is global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding workbenchFurnitureBuilding)
            {
                AttachWorkbench(workbenchFurnitureBuilding);
                UpdateWorkbenchStatus(_workbench);
            }
        }

        // PORTED_RVA: 0x47c6cac
        private void DetachWorkbench()
        {
            if (_workbench != null)
            {
                _workbench.Changed -= UpdateWorkbenchStatus;
                _workbench = null;
            }
        }

        // PORTED_RVA: 0x47c6de8
        private void AttachWorkbench(global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding workbenchFurnitureBuilding)
        {
            _workbench = workbenchFurnitureBuilding.Workbench;
            _workbench.Changed += UpdateWorkbenchStatus;
        }

        // PORTED_RVA: 0x47c6ef0
        private void UpdateWorkbenchStatus(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            if (_requirement.Check(_entity, _entity.Context.Arguments))
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }
    }
}
