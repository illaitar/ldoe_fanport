// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesMainUi
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesMainUi : UiController
    {
        [SerializeField]
        private MercenariesUiContainer _container;
        private GameManager _manager;
        private MercenariesMainUiDescription _description;
        private PriorityButtonViewModelController _attackButtonViewModelController;
        private BattlerTimerController _timerController;

        // PORTED_RVA: 0x4cf822c
        public override void Init(GameManager manager, BattleController battleController)
        {
            if (IsInitialized)
            {
                return;
            }

            _manager = manager;
            IsInitialized = true;

            _description = new MercenariesMainUiDescription(string.Empty, _manager.References.ContentViews["mercenaries_main_ui"].ParamsNode);
            _container.SettingsController.Init(_manager, null);
            _container.MercenariesButtonsCollectionController.Init(_manager, battleController, _manager.Player.NewMercenaries.GetMercenariesInCar());
            _container.BackHomeButtonController.Init(_manager, _description);
            _container.MercenariesProgressController.Init(_manager, _description.MercenariesProgressPanelDescription);
            _container.SkipButton.Init(_manager, _description.SkipReward);

            PriorityButtonViewModel attackButton = _manager.ModelView.UiButtonsModelView.GetButton<PriorityButtonViewModel>(_container.BattlerAttackController.KeyId);
            _attackButtonViewModelController = new PriorityButtonViewModelController(
                attackButton,
                _container.BattlerAttackController.Container,
                battleController.BattleContext,
                battleController,
                battleController.Character);
            _container.BattlerAttackController.Init(_manager, attackButton);

            _timerController = new BattlerTimerController(_container.BattlerTimerContainer, manager, _description.TimerDescription);
            _timerController.Activate();

            AddUiItem("skip_button", _container.SkipButton);
        }

        // PORTED_RVA: 0x4cf8b94
        public override void CallUpdate()
        {
        }

        // PORTED_RVA: 0x4cf8b98
        public override void SetActiveState(bool state)
        {
            _container.RootGo.SetSafeActive(state);
        }

        // PORTED_RVA: 0x4cf8bb8
        public override void SetAlpha(float alpha)
        {
            _container.MainUiCanvasGroup.alpha = alpha;
        }

        // PORTED_RVA: 0x4cf8bdc
        public override void AnimateShow(float time)
        {
            _container.MainUiCanvasGroup.blocksRaycasts = false;
            _container.RootAnimation.Duration = time;
            _container.RootAnimation.AddOnFinish(delegate
            {
                _container.MainUiCanvasGroup.blocksRaycasts = true;
            });
            _container.RootAnimation.Play();
        }

        // PORTED_RVA: 0x4cf8cbc
        public override void AnimateShow(float time, float delay)
        {
            _container.RootAnimation.Delay = delay;
            AnimateShow(time);
        }

        // PORTED_RVA: 0x4cf8ce8
        public override void AnimateHide(float time)
        {
            _container.MainUiCanvasGroup.blocksRaycasts = false;
            _container.RootAnimation.Duration = time;
            _container.RootAnimation.PlayInvert();
        }

        // PORTED_RVA: 0x4cf8d44
        public override void AnimateHide(float time, float delay)
        {
            _container.RootAnimation.Delay = delay;
            AnimateHide(time);
        }

        // PORTED_RVA: 0x4cf8d70
        public override void OnPlayerDead()
        {
        }

        // PORTED_RVA: 0x4cf8d74
        public override void Dispose()
        {
            if (!IsInitialized)
            {
                return;
            }

            IsInitialized = false;
            _container.SettingsController.Dispose();
            _container.MercenariesButtonsCollectionController.Dispose();
            _container.BackHomeButtonController.Dispose();
            _container.MercenariesProgressController.Dispose();
            _container.SkipButton.Dispose();
            _attackButtonViewModelController.Dispose();
            _container.BattlerAttackController.Dispose();
            _timerController.Deactivate();
        }

        // PORTED_RVA: 0x4cf8e94
        public MercenariesMainUi()
        {
        }
    }
}
