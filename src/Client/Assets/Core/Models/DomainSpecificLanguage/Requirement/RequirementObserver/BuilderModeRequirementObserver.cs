// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BuilderModeRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BuilderModeRequirementObserver : RequirementObserver<BuilderModeRequirement>
    {
        private bool _state;
        private readonly IInventories _inventories;

        // PORTED_RVA: 0x4787c20
        public BuilderModeRequirementObserver(IEntity entity, BuilderModeRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4787c80
        protected override void OnAttach()
        {
            _state = Check();
            _entity.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode += OnBuilderModeChanged;
            _entity.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode += OnBuilderModeChanged;
        }

        // PORTED_RVA: 0x4787e60
        private void OnBuilderModeChanged()
        {
            bool state = Check();
            if (_state == state)
            {
                return;
            }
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

        // PORTED_RVA: 0x4787f14
        protected override void OnDetach()
        {
            _entity.Context.ModelView.BuilderModeModelView.OnOpenBuilderMode -= OnBuilderModeChanged;
            _entity.Context.ModelView.BuilderModeModelView.OnCloseBuilderMode -= OnBuilderModeChanged;
        }
    }
}
