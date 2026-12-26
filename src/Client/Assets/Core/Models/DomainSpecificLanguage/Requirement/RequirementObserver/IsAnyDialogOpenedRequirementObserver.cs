// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IsAnyDialogOpenedRequirementObserver
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class IsAnyDialogOpenedRequirementObserver : RequirementObserver<IsAnyDialogOpenedRequirement>
    {
        private DialogModelView _dialogsModel;

        // PORTED_RVA: 0x47b34a8
        public IsAnyDialogOpenedRequirementObserver(IEntity entity, IsAnyDialogOpenedRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b3508
        protected override void OnAttach()
        {
            _dialogsModel = _entity.Context.ModelView.DialogsModel;
            _dialogsModel.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47b362c
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b3674
        protected override void OnDetach()
        {
            if (_dialogsModel != null)
            {
                _dialogsModel.Changed -= OnChanged;
            }
        }
    }
}
