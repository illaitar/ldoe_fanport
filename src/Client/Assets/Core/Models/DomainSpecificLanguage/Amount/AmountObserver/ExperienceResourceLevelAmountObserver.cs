// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ExperienceResourceLevelAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ExperienceResourceLevelAmountObserver : AmountObserver<ExperienceResourceLevelAmount>
    {
        private readonly IExperienceResource _experienceResource;

        // PORTED_RVA: 0x47f0ebc
        public ExperienceResourceLevelAmountObserver(IEntity entity, ExperienceResourceLevelAmount amount)
            : base(entity, amount)
        {
            _experienceResource = _amount.GetResource(entity);
        }

        // PORTED_RVA: 0x47f0f48
        public override void Attach()
        {
            _experienceResource.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x47f1038
        public override void Detach()
        {
            _experienceResource.LevelChanged -= OnLevelChanged;
        }

        // PORTED_RVA: 0x47f112c
        private void OnLevelChanged(IResource resource, int oldvalue, int newvalue)
        {
            CallChanged();
        }
    }
}
