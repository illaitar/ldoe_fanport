// PORTED_CLASS: Assets.Core.Models.Effect.Views.EffectViewBase`2
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Effect.Views.ViewDescriptions;

namespace Assets.Core.Models.Effect.Views
{
    public abstract class EffectViewBase<TEffect, TViewDescription> : IEffectView where TEffect : IEffect where TViewDescription : IEffectViewDescription
    {
        protected readonly TEffect Effect;
        protected readonly TViewDescription ViewDescription;
        protected readonly GameManager Manager;
        protected readonly CharacterController CharacterController;

        // PORTED_RVA: 0x85f1948
        public virtual bool CanBeRemovedRightNow => true;

        // PORTED_RVA: 0x85f1950
        protected EffectViewBase(TViewDescription description, GameManager manager, CharacterController characterController, TEffect effect)
        {
            CharacterController = characterController;
            ViewDescription = description;
            Manager = manager;
            Effect = effect;
        }

        // PORTED_RVA: 0x85f19c4
        public IEffect GetEffect()
        {
            return Effect;
        }

        public abstract void Update(float deltaTime);

        public abstract void Dispose();
    }
}
