// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OnBikeShowWeaponDelayLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OnBikeShowWeaponDelayLocationActionView : LocationActionView<OnBikeShowWeaponLocationAction, SimpleLocationActionViewDescription>
    {
        public CharacterController Character;

        // PORTED_RVA: 0x463aca4
        public OnBikeShowWeaponDelayLocationActionView(GameManager manager, BattleController battleController, OnBikeShowWeaponLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUpdate += OnUpdate;
            Character = battleController.Characters[Action.Character];
            Character.CharacterContainer.AnimatorController.SetBikeAimingMode();
        }

        // PORTED_RVA: 0x463aef0
        private void OnUpdate(double delta)
        {
            if (Action.Character.EnemyTarget.Item != null)
            {
                CharacterModel target = (CharacterModel)Action.Character.EnemyTarget.Item;
                Vector3 direction = (target.Position - Action.Character.Position).normalized;
                float angle = Vector3.SignedAngle(Character.CharacterContainer.Transfrom.forward, direction, Vector3.up);
                Character.CharacterContainer.AnimatorController.SetAimAngle(angle);
            }

            Character.CharacterContainer.AnimatorController.SetBikeWeaponAimingWeight(Action.GetProgress());
        }

        // PORTED_RVA: 0x463b16c
        protected override void OnActionComplete(ILocationAction action)
        {
            Character.CharacterContainer.AnimatorController.SetBikeWeaponAimingWeight(Action.GetProgress());
            Action.OnUpdate -= OnUpdate;
        }
    }
}
