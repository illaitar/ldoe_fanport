// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ContainerIsUnlockedRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ContainerIsUnlockedRequirementObserver : RequirementObserver<ContainerIsUnlockedRequirement>
    {
        private UnlockModel _unlockModel;

        // PORTED_RVA: 0x478b08c
        public ContainerIsUnlockedRequirementObserver(IEntity entity, ContainerIsUnlockedRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478b0ec
        protected override void OnAttach()
        {
            if (ContainerIsUnlockedRequirement.TryGetUnlockModel(_entity, out _unlockModel))
            {
                _unlockModel.OnChanged += OnUnlockChanged;
            }
        }

        // PORTED_RVA: 0x478b194
        private void OnUnlockChanged(bool state)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478b1dc
        protected override void OnDetach()
        {
            if (_unlockModel != null)
            {
                _unlockModel.OnChanged -= OnUnlockChanged;
            }
        }
    }
}
