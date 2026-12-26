// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IsDialogOpenedRequirementObserver
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class IsDialogOpenedRequirementObserver : RequirementObserver<IsDialogOpenedRequirement>
    {
        private DialogModelView _dialogsModel;

        // PORTED_RVA: 0x47b3990
        public IsDialogOpenedRequirementObserver(IEntity entity, IsDialogOpenedRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b39f0
        protected override void OnAttach()
        {
            _dialogsModel = _entity.Context.ModelView.DialogsModel;
            _dialogsModel.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47b3b14
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b3b5c
        protected override void OnDetach()
        {
            if (_dialogsModel != null)
            {
                _dialogsModel.Changed -= OnChanged;
            }
        }
    }
}
