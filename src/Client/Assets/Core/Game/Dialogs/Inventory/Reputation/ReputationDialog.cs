// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Reputation.ReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.Reputation
{
    public class ReputationDialog : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.Containers.BunkerHardReputationContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Models.Resources.IResource _resource;
        private global::UnityEngine.Coroutine _priceAnimation;
        private bool _animate;
        private float _currentPoints;
        private float _targetPoints;
        private float _speed;

        public override string DialogId
        {
            // PORTED_RVA: 0x509f3f0
            get => "reputation";
        }

        // PORTED_RVA: 0x509f3d8
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x509f430
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x509f434
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.Containers.BunkerHardReputationContainer>("bunker_hard_reputation");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.TraderPanel, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.PointsPanelGo, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.BunkerRewardsPanelGo, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.BunkerButtonsPanelGo, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.RewardsPanelGo, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.ButtonsPanelGo, false);
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            _container.PriceHintLabel.enabled = true;
            _container.LevelAmountLabel.enabled = true;
            _container.ReputationDescriptionLabel.enabled = true;
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, default, false, "");
            var viewDescriptionId = GetParam<string>("view_description_id", null);
            var contentView = Manager.References.ContentViews[viewDescriptionId];
            var viewDescription = new global::Assets.Core.Game.Dialogs.Inventory.ReputationViewDescription(contentView.ParamsNode);
            _container.ReputationPriceStacksCollection.Init(Manager);
            _container.ReputationPriceStacksCollection.Draw(viewDescription.PriceStackIds);
            _resource = Manager.Player.Resources[viewDescription.ResourceId];
            _resource.AmountChanged += OnResourceChanged;
            _currentPoints = (float)_resource.GetAmount();
            _container.PointsAmountLabel.text = _currentPoints.ToString();
            _container.PointsAmountLabel.color = global::UnityEngine.Color.white;
            _container.StackDropController.Init(Manager, InventoryUiController, viewDescription.PriceStackIds);
            _container.StackDropController.OnDropStack += OnDropStack;
            _container.TitleLabel.text = global::I2.Loc.LocalizationManager.GetTermTranslation(contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x509fc5c
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50a00d0
        private void OnResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            _targetPoints = (float)newvalue;
            _animate = _currentPoints != _targetPoints;
            _speed = global::System.Math.Abs((int)newvalue - (int)_currentPoints) * 0.6f + 10f;
        }

        // PORTED_RVA: 0x50a019c
        private void OnDropStack(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            var stackId = cell.Stack.Id;
            var amount = cell.Stack.GetAmount();
            var exchange = Manager.References.StackToResourceExchanges["default"][cell.Stack.GetDescription().Id];
            exchange.Make(Manager.Player, cell);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }
            var stackView = Manager.References.InventoryStackViews[stackId];
            _container.PriceIcon.sprite = Manager.LoadManager.GetSprite(stackView.Sprite);
            _container.PriceIcon.SetNativeSize();
            _container.PriceIcon.enabled = true;
            _container.PriceLabel.enabled = true;
            _container.PriceHintLabel.enabled = false;
            _priceAnimation = StartCoroutine(AnimatePrice(amount, 0.6f));
        }

        // PORTED_RVA: 0x50a06bc
        private global::System.Collections.IEnumerator AnimatePrice(int amount, float duration)
        {
            _container.ScaleAnimation.StopAndReset();
            _container.ScaleAnimation.Play();
            var elapsed = 0f;
            while (elapsed < duration)
            {
                _container.PriceLabel.text = ((int)(amount - elapsed * amount / duration)).ToString();
                yield return new global::UnityEngine.WaitForEndOfFrame();
                elapsed += global::UnityEngine.Time.deltaTime;
            }
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            _container.PriceHintLabel.enabled = true;
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x50a0770
        public void Update()
        {
            if (!_animate)
            {
                return;
            }
            var prevPoints = _currentPoints;
            var delta = global::UnityEngine.Time.deltaTime * _speed;
            var nextPoints = _currentPoints + (_targetPoints - _currentPoints >= 0f ? delta : -delta);
            if (global::System.Math.Abs(_targetPoints - _currentPoints) <= delta)
            {
                nextPoints = _targetPoints;
            }
            _currentPoints = nextPoints;
            var currentInt = (int)_currentPoints;
            if ((int)prevPoints != currentInt)
            {
                _container.PointsAmountLabel.text = currentInt.ToString();
                nextPoints = _currentPoints;
            }
            _animate = nextPoints != _targetPoints;
        }

        // PORTED_RVA: 0x509fe00
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }
            _priceAnimation = null;
            if (_resource != null)
            {
                _resource.AmountChanged -= OnResourceChanged;
            }
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_container == null)
            {
                return;
            }
            _container.StackDropController.Dispose();
            _container.StackDropController.OnDropStack -= OnDropStack;
            _container.ReputationPriceStacksCollection.Dispose();
            _container.ProgressBar.StopAndReset();
            _container = null;
        }

        // PORTED_RVA: 0x50a0848
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            CloseDialog();
        }

        // PORTED_RVA: 0x50a0850
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50a0854
        public ReputationDialog()
        {
        }
    }
}
