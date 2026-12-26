// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PushCharacterLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PushCharacterLocationActionView : LocationActionView<PushCharacterLocationAction, PushCharacterLocationActionViewDescription>
    {
        private CharacterController _character;
        private double _elapsedTime;
        private bool _animationStart;

        // PORTED_RVA: 0x45e7fd0
        public PushCharacterLocationActionView(GameManager manager, BattleController battleController, PushCharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[Action.Target];
            Action.OnUpdate += Update;
            if (ViewDescription.RunAnimation)
            {
                _character.CharacterContainer.AnimatorController.StopActionStance();
            }
        }

        // PORTED_RVA: 0x45e81b4
        private void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_character != null && _character.CharacterContainer.CharacterMove.enabled)
            {
                _character.CharacterContainer.Move(Action.Shift * (float)deltaTime);
                _character.Model.SetPosition(_character.CharacterContainer.Transfrom.localPosition, false, false, true);
                if (!_animationStart && _elapsedTime > 0.1f && ViewDescription.RunAnimation)
                {
                    _animationStart = true;
                    _character.Model.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, ViewDescription.Sound, ViewDescription.Fx);
                }
            }
        }

        // PORTED_RVA: 0x45e8348
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= Update;
        }
    }
}
