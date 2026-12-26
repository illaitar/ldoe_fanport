// PORTED_CLASS: Assets.Core.Models.Effect.Views.WeaponAnimationEffectView
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;

namespace Assets.Core.Models.Effect.Views
{
    public class WeaponAnimationEffectView : EffectViewBase<TickEffect, WeaponAnimationEffectViewDescription>
    {
        private readonly CharacterController _characterController;

        // PORTED_RVA: 0x5df87d0
        public WeaponAnimationEffectView(WeaponAnimationEffectViewDescription description, GameManager manager, CharacterController characterController, TickEffect effect)
            : base(description, manager, characterController, effect)
        {
            _characterController = characterController;
            _characterController.CharacterContainer.AnimatorController.RunWeaponAnimation(description.WeaponAnimationStartTrigger);
        }

        // PORTED_RVA: 0x5df888c
        public override void Update(float deltaTime)
        {
        }

        // PORTED_RVA: 0x5df8890
        public override void Dispose()
        {
            _characterController.CharacterContainer.AnimatorController.RunWeaponAnimation(ViewDescription.WeaponAnimationEndTrigger);
        }
    }
}
