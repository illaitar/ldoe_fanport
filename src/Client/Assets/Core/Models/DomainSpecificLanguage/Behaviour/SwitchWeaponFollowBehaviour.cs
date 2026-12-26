// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponFollowBehaviour
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponFollowBehaviour : SwitchWeaponAttackPlayerBehaviour<SwitchWeaponFollowBehaviourDescription>
    {
        // PORTED_RVA: 0x467e1ac
        public override bool RunOnPlayerDeath
        {
            get { return false; }
        }

        // PORTED_RVA: 0x467e1b4
        public SwitchWeaponFollowBehaviour(SwitchWeaponFollowBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467e20c
        protected override bool CheckPlayerDetected(float distance, CharacterModel character)
        {
            return true;
        }
    }
}
