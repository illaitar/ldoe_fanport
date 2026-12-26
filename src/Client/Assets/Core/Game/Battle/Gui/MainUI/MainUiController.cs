// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MainUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.Battle.Gui.MainUI.NotificationPanel;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Battle.Utils;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.QuestsNew.View;
using Assets.Core.Models.Sync.Notifications;
using Assets.Core.Sync.Controllers.SideNotifications;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Gui.MainUI
{
    public class MainUiController : UiController
    {
        public MainUiContainer Container;
        private GameManager _manager;
        private BattleController _battleController;
        private CharacterController _character;
        private CharacterModel _useTarget;
        private CharacterModel _attackTarget;
        private CharacterModel _modelTarget;
        private ButtonViewModelController _autoUseButtonViewModelController;
        private ButtonViewModelController _sneakButtonViewModelController;
        private PriorityButtonViewModelController _useButtonViewModelController;
        private PriorityButtonViewModelController _attackButtonViewModelController;
        private ButtonViewModelController _weaponPerkButtonViewModelController;
        private ButtonViewModelController _quickButtonViewModelController;
        private ButtonViewModelController _secondQuickButtonViewModelController;
        private ButtonViewModelController _skillButtonViewModelController;
        private ButtonViewModelController _builderButtonViewModelController;
        private CurrenciesUiController _currenciesUiController;
        private ButtonViewModelController _switchBaseButtonViewModelController;
        private SingleDpadProducer _singleDpadProducer;
        private NotificationPanelController _notificationPanelController;
        private SideNotificationsController _notificationsController;
        private CoopJoinPartyButtonController _joinPartyButtonController;
        private CalendarEventsButtonsController _calendarPriorityEventsButtonsController;
        private CompanionCommandFeedback _companionCommandFeedback;

        // PORTED_RVA: 0x4cc8144
        public override void Init(GameManager manager, BattleController battleController)
        {
            if (IsInitialized)
            {
                return;
            }

            _manager = manager;
            _battleController = battleController;

            ButtonViewModel autoUseVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.AutoUseContoller.KeyId);
            ButtonViewModel sneakVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SneakController.KeyId);
            PriorityButtonViewModel useVm = _manager.ModelView.UiButtonsModelView.GetButton<PriorityButtonViewModel>(Container.UseController.KeyId);
            PriorityButtonViewModel attackVm = _manager.ModelView.UiButtonsModelView.GetButton<PriorityButtonViewModel>(Container.AttackController.KeyId);
            ButtonViewModel weaponPerkVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.WeaponPerkController.KeyId);
            ButtonViewModel quickVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.QuickButtonController.KeyId);
            ButtonViewModel secondQuickVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SecondQuickButtonController.KeyId);
            ButtonViewModel skillVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SkillButtonController.KeyId);
            ButtonViewModel builderVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.BuilderButtonContoller.KeyId);
            ButtonViewModel switchBaseVm = _manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SwitchBaseButtonController.KeyId);

            _singleDpadProducer = new SingleDpadProducer(_manager, _battleController);

            _autoUseButtonViewModelController = new ButtonViewModelController(autoUseVm, Container.AutoUseContoller.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _sneakButtonViewModelController = new ButtonViewModelController(sneakVm, Container.SneakController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _useButtonViewModelController = new PriorityButtonViewModelController(useVm, Container.UseController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _attackButtonViewModelController = new PriorityButtonViewModelController(attackVm, Container.AttackController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _weaponPerkButtonViewModelController = new ButtonViewModelController(weaponPerkVm, Container.WeaponPerkController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _quickButtonViewModelController = new ButtonViewModelController(quickVm, Container.QuickButtonController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _secondQuickButtonViewModelController = new ButtonViewModelController(secondQuickVm, Container.SecondQuickButtonController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _skillButtonViewModelController = new ButtonViewModelController(skillVm, Container.SkillButtonController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _builderButtonViewModelController = new ButtonViewModelController(builderVm, Container.BuilderButtonContoller.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);
            _switchBaseButtonViewModelController = new ButtonViewModelController(switchBaseVm, Container.SwitchBaseButtonController.Container, battleController.BattleContext, _battleController, battleController.BattleContext.Player.Character);

            _notificationPanelController = new NotificationPanelController(Container.NotificationPanelState, _manager.EntityContext);

            Container.AutoUseContoller.Init(_manager, autoUseVm);
            Container.SneakController.Init(_manager, sneakVm);
            Container.UseController.Init(_manager, useVm);
            Container.AttackController.Init(_manager, attackVm);
            Container.WeaponPerkController.Init(_manager, weaponPerkVm);
            _manager.ModelView.TransportModeModelView.OnModeChange += OnTransportModeChanged;
            Container.RidingModeUseButtonController.Init(_manager, useVm);
            Container.BuilderButtonContoller.Init(_manager, builderVm);
            Container.HealthController.Init(_manager);
            Container.HealthController.AttachCharacter(_manager.Player.Character);
            Container.EnemyHealthController.Init(_manager);
            Container.ExperienceController.Init(_manager, _battleController.BattleUiController);
            Container.SettingsController?.Init(_manager, null);
            Container.ChallengesButtonController.Init(_manager);
            Container.SocialButtonController.Init(_manager, null);
            Container.TournamentButtonController.Init(_manager, null);
            Container.MinimapController.Init(_manager, _battleController, _manager.Player.Character);
            Container.InventoryButtonContoller.Init(_manager, null);
            Container.CraftButtonContoller.Init(_manager, null);
            Container.StoreButtonController.Init(_manager, null);
            Container.SeasonButtonController.Init(_manager, null);
            Container.CalendarButtonController.Init(_manager, null);
            Container.DurabilityController.Init(_manager, _battleController.CharacterModelView);
            Container.QuickButtonController.Init(_manager, quickVm);
            Container.SecondQuickButtonController.Init(_manager, secondQuickVm);
            Container.QuestScoreController.Init(_manager);
            Container.QuestsListViewController.Init(_manager, QuestsListContext.Battle);
            Container.SkillButtonController.Init(_manager, skillVm);
            Container.RobodogModeButtonController?.Init(_manager, null);
            Container.CompanionModeButtonController?.Init(_manager, null);
            Container.CompanionRidingModeButtonController?.Init(_manager, null);
            Container.CompanionAbilityButtonController?.Init(_manager, null);
            Container.CompanionUseButtonController?.Init(_manager, null);
            Container.CompanionUseButtonController?.Cover(((UseContainer)Container.UseController.Container).IconSprite);
            Container.CompanionUseButtonController?.ShowHintsOn(Container.CompanionModeButtonController);
            _companionCommandFeedback = new CompanionCommandFeedback(_manager, new CompanionCommandButtonController[]
            {
                Container.CompanionAbilityButtonController,
                Container.CompanionUseButtonController
            });
            _companionCommandFeedback.Activate();
            Container.EventButtonController.Init(_manager, null);
            ABTestUtility.CheckABTest(_manager, "inbox_button_ab_test", () =>
            {
                Container.InboxButton.gameObject.SetSafeActive(true);
                Container.InboxButton.Init(_manager, null);
            }, () =>
            {
                Container.InboxButton.gameObject.SetSafeActive(false);
            });
            ABTestUtility.CheckABTest(_manager, "grow_fund_button_ab_test", () =>
            {
                Container.GrowFundButtonController.Init(_manager, null);
                Container.DangerLevelButtonController.transform.SetParent(Container.DungerLevelContainer, false);
                Container.DangerLevelButtonController.transform.SetAsFirstSibling();
            });
            Container.TrophyRoadButton.Init(_manager, null);
            Container.EndGameShopButton.Init(_manager, null);
            Container.SwitchBaseButtonController.Init(_manager, switchBaseVm);
            Container.DailyLoginButton.Init(_manager, null);
            Container.RfmButton.Init(_manager, null);
            Container.BestiaryButton.Init(_manager, null);
            Container.SubscriptionsButton.Init(_manager, null);
            _notificationPanelController.Activate();
            Container.DangerLevelButtonController.Init(_manager);
            Container.LevelUpButtonController.Init(_manager);
            if (_manager.References.LocationsView[_battleController.Location.Description.Id].UseDangerLevelBar)
            {
                Container.DangerLevelBarController.Init(_manager, _battleController);
            }

            Container.BikeStatusController.Init(_manager);
            _character = _battleController.Characters[_battleController.Character];
            _character.EnemyTargetChecker.OnVisionChange += OnVisionChange;
            _character.UseTargetChecker.OnVisionChange += OnUseVisionChange;
            _character.Target.Selected += TargetOnSelected;
            Container.BuilderEventPointsController.Init(_manager);
            Container.EventTimerController.Init(_manager, _battleController.Location);
            _currenciesUiController = new CurrenciesUiController(_manager, Container.CurrenciesUiContainer);
            _currenciesUiController.Activate();
            Container.DpadController.Init(_manager, _singleDpadProducer);
            Container.TransportControlButtonsController.Init(manager, battleController, _singleDpadProducer);
            Transform characterTransform = _battleController.Characters[_manager.Player.Character].CachedTransform;
            Container.MiniMapRenderer.Init(_manager, characterTransform, _battleController.Location.Description, _battleController.LocationController.LocationContainer.LocationTransform, true);
            Container.MiniMapRenderer.SetupRenderer(Container.RadarRenderer);
            AddUiItem("dpad", Container.DpadController);
            AddUiItem("mini_map_renderer", Container.MiniMapRenderer);
            AddUiItem("mini_map_controller", Container.MinimapController);
            AddUiItem("transport_buttons_controller", Container.TransportControlButtonsController);
            AddUiItem("builder_button_controller", Container.BuilderButtonContoller);
            SetActiveState(true);
            _notificationsController = new SideNotificationsController(_manager, _manager.Player.SideNotifications, _manager.Player.Settings.NotificationsSettings, Container.NotificationView, "notify_in_single", _manager.SoundManager, _manager.ViewDescriptions.NotificationSettings, global::Assets.Core.Models.Sync.Notifications.Space.Single);
            _notificationsController.Activate();
            _joinPartyButtonController = new CoopJoinPartyButtonController(_manager, Container.CoopPartyJoinButtonContainer);
            _joinPartyButtonController.Activate();
            _calendarPriorityEventsButtonsController = new CalendarEventsButtonsController(_manager, Container.CalendarEventsContainer, "");
            _calendarPriorityEventsButtonsController.Activate();
            ReviveIcon = Container.HealthController.Container.RevivalMark;
            IsInitialized = true;
            InitDividers();
            Container.BuffDescriptionsController.Init(_manager);
            Container.BuffsStatusController.Init(_manager, Container.BuffDescriptionsController);
        }

        // PORTED_RVA: 0x4cc9b04
        public override void SetActiveState(bool state)
        {
            if (!state)
            {
                UnpressActionButtons();
            }

            Container.RootGo.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4cc9bcc
        public override void AnimateShow(float time)
        {
            SetActiveState(true);
            Container.MainUiCanvasGroup.blocksRaycasts = false;
            Container.RootAnimation.Stop();
            Container.RootAnimation.ClearCallbacks();
            Container.RootAnimation.Duration = time;
            Container.RootAnimation.AddOnFinish(tweenAnimation => Container.MainUiCanvasGroup.blocksRaycasts = true);
            Container.RootAnimation.Play();
        }

        // PORTED_RVA: 0x4cc9cf0
        public override void AnimateShow(float time, float delay)
        {
            Container.RootAnimation.Delay = delay;
            AnimateShow(time);
        }

        // PORTED_RVA: 0x4cc9d1c
        public override void AnimateHide(float time)
        {
            Container.MainUiCanvasGroup.blocksRaycasts = false;
            Container.RootAnimation.Stop();
            Container.RootAnimation.ClearCallbacks();
            Container.RootAnimation.Duration = time;
            Container.RootAnimation.PlayInvert();
            Container.RootAnimation.AddOnFinish(OnHide);
        }

        // PORTED_RVA: 0x4cc9ae4
        private void InitDividers()
        {
            AttachDividers();
            CheckDividerEnabled();
            CheckEventsDividerVisibility();
        }

        // PORTED_RVA: 0x4cca210
        private void UIButtonOnEnableChangeEvent(object sender, bool state)
        {
            CheckDividerEnabled();
        }

        // PORTED_RVA: 0x4cca214
        private void UIEventsButtonOnVisibleChangeEvent(object sender, bool state)
        {
            CheckEventsDividerVisibility();
        }

        // PORTED_RVA: 0x4cc9f90
        private void CheckDividerEnabled()
        {
            bool anyEnabled = Container.ButtonsToListen.Any(uiButtonControllerBase => uiButtonControllerBase.IsEnable);
            Container.VisibilityStateGroup.State = anyEnabled ? 1 : 0;
        }

        // PORTED_RVA: 0x4cca0c4
        private void CheckEventsDividerVisibility()
        {
            bool anyVisible = Container.EventsButtonsToListen.Any(uiButtonControllerBase => uiButtonControllerBase.IsVisible);
            Container.EventsSeparatorVisibilityStateGroup.State = anyVisible ? 1 : 0;
            Container.EventsParentGo.SetSafeActive(anyVisible);
        }

        // PORTED_RVA: 0x4cc9e28
        private void AttachDividers()
        {
            foreach (UiButtonControllerBase button in Container.ButtonsToListen)
            {
                button.OnEnableChangeEvent += UIButtonOnEnableChangeEvent;
            }

            foreach (UiButtonControllerBase button in Container.EventsButtonsToListen)
            {
                button.OnVisibleChangeEvent += UIEventsButtonOnVisibleChangeEvent;
            }
        }

        // PORTED_RVA: 0x4cca218
        private void DetachDividers()
        {
            foreach (UiButtonControllerBase button in Container.ButtonsToListen)
            {
                button.OnEnableChangeEvent -= UIButtonOnEnableChangeEvent;
            }

            foreach (UiButtonControllerBase button in Container.EventsButtonsToListen)
            {
                button.OnVisibleChangeEvent -= UIEventsButtonOnVisibleChangeEvent;
            }
        }

        // PORTED_RVA: 0x4cca380
        private void OnHide(TweenAnimation animation)
        {
            Container.RootAnimation.ClearCallbacks();
            SetActiveState(false);
        }

        // PORTED_RVA: 0x4cca3bc
        public override void AnimateHide(float time, float delay)
        {
            Container.RootAnimation.Delay = delay;
            AnimateHide(time);
        }

        // PORTED_RVA: 0x4cca3e8
        public override void CallUpdate()
        {
            Container.MinimapController.CallUpdate();
            Container.DpadController.CallUpdate();
        }

        // PORTED_RVA: 0x4cca428
        public override void SetAlpha(float alpha)
        {
            Container.MainUiCanvasGroup.alpha = alpha;
            CanvasGroup dpadCanvasGroup = Container.DpadController.DpadContainer.DpadObject.GetComponent<CanvasGroup>();
            if (dpadCanvasGroup == null)
            {
                dpadCanvasGroup = Container.DpadController.DpadContainer.DpadObject.AddComponent<CanvasGroup>();
            }

            dpadCanvasGroup.alpha = alpha;
        }

        // PORTED_RVA: 0x4cc9b44
        private void UnpressActionButtons()
        {
            Container.AutoUseContoller.UnPress();
            Container.UseController.UnPress();
            Container.AttackController.UnPress();
            Container.SneakController.UnPress();
            Container.WeaponPerkController.UnPress();
        }

        // PORTED_RVA: 0x4cca54c
        private void OnTransportModeChanged(bool oldMode, bool newMode)
        {
            if (newMode)
            {
                SetTransportMode();
            }
            else
            {
                SetNormalMode();
            }
        }

        // PORTED_RVA: 0x4cca558
        public void SetTransportMode()
        {
            _manager.Context.InputModel.StateMachine.SetState(InputState.Transport);
            Container.NormalModeRootGo.SetSafeActive(false);
            Container.RidingModeRootGo.SetSafeActive(true);
            Container.TransportControlButtonsController.Show(_battleController.BattleContext.Player.Character.Transport?.TransportType);
            UnpressActionButtons();
        }

        // PORTED_RVA: 0x4cca620
        public void SetNormalMode()
        {
            _manager.Context.InputModel.StateMachine.SetPreviousState();
            Container.NormalModeRootGo.SetSafeActive(true);
            Container.RidingModeRootGo.SetSafeActive(false);
            Container.TransportControlButtonsController.Hide();
            UnpressActionButtons();
        }

        // PORTED_RVA: 0x4cca6a8
        private void OnUseVisionChange(IUseTargetController useTargetController)
        {
            UseMarckController useMarckController = useTargetController as UseMarckController;
            _useTarget = useMarckController != null && !useMarckController.CharacterModel.IsDead ? useMarckController.CharacterModel : null;
            UpdateEnemyHealth();
        }

        // PORTED_RVA: 0x4cca7fc
        private void OnVisionChange(IEnemyTargetController enemyTargetController)
        {
            _attackTarget = enemyTargetController != null ? (CharacterModel)enemyTargetController.LocationObject : null;
            UpdateEnemyHealth();
        }

        // PORTED_RVA: 0x4cca90c
        private void TargetOnSelected(Selection<CharacterController> self, CharacterController oldItem, CharacterController newItem)
        {
            _modelTarget = newItem != null ? newItem.Model : null;
            UpdateEnemyHealth();
        }

        // PORTED_RVA: 0x4cca7a4
        private void UpdateEnemyHealth()
        {
            CharacterModel target = _modelTarget ?? _attackTarget ?? _useTarget;
            if (target != null)
            {
                Container.EnemyHealthController.AttachCharacter(target);
            }
            else
            {
                Container.EnemyHealthController.DetachCharacter();
            }
        }

        // PORTED_RVA: 0x4cca9a0
        public override void OnPlayerDead()
        {
            Container.MiniMapRenderer.RadarRenderer.enabled = false;
        }

        // PORTED_RVA: 0x4cca9d0
        public override void Dispose()
        {
            if (!IsInitialized)
            {
                return;
            }

            DisposeLongLivedSubscriptions();
            IsInitialized = false;
            Container.BuffsStatusController.Dispose();
            Container.BuffDescriptionsController.Dispose();
            _character.EnemyTargetChecker.OnVisionChange -= OnVisionChange;
            _character.UseTargetChecker.OnVisionChange -= OnUseVisionChange;
            _character.Target.Selected -= TargetOnSelected;
            _manager.ModelView.TransportModeModelView.OnModeChange -= OnTransportModeChanged;
            Container.RootAnimation.Stop();
            Container.RootAnimation.ClearCallbacks();
            _notificationsController?.Deactivate();
            _useButtonViewModelController.Dispose();
            _sneakButtonViewModelController.Dispose();
            _autoUseButtonViewModelController.Dispose();
            _attackButtonViewModelController.Dispose();
            _weaponPerkButtonViewModelController.Dispose();
            _quickButtonViewModelController.Dispose();
            _secondQuickButtonViewModelController.Dispose();
            _skillButtonViewModelController.Dispose();
            _builderButtonViewModelController.Dispose();
            _switchBaseButtonViewModelController.Dispose();
            _notificationPanelController.Deactivate();
            _joinPartyButtonController.Deactivate();
            _calendarPriorityEventsButtonsController.Deactivate();
            Container.UseController.Dispose();
            Container.SneakController.Dispose();
            Container.AttackController.Dispose();
            Container.WeaponPerkController.Dispose();
            Container.AutoUseContoller.Dispose();
            Container.BuilderButtonContoller.Dispose();
            Container.HealthController.Dispose();
            Container.EnemyHealthController.Dispose();
            Container.ExperienceController.Dispose();
            Container.SettingsController?.Dispose();
            Container.ChallengesButtonController.Dispose();
            Container.SocialButtonController.Dispose();
            Container.TournamentButtonController.Dispose();
            Container.MinimapController.Dispose();
            Container.InventoryButtonContoller.Dispose();
            Container.CraftButtonContoller.Dispose();
            Container.StoreButtonController.Dispose();
            Container.SeasonButtonController.Dispose();
            Container.CalendarButtonController.Dispose();
            Container.DurabilityController.Dispose();
            Container.QuickButtonController.Dispose();
            Container.SecondQuickButtonController.Dispose();
            Container.QuestScoreController.Dispose();
            Container.DangerLevelButtonController.Dispose();
            Container.SkillButtonController.Dispose();
            Container.RobodogModeButtonController?.Dispose();
            _companionCommandFeedback?.Deactivate();
            Container.CompanionModeButtonController?.Dispose();
            Container.CompanionRidingModeButtonController?.Dispose();
            Container.CompanionAbilityButtonController?.Dispose();
            Container.CompanionUseButtonController?.Dispose();
            Container.EventButtonController.Dispose();
            ABTestUtility.CheckABTest(_manager, "grow_fund_button_ab_test", () =>
            {
                Container.GrowFundButtonController.Dispose();
            });
            Container.EndGameShopButton.Dispose();
            Container.SwitchBaseButtonController.Dispose();
            Container.MiniMapRenderer.Dispose();
            Container.LevelUpButtonController.Dispose();
            Container.DailyLoginButton.Dispose();
            Container.BestiaryButton.Dispose();
            Container.RfmButton.Dispose();
            Container.SubscriptionsButton.Dispose();
            Container.RidingModeUseButtonController.Dispose();
            if (_manager.References.LocationsView[_battleController.Location.Description.Id].UseDangerLevelBar)
            {
                Container.DangerLevelBarController.Dispose();
            }

            Container.BikeStatusController.Dispose();
            Container.TransportControlButtonsController.Dispose();
            Container.BuilderEventPointsController.Dispose();
            Container.EventTimerController.Dispose();
            Container.QuestsListViewController.Dispose();
            Container.DpadController.Dispose();
            Container.TransportControlButtonsController.Dispose();
            _currenciesUiController?.Deactivate();
            _currenciesUiController = null;
            SetActiveState(false);
            DetachDividers();
            base.Dispose();
        }

        // PORTED_RVA: 0x4ccb458
        public void DisposeLongLivedSubscriptions()
        {
            Container.InboxButton.DetachLongLivedSubscriptions();
            Container.TrophyRoadButton.DetachLongLivedSubscriptions();
            Container.InboxButton.Dispose();
            Container.TrophyRoadButton.Dispose();
        }

        // PORTED_RVA: 0x4ccb4d0
        public MainUiController()
        {
        }
    }
}
