// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ChangeDroneSettingsLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ChangeDroneSettingsLocationActionView : LocationActionView<SimpleLocationAction, ChangeDroneSettingsLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f351c
        public ChangeDroneSettingsLocationActionView(GameManager manager, BattleController battleController, SimpleLocationAction action)
            : base(manager, battleController, action)
        {
            CharacterModel characterModel = (CharacterModel)Action.BaseOwner;
            if (battleController.Characters.TryGetValue(characterModel, out CharacterController characterController))
            {
                if (characterController.CharacterContainer.AnimatorController.CurrentWeapon is DroneEquipmentController droneController)
                {
                    droneController.FloatingAmplitude = ViewDescription.Settings.GetVector3("amplitude");
                    droneController.FollowingRotationLerpSpeed = ViewDescription.Settings.GetFloat("following_rotation_lerp_speed", 1f);
                }
            }
        }

        // PORTED_RVA: 0x45f3748
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
