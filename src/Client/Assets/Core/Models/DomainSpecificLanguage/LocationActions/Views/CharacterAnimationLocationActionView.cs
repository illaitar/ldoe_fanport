// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterAnimationLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterAnimationLocationActionView : LocationActionView<ICharacterLocationAction, CharacterAnimationLocationActionViewDescription>
    {
        private readonly CharacterController _character;
        private readonly CharacterAnimatorController _characterAnimatorController;

        // PORTED_RVA: 0x45f3a78
        public CharacterAnimationLocationActionView(GameManager manager, BattleController battleController, ICharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
            _characterAnimatorController = _character.CharacterContainer.AnimatorController;
            action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45f3ce4
        protected override void OnInit()
        {
            base.OnInit();
            ProcessAnimation();
        }

        // PORTED_RVA: 0x45f3d34
        private void ProcessAnimation()
        {
            if (ViewDescription.RunAnimation)
            {
                Action.Character.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, ViewDescription.Sound, ViewDescription.Fx);
            }
        }

        // PORTED_RVA: 0x45f3e20
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f3e38
        protected override void OnActionComplete(ILocationAction action)
        {
            _characterAnimatorController.StopActionStance(ViewDescription.ForceStopActionStance);
        }

        // PORTED_RVA: 0x45f3e54
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnUpdate -= OnUpdate;
        }
    }
}
