// PORTED_CLASS: Assets.Core.Models.Effect.Views.CompositeEffectView
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;

namespace Assets.Core.Models.Effect.Views
{
    public sealed class CompositeEffectView : EffectViewBase<IEffect, CompositeEffectViewDescription>
    {
        private readonly IList<IEffectView> _effects;

        // PORTED_RVA: 0x5df69e8
        public CompositeEffectView(CompositeEffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
            _effects = new List<IEffectView>(description.Effects.Count);
            foreach (IEffectViewDescription effectViewDescription in description.Effects)
            {
                IEffectView view = FactoryManager.Factory.Build<IEffectView>(effectViewDescription.Type, effectViewDescription, manager, characterController, effect);
                _effects.Add(view);
            }
        }

        // PORTED_RVA: 0x5df7070
        public override void Update(float deltaTime)
        {
            foreach (IEffectView effect in _effects)
            {
                effect.Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x5df7394
        public override void Dispose()
        {
            foreach (IEffectView effect in _effects)
            {
                effect.Dispose();
            }
            _effects.Clear();
        }
    }
}
