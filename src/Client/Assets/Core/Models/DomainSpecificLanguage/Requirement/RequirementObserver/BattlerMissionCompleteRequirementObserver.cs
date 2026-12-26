// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BattlerMissionCompleteRequirementObserver
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Property;
using Models.Model.Battler.BattlerData;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BattlerMissionCompleteRequirementObserver : RequirementObserver<BattlerMissionCompleteRequirement>
    {
        private readonly IBattlerModel _battlerModel;

        // PORTED_RVA: 0x47850e0
        public BattlerMissionCompleteRequirementObserver(IEntity entity, BattlerMissionCompleteRequirement requirement) : base(entity, requirement)
        {
            _battlerModel = _entity.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
        }

        // PORTED_RVA: 0x4785330
        protected override void OnAttach()
        {
            _battlerModel.Changed += OnChanged;
            _battlerModel.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x47854dc
        private void OnChanged(IProperty property)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x4785524
        private void OnUpdated()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478556c
        protected override void OnDetach()
        {
            _battlerModel.Changed -= OnChanged;
            _battlerModel.Updated -= OnUpdated;
        }
    }
}
