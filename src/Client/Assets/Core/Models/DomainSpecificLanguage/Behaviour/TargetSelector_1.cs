// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TargetSelector`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class TargetSelector<T> : ITargetSelector where T : ITargetSelectorDescription
    {
        protected readonly T Description;
        protected CharacterModel _target;

        // PORTED_RVA: 0x7bb0fd8
        public CharacterModel Target
        {
            get { return _target; }
        }

        // PORTED_RVA: 0x7bb0fa8
        protected TargetSelector(T description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x7bb0fe0
        public virtual void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
        }
    }
}
