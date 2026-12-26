// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OnBikeHideWeaponDelayLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OnBikeHideWeaponDelayLocationActionView : LocationActionView<OnBikeHideWeaponDelayLocationAction, SimpleLocationActionViewDescription>
    {
        private CharacterController _character;

        // PORTED_RVA: 0x463a9e8
        public OnBikeHideWeaponDelayLocationActionView(GameManager manager, BattleController battleController, OnBikeHideWeaponDelayLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
            _character = battleController.Characters[Action.Character];
        }

        // PORTED_RVA: 0x463ab7c
        private void OnUpdate(double obj)
        {
            _character.CharacterContainer.AnimatorController.SetBikeWeaponAimingWeight(Action.GetProgress());
        }

        // PORTED_RVA: 0x463abbc
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.SetBikeWeaponAimingWeight(0f);
            _character.CharacterContainer.AnimatorController.ResetBikeAimingMode();
            Action.OnUpdate -= OnUpdate;
        }
    }
}
