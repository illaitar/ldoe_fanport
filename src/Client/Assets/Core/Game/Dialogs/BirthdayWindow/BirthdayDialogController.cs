// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Globalization;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogController : ModalDialogController
    {
        [SerializeField]
        private BirthdayDialogContainer _container;
        private BirthdayDialogDescription _description;
        private BirthdayDialogUpgradeWindowController _gradeDialog;
        private BirthdayDialogModelController _modelController;
        private IResource _buyResource;
        private PlayerStorageModel _storageModel;
        private readonly BirthdayDialogModelView _modelView = new BirthdayDialogModelView();
        private bool _inShuffle;

        // PORTED_RVA: 0x529aea4
        protected override bool IsInstantShow => true;

        // PORTED_RVA: 0x529aeac
        protected override void OnInit()
        {
            string contentId = GetParam("content_id", "default_birthday_window");
            _storageModel = _manager.Player.PlayerStorages.GetModel(contentId);
            _description = new BirthdayDialogDescription(contentId, _manager.References.ContentViews[contentId].ParamsNode);
            _gradeDialog = new BirthdayDialogUpgradeWindowController(_manager, _modelView, _description.SkinsUpgradeWindowDescription, _container.UpgradeContainer);
            _modelController = new BirthdayDialogModelController(_manager, _storageModel, _description, _modelView, _container);
            _buyResource = _manager.Player.Resources[_description.BuyResourceId];
        }

        // PORTED_RVA: 0x529c8fc
        protected override void OnShow()
        {
            _container.Root.SetSafeActive(true);
            double resetTs = _description.ResetTSAmount.Generate(_manager.Player);
            if (resetTs - _manager.TsNow.Now <= 0.0)
            {
                ResetTimer();
                _modelController.RefreshModels();
            }

            _gradeDialog.Activate();
            _modelController.Activate();
            DrawStaticView();
            UpdateButtons();
            UpdateTimer();
            Attach();
        }

        // PORTED_RVA: 0x529cac8
        private void ResetTimer()
        {
            _inShuffle = false;
            _description.ResetTsReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _modelView.CallResetTimer();
            UpdateButtons();
        }

        // PORTED_RVA: 0x529e364
        private void OnBuyResourceButtonClick()
        {
            PlayClickSound();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView
                .GetDialog<ShopDialogController>("shop")
                .OpenShopPackDialog(_description.BuyResourcePackViewId);
        }

        // PORTED_RVA: 0x529ddd0
        private void UpdateTimer()
        {
            double resetTs = _description.ResetTSAmount.Generate(_manager.Player);
            _container.Timer.text = TextHelper.ParsTimeWithoutSeconds(Math.Max(0.0, resetTs + 1.0 - _manager.TsNow.Now));
        }

        // PORTED_RVA: 0x529e42c
        private void OnRerollButtonClick()
        {
            PlayClickSound();
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("audio_sounds_ui_fortune_update");
            }
            _description.RerollPanelReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _modelView.CallRerollButtonClicked();
            _container.RerollButton.interactable = false;
            _container.OpenButton.interactable = false;
        }

        // PORTED_RVA: 0x529e61c
        private void OnOpenButtonClick()
        {
            PlayClickSound();
            PlayCardShuffleSound();
            _inShuffle = true;
            _modelView.CallOpenButtonClicked();
            _container.OpenButton.interactable = false;
            _container.RerollButton.interactable = false;
        }

        // PORTED_RVA: 0x529e69c
        private void PlayCardShuffleSound()
        {
            if (_modelController.CheckLastClosedCard())
            {
                return;
            }
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("audio_sounds_ui_fortune_open");
            }
        }

        // PORTED_RVA: 0x529e98c
        private void OnBuyResourceChanged(IResource resource, double oldValue, double newValue)
        {
            _container.BuyResourceAmount.text = newValue.ToString(CultureInfo.InvariantCulture);
            UpdateButtons();
        }

        // PORTED_RVA: 0x529d9d4
        private void UpdateButtons()
        {
            if (_inShuffle)
            {
                return;
            }

            _container.OpenButton.interactable = _description.OpenPanelRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.RerollButton.interactable = _description.RerollPanelRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.OpenButtonCost.text = string.Format("{0}", _description.OpenPanelAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            _container.RerollButtonCost.text = string.Format("{0}", _description.RerollPanelAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x529d774
        private void DrawStaticView()
        {
            _container.BuyResourceAmount.text = _buyResource.GetAmount().ToString(CultureInfo.InvariantCulture);
            _container.DescriptionText.SetTerm(_description.DescriptionTerm);
            _container.NameText.SetTerm(_description.NameTerm);
            string spriteId = _manager.References.ResourceViewDescriptions[_description.BuyResourceId].Icon;
            _container.RerollButtonResourceImage.sprite = _manager.LoadManager.GetSprite(spriteId);
            _container.OpenButtonResourceImage.sprite = _manager.LoadManager.GetSprite(spriteId);
            _container.BuyResourceImage.sprite = _manager.LoadManager.GetSprite(spriteId);
        }

        // PORTED_RVA: 0x529ea24
        private void OnSecondsRateTick()
        {
            double resetTs = _description.ResetTSAmount.Generate(_manager.Player);
            if (resetTs - _manager.TsNow.Now <= 0.0)
            {
                ResetTimer();
            }
            UpdateTimer();
        }

        // PORTED_RVA: 0x529eb94
        private void OnShuffleAnimationEnded()
        {
            _inShuffle = false;
            UpdateButtons();
        }

        // PORTED_RVA: 0x529eb9c
        private void OnItemsReset()
        {
            _inShuffle = false;
            UpdateButtons();
        }

        // PORTED_RVA: 0x529eba4
        private void OnRerollAnimationEnded()
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x529eba8
        private void OnSkinDialogHidden()
        {
            Hide();
        }

        // PORTED_RVA: 0x529ebb0
        protected override void OnHide()
        {
            IsFastClose = true;
            InnerDispose();
        }

        // PORTED_RVA: 0x529ebbc
        private void InnerDispose()
        {
            Detach();
            _inShuffle = false;
            _gradeDialog.Deactivate();
            _modelController.Deactivate();
        }

        // PORTED_RVA: 0x529dfc0
        private void Attach()
        {
            _container.OpenButton.onClick.AddListener(OnOpenButtonClick);
            _container.RerollButton.onClick.AddListener(OnRerollButtonClick);
            _container.BuyResourceButton.onClick.AddListener(OnBuyResourceButtonClick);
            _buyResource.AmountChanged += OnBuyResourceChanged;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _modelView.ShuffleAnimationEnded += OnShuffleAnimationEnded;
            _modelView.RerollAnimationEnded += OnRerollAnimationEnded;
            _modelView.ItemsReset += OnItemsReset;
            _modelView.SkinDialogHidden += OnSkinDialogHidden;
        }

        // PORTED_RVA: 0x529ebf4
        private void Detach()
        {
            _container.OpenButton.onClick.RemoveListener(OnOpenButtonClick);
            _container.RerollButton.onClick.RemoveListener(OnRerollButtonClick);
            _container.BuyResourceButton.onClick.RemoveListener(OnBuyResourceButtonClick);
            _buyResource.AmountChanged -= OnBuyResourceChanged;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _modelView.ShuffleAnimationEnded -= OnShuffleAnimationEnded;
            _modelView.RerollAnimationEnded -= OnRerollAnimationEnded;
            _modelView.ItemsReset -= OnItemsReset;
            _modelView.SkinDialogHidden -= OnSkinDialogHidden;
        }

        // PORTED_RVA: 0x529f328
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x529f330
        protected override void OnDispose()
        {
            InnerDispose();
            _gradeDialog = null;
            _description = null;
            _modelController = null;
        }

        // PORTED_RVA: 0x529f370
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x529f404
        public BirthdayDialogController()
        {
        }
    }
}
