// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StacksToResource.StacksConversionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.StackToResourceConverters;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.StacksToResource
{
    public class StacksConversionDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private StacksConversionContainer _container;
        private IResource _resource;
        private Arguments _arguments;
        private IActionDescription _action;
        private InventoryButtonsHandler _buttonsHandler;
        private StacksConversionViewDescription _viewDescription;

        public override string DialogId
        {
            // PORTED_RVA: 0x5097964
            get => "stacks_conversion";
        }

        // PORTED_RVA: 0x50979a4
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50979bc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50979c0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<StacksConversionContainer>("stacks_conversion");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);

            string viewDescriptionId = GetParam<string>("view_description_id");
            ContentView contentView = Manager.References.ContentViews[viewDescriptionId];
            _viewDescription = new StacksConversionViewDescription(contentView.ParamsNode);
            _action = Manager.References.Actions[_viewDescription.ActionId];
            _arguments = new Arguments();
            _arguments.AddEntity("location", Manager.EntityContext.Location);

            _container.AnimatedStackDrop.Init(Manager, InventoryUiController, _viewDescription.PriceStackIds);
            _container.AnimatedStackDrop.OnDropStack += OnDropStack;

            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.HeaderCaption.text = LocalizationManager.GetTermTranslation(_viewDescription.HeaderCaption);
            _container.HeaderImage.sprite = Manager.LoadManager.GetSprite(_viewDescription.HeaderImage);

            int i = 0;
            while (i < _viewDescription.PriceStackIds.Count && i < _container.Items.Length)
            {
                string stackId = _viewDescription.PriceStackIds[i];
                IStackToResourceExchange exchange = Manager.References.StackToResourceExchanges[_viewDescription.ConverterGroupId][stackId];
                double amount = exchange.StackCost.GetAmount(Manager.Player, 1);
                _container.Items[i].Init(Manager, stackId, Mathf.RoundToInt((float)amount));
                i++;
            }

            for (; i < _container.Items.Length; i++)
            {
                _container.Items[i].Hide();
            }

            _resource = Manager.Player.Resources[_viewDescription.ResourceId];
            _resource.AmountChanged += OnResourceChanged;

            string pointsLabel = LocalizationManager.GetTermTranslation(_viewDescription.PointsCounterLabel);
            if (_resource is LimitedResource limitedResource)
            {
                pointsLabel = string.Format(pointsLabel, "{0}/" + limitedResource.Maximum.ToString());
                _container.BarFeelGo.SetSafeActive(true);
                _container.BarFeelAnimation.From = (float)(_resource.GetAmount() / limitedResource.Maximum);
            }
            else
            {
                _container.BarFeelGo.SetSafeActive(false);
            }

            _container.PointsCounter.StringFormat = pointsLabel;
            UpdatePoints(true);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
        }

        // PORTED_RVA: 0x50988c4
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5098d60
        private void OnResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdatePoints(false);
        }

        // PORTED_RVA: 0x50986ac
        private void UpdatePoints(bool immediately)
        {
            _container.PointsCounter.To = (float)_resource.GetAmount();
            _container.PointsCounter.Play(immediately);

            if (_resource is LimitedResource limitedResource)
            {
                _container.BarFeelAnimation.From = _container.BarFeelAnimation.To;
                _container.BarFeelAnimation.To = (float)(_resource.GetAmount() / limitedResource.Maximum);
                _container.BarFeelAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x5098d68
        private void OnDropStack(IInventoryCell cell)
        {
            IStackToResourceExchange exchange = Manager.References.StackToResourceExchanges[_viewDescription.ConverterGroupId][cell.Stack.GetDescription().Id];
            exchange.Make(Manager.Player, cell);
            if (_action.Check(Player, _arguments))
            {
                _action.Make(Player, _arguments);
            }
        }

        // PORTED_RVA: 0x5098a68
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_resource != null)
            {
                _resource.AmountChanged -= OnResourceChanged;
            }
            _resource = null;
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            Manager.ModelView.TooltipModelView.HideTooltip();
            if (_container != null)
            {
                _container.AnimatedStackDrop.OnDropStack -= OnDropStack;
                _container.AnimatedStackDrop.Dispose();
                for (int i = 0; i < _container.Items.Length; i++)
                {
                    _container.Items[i].Dispose();
                }
                _container = null;
            }
        }

        // PORTED_RVA: 0x50990a8
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50990b0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50990b4
        public StacksConversionDialog()
        {
        }
    }
}
