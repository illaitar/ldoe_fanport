// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AvatarMoveSpeed
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public readonly struct AvatarMoveSpeed
    {
        public readonly float Speed;
        public readonly float MoveBlend;

        // PORTED_RVA: 0x4523480
        public AvatarMoveSpeed(float speed, float moveBlend)
        {
            Speed = speed;
            MoveBlend = moveBlend;
        }

        // PORTED_RVA: 0x4516e94
        public float ApplyTo(CharacterModel character, float actionBlend)
        {
            float maxBlend = character.GetMaximumMoveBlend();
            if (maxBlend <= actionBlend)
            {
                actionBlend = maxBlend;
            }

            character.SetDpadSpeed(MoveBlend * actionBlend);
            // LDOE_PATCH: Apply non-persistent runtime hit-stagger slow multiplier
            return Speed * character.CurrentDpadSpeed * character.RuntimeHitSlowMultiplier;
        }
    }
}
