// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.DragBoxRequirementObserver
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class DragBoxRequirementObserver : RequirementObserver<DragBoxRequirement>
    {
        private readonly IndexedCollection<DragBoxObjectModel, DragBoxObjectsContext> _dragBoxObjects;

        // PORTED_RVA: 0x478cb9c
        public DragBoxRequirementObserver(IEntity entity, DragBoxRequirement requirement)
            : base(entity, requirement)
        {
            _dragBoxObjects = ((LocationModel)_entity).DragBoxObjects;
        }

        // PORTED_RVA: 0x478cc40
        protected override void OnAttach()
        {
            _dragBoxObjects.Added += OnChanged;
            _dragBoxObjects.Removed += OnChanged;
        }

        // PORTED_RVA: 0x478cd2c
        private void OnChanged(IndexedCollection<DragBoxObjectModel, DragBoxObjectsContext> collection, DragBoxObjectModel item)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478cd74
        protected override void OnDetach()
        {
            _dragBoxObjects.Added -= OnChanged;
            _dragBoxObjects.Removed -= OnChanged;
        }
    }
}
