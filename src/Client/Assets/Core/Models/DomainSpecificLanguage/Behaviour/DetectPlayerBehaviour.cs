// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.DetectPlayerBehaviour
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class DetectPlayerBehaviour : AttackPlayerBehaviour<DetectPlayerBehaviourDescription>
    {
        // PORTED_RVA: 0x4678c0c
        public override bool RunOnPlayerDeath => false;

        // PORTED_RVA: 0x4678c14
        public DetectPlayerBehaviour(DetectPlayerBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x4678c6c
        protected override bool CheckPlayerDetected(float distance, CharacterModel character)
        {
            bool detected = Description.DetectRequirement.Check(_playerCharacter, Arguments);
            if (detected)
            {
                Description.DetectReward.Award(character);
            }
            else
            {
                Description.UndetectReward.Award(character);
            }

            return detected;
        }
    }
}
