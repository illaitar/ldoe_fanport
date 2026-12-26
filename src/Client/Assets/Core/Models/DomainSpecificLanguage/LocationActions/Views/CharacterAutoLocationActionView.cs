// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterAutoLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterAutoLocationActionView : LocationActionView<CharacterAutoLocationAction, CharacterAutoLocationActionViewDescription>
    {
        private CharacterModel _characterModel;
        private CharacterController _characterController;
        private const string NotEnoughSpaceString = "ui_notify_inventory_is_full";
        private const string NotEnoughToolString = "ui_notify_need_to_craft_tool";
        private const string NotEnoughResourceString = "ui_notify_no_resources";
        private const string YoungPlantUseNotification = "young_plant_use_notification";

        // PORTED_RVA: 0x45f3f68
        public CharacterAutoLocationActionView(GameManager manager, BattleController battleController, CharacterAutoLocationAction action)
            : base(manager, battleController, action)
        {
            _characterModel = action.CharacterModel;
            battleController.Characters.TryGetValue(_characterModel, out _characterController);
            if (_characterController == null)
            {
                return;
            }

            BattleController.BattleUiModelView.UiSelection.Selected += OnUiSelectionChanged;
            _characterController.UseTargetChecker.SetActiveVisual(false);
            _characterController.UseTargetChecker.Update();
            Action.OnQuietUseTargetSelected += OnQuietUseTargetSelect;
            Action.OnResourceUnavailable += OnResourceUnavailable;
            Action.OnVisibleTargetSelected += OnShowTarget;
            Action.OnReasonerFailed += OnReasonerFailed;
        }

        // PORTED_RVA: 0x45f432c
        private void OnReasonerFailed(Reasoner reasoner)
        {
            if (reasoner == null || !reasoner.HasReasons)
            {
                return;
            }

            string reason = reasoner.GetPriorityReason();
            BattleController.BattleUiController.FollowNotify(new Notify
            {
                Text = LocalizationManager.GetTermTranslation(reason),
                HudType = NotifyHudType.Bad,
                IconColor = Color.white
            }, true);
        }

        // PORTED_RVA: 0x45f4410
        private void OnShowTarget(IGatheredObject model)
        {
            if (BattleController.LocationController.ObjectsCollection.TryGetViewController(model, out ILocationObjectViewController controller) &&
                controller is IUseTargetController useTargetController)
            {
                BattleController.UseTargetController.Show(useTargetController, Vector3.one * useTargetController.Radius);
            }
        }

        // PORTED_RVA: 0x45f4590
        private void OnResourceUnavailable(byte state)
        {
            string key = string.Empty;
            switch (state)
            {
                case 1:
                    key = LocalizationManager.GetTermTranslation(NotEnoughResourceString);
                    break;
                case 2:
                    key = LocalizationManager.GetTermTranslation(NotEnoughToolString);
                    break;
                case 3:
                    key = LocalizationManager.GetTermTranslation(NotEnoughSpaceString);
                    break;
                case 4:
                    key = LocalizationManager.GetTermTranslation(YoungPlantUseNotification);
                    break;
            }

            BattleController.BattleUiController.FollowNotify(new Notify
            {
                Text = key,
                HudType = NotifyHudType.Bad,
                IconColor = Color.white
            }, true);
        }

        // PORTED_RVA: 0x45f4720
        private void OnQuietUseTargetSelect()
        {
            BattleController.UseTargetController.Hide();
        }

        // PORTED_RVA: 0x45f4744
        private void OnUiSelectionChanged(Selection<UiState> self, UiState olditem, UiState newitem)
        {
            _characterModel.States.Activate("default");
        }

        // PORTED_RVA: 0x45f480c
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f4810
        protected override void OnDispose()
        {
            if (_characterController == null)
            {
                return;
            }

            Action.OnQuietUseTargetSelected -= OnQuietUseTargetSelect;
            Action.OnResourceUnavailable -= OnResourceUnavailable;
            Action.OnVisibleTargetSelected -= OnShowTarget;
            Action.OnReasonerFailed -= OnReasonerFailed;
            BattleController.BattleUiModelView.UiSelection.Selected -= OnUiSelectionChanged;
            BattleController.UseTargetController.StopFollow();
            _characterController.UseTargetChecker.SetActiveVisual(true);
            _characterController.UseTargetChecker.Update();
        }
    }
}
