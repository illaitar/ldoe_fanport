// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerPrefsRequirementObserver
using Assets.Core.Models.Entity;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerPrefsRequirementObserver : RequirementObserver<PlayerPrefsRequirement>
    {
        // PORTED_RVA: 0x47bc520
        public PlayerPrefsRequirementObserver(IEntity entity, PlayerPrefsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bc580
        protected override void OnAttach()
        {
            LdoePlayerPrefs.ValueChanged += OnIntValueChanged;
        }

        // PORTED_RVA: 0x47bc624
        private void OnIntValueChanged(string key, object value)
        {
            if (_requirement.Key != key)
            {
                return;
            }
            if (_requirement.Check(_entity, _entity.Context.Arguments))
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47bc764
        protected override void OnDetach()
        {
            LdoePlayerPrefs.ValueChanged -= OnIntValueChanged;
        }
    }
}
