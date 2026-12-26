// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CodeLocationRequirementObserver
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CodeLocationRequirementObserver : RequirementObserver<CodeLocationRequirement>
    {
        private CodeLocation _codeLocation;

        // PORTED_RVA: 0x4789df4
        public CodeLocationRequirementObserver(IEntity entity, CodeLocationRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4789e54
        protected override void OnAttach()
        {
            if (!_entity.Context.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary.TryGetValue(_requirement.Code, out _codeLocation))
            {
                return;
            }
            _codeLocation.OnUnlocked += OnUnlocked;
        }

        // PORTED_RVA: 0x478a014
        private void OnUnlocked(bool value)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x478a018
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

        // PORTED_RVA: 0x478a0ac
        protected override void OnDetach()
        {
            if (_codeLocation == null)
            {
                return;
            }
            _codeLocation.OnUnlocked -= OnUnlocked;
        }
    }
}
