// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponDetectBehaviour
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponDetectBehaviour : SwitchWeaponAttackPlayerBehaviour<SwitchWeaponDetectBehaviourDescription>
    {
        // PORTED_RVA: 0x467d834
        public override bool RunOnPlayerDeath
        {
            get { return false; }
        }

        // PORTED_RVA: 0x467d83c
        public SwitchWeaponDetectBehaviour(SwitchWeaponDetectBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467d894
        protected override bool CheckPlayerDetected(float distance, CharacterModel character)
        {
            bool detected = Description.DetectRequirement.Check(_playerCharacter, Arguments);
            if (detected)
            {
                Description.DetectReward.Award(character);
            }
            return detected;
        }
    }
}
