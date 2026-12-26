// PORTED_CLASS: Assets.Core.Models.Effect.Views.BleedingEffectView
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.Effect.Views
{
    public class BleedingEffectView : EffectViewBase<IEffect, BleedingEffectViewDescription>
    {
        private TickEffect _tickEffect;
        private CharacterController _characterController;

        // PORTED_RVA: 0x5df6418
        public BleedingEffectView(BleedingEffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
            _tickEffect = (TickEffect)effect;
            _characterController = characterController;
            _tickEffect.OnTick += ShowBlood;
        }

        // PORTED_RVA: 0x5df6584
        private void ShowBlood()
        {
            Vector3 position = _characterController.Model.Position;
            _characterController.CharacterContainer.BloodSfx.Play(position, _characterController.Model.Position);
        }

        // PORTED_RVA: 0x5df662c
        public override void Update(float deltaTime)
        {
        }

        // PORTED_RVA: 0x5df6630
        public override void Dispose()
        {
            _tickEffect.OnTick -= ShowBlood;
        }
    }
}
