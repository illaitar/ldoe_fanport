// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.NewKitten.ReceivedKittenDialogController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Cats.NewKitten
{
    public class ReceivedKittenDialogController : ModalDialogController
    {
        private enum DialogKittenState
        {
            KittenState = 0,
            GrownCatState = 1
        }

        [SerializeField]
        private ReceivedKittenDialogContainer _container;

        private CatInventoryStackBase _stack;
        private CatsModel _catsModel;
        private CatsDescription _catsDescription;
        private TooltipModelView _tooltipModelView;
        private CatUiControllerBase _catUiPreview;

        // PORTED_RVA: 0x528b684
        public ReceivedKittenDialogController()
        {
        }

        // PORTED_RVA: 0x528a748
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x528a7b8
        protected override void OnShow()
        {
            base.OnShow();
            _manager.SoundManager.PlaySound("sounds_new_kitten_dialog");
            _stack = GetParam<CatInventoryStackBase>("kitten_stack");
            _catsDescription = _manager.References.CatsDescription;
            _catsModel = _manager.Player.CatsModel;
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            if (string.IsNullOrEmpty(_stack.Name))
            {
                SetRandomName();
            }

            UpdateView();
            CatsHelper.InitCatRewards(_manager, _stack.Data, _container.RewardsList, true);
            InitPreview();
            _container.ModelRenderer.StartRender(false);
            Attach();
        }

        // PORTED_RVA: 0x528b02c
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x528a764
        private void InnerDispose()
        {
            Detach();
            DisposePreview();
            _container.ModelRenderer.InterruptRender();
            foreach (CatRewardItemContainer reward in _container.RewardsList)
            {
                reward.RewardCell.Dispose();
            }
        }

        // PORTED_RVA: 0x528adc4
        private void Attach()
        {
            _container.RenameButton.onClick.AddListener(OnRenameButtonClicked);
            _container.RandomNicknameButton.onClick.AddListener(OnRandomNameButtonClicked);
            foreach (CatRewardItemContainer reward in _container.RewardsList)
            {
                reward.GuiClickController.AddOnTapAction(OnRandomRewardClicked);
            }
        }

        // PORTED_RVA: 0x528b048
        private void Detach()
        {
            _container.RenameButton.onClick.RemoveListener(OnRenameButtonClicked);
            _container.RandomNicknameButton.onClick.RemoveListener(OnRandomNameButtonClicked);
            foreach (CatRewardItemContainer reward in _container.RewardsList)
            {
                reward.GuiClickController.RemoveOnTapAction(OnRandomRewardClicked);
            }
        }

        // PORTED_RVA: 0x528ace4
        private void InitPreview()
        {
            _catUiPreview = _stack is KittenInventoryStack
                ? (CatUiControllerBase)CatViewHelper.CreateCatUiController<KittenUiController>(_manager, _stack, _container.CatPreviewRoot)
                : CatViewHelper.CreateCatUiController<CatUiController>(_manager, _stack, _container.CatPreviewRoot);
            _catUiPreview.SetSitAnimation();
        }

        // PORTED_RVA: 0x528b2b0
        private void DisposePreview()
        {
            if (_catUiPreview != null)
            {
                _catUiPreview.Dispose();
            }
        }

        // PORTED_RVA: 0x528b2c8
        private void OnRandomRewardClicked(PointerEventData eventData, bool state)
        {
            if (state)
            {
                ShowRandomRewardTooltip(eventData.position);
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x528b2fc
        private void ShowRandomRewardTooltip(Vector2 eventDataPosition)
        {
            IDictionary<string, object> paramsNode = _manager.References.ContentViews[Id].ParamsNode;
            _tooltipModelView.ShowTooltip(
                paramsNode.GetString("random_reward_tooltip_name", ""),
                paramsNode.GetString("random_reward_tooltip_description", ""),
                eventDataPosition,
                Vector3.zero);
        }

        // PORTED_RVA: 0x528a9e0
        private void UpdateView()
        {
            IDictionary<string, object> paramsNode = _manager.References.ContentViews[Id].ParamsNode;
            _container.KittenState.State = !(_stack is KittenInventoryStack)
                ? (int)DialogKittenState.GrownCatState
                : (int)DialogKittenState.KittenState;
            _container.RankState.State = _catsModel.CalculateRank(_stack.Experience);
            _container.GenderState.State = _stack.Gender;
            _container.GrownCatGenderState.State = _stack.Gender;
            _container.Nickname.text = _stack.Name;
            _container.CatExperience.text = string.Format(
                LocalizationManager.GetTermTranslation(paramsNode.GetString("experience_term", "")),
                _stack.Experience);
            _container.CatStackName.text = _stack.Name;
        }

        // PORTED_RVA: 0x528b454
        private void OnRenameButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RenameDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<RenameDialogController>("rename");
            dialog.SetName(_stack.Name);
            dialog.AddOnConfirm(OnRenamingConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x528b598
        private void OnRenamingConfirmed(string name)
        {
            _catsModel.SetName(_stack, name);
            _container.Nickname.text = name;
        }

        // PORTED_RVA: 0x528b5e8
        private void OnRandomNameButtonClicked()
        {
            SetRandomName();
        }

        // PORTED_RVA: 0x528a968
        private void SetRandomName()
        {
            string name = _catsModel.PickName(_stack.Gender);
            _container.Nickname.text = name;
            _catsModel.SetName(_stack, name);
        }

        // PORTED_RVA: 0x528b5ec
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x528b5f0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }
    }
}
