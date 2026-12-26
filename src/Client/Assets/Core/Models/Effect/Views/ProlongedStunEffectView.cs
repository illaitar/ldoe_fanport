// PORTED_CLASS: Assets.Core.Models.Effect.Views.ProlongedStunEffectView
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using Client.Models.Effect.Stat;

namespace Assets.Core.Models.Effect.Views
{
    public sealed class ProlongedStunEffectView : EffectViewBase<ProlongedStateEffect, AnimationEffectViewDescription>
    {
        private readonly CharacterModel _character;
        private readonly CharacterAnimatorController _characterAnimatorController;

        // PORTED_RVA: 0x5df7724
        public ProlongedStunEffectView(AnimationEffectViewDescription description, GameManager manager, CharacterController characterController, ProlongedStateEffect effect)
            : base(description, manager, characterController, effect)
        {
            _character = (CharacterModel)Effect.Entity;
            _characterAnimatorController = CharacterController.CharacterContainer.AnimatorController;
        }

        // PORTED_RVA: 0x5df782c
        public override void Update(float deltaTime)
        {
            StunEffectState? state = Effect.StunModel.TakeUpdatedState();
            if (!state.HasValue)
            {
                return;
            }

            if (state.Value == StunEffectState.Active)
            {
                Play();
            }
            else
            {
                Stop();
            }
        }

        // PORTED_RVA: 0x5df78bc
        private void Play()
        {
            string sound = ViewDescription.Sound.GetLabel(_character, _character.Context.Arguments);
            _character.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, sound, ViewDescription.Fx);
            if (ViewDescription.UpdateWeaponView)
            {
                _characterAnimatorController.ActivateWeapon(false);
                _characterAnimatorController.ActivateTool(false);
            }
        }

        // PORTED_RVA: 0x5df7a00
        private void Stop()
        {
            if (ViewDescription.SetActionStopTrigger)
            {
                _character.CallAnimationStop();
            }
            if (ViewDescription.UpdateWeaponView)
            {
                _characterAnimatorController.SetTool(null, null, null, null);
                CharacterController.UpdateCurrentWeapon();
            }
        }

        // PORTED_RVA: 0x5df7a84
        public override void Dispose()
        {
            Stop();
        }
    }
}
