// PORTED_CLASS: Assets.Core.Models.Effect.Views.StunEffectView
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect.Views.ViewDescriptions;

namespace Assets.Core.Models.Effect.Views
{
    public sealed class StunEffectView : EffectViewBase<IEffect, StunEffectViewDescription>
    {
        private readonly CharacterModel _character;
        private readonly CharacterAnimatorController _characterAnimatorController;

        // PORTED_RVA: 0x5df8438
        public StunEffectView(StunEffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
            _character = (CharacterModel)Effect.Entity;
            _characterAnimatorController = CharacterController.CharacterContainer.AnimatorController;
            if (ViewDescription.RunAnimation)
            {
                CharacterModel entity = (CharacterModel)Effect.Entity;
                string sound = ViewDescription.Sound.GetLabel(entity, entity.Context.Arguments);
                entity.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, sound, ViewDescription.Fx);
                _characterAnimatorController.ActivateWeapon(false);
                _characterAnimatorController.ActivateTool(false);
            }
        }

        // PORTED_RVA: 0x5df8738
        public override void Update(float deltaTime)
        {
        }

        // PORTED_RVA: 0x5df873c
        public override void Dispose()
        {
            if (ViewDescription.RunAnimation && ViewDescription.SetActionStopTrigger)
            {
                _character.CallAnimationStop();
            }
            if (ViewDescription.RunAnimation && ViewDescription.UpdateWeaponView)
            {
                _characterAnimatorController.SetTool(null, null, null, null);
                CharacterController.UpdateCurrentWeapon();
            }
        }
    }
}
