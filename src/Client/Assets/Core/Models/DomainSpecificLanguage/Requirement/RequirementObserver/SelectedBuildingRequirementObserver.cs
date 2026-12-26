// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.SelectedBuildingRequirementObserver
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using LdoeClient.Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class SelectedBuildingRequirementObserver : RequirementObserver<SelectedBuildingRequirement>
    {
        private Selection<IBuilding> _selectedBuilding;

        // PORTED_RVA: 0x47c1478
        public SelectedBuildingRequirementObserver(IEntity entity, SelectedBuildingRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c14d8
        protected override void OnAttach()
        {
            _selectedBuilding = _entity.Context.ModelView.BuilderModeModelView.SelectedBuilding;
            if (_selectedBuilding != null)
            {
                _selectedBuilding.Selected += OnSelected;
            }
        }

        // PORTED_RVA: 0x47c1628
        private void OnSelected(Selection<IBuilding> self, IBuilding oldItem, IBuilding newItem)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c162c
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c16c0
        protected override void OnDetach()
        {
            if (_selectedBuilding != null)
            {
                _selectedBuilding.Selected -= OnSelected;
            }
        }
    }
}
