// PORTED_CLASS: Client.Game.Dialogs.Inventory.DroneBlueprintsExchangeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Resources;
using Assets.Core.Models.StackToResourceConverters;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Client.Game.Dialogs.Inventory
{
    public class DroneBlueprintsExchangeDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private WeaponBlueprintsExchangeContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private Coroutine _priceAnimation;
        private IResource _resource;
        private IAmount _pointsAmount;
        private IAmount _experienceAmount;
        private IActionDescription _action;
        private int _pointsDif;
        private int _currentPoints;
        private float _currentBarFill;

        // PORTED_RVA: 0x5131c64
        public override string DialogId => "transport_hub_blueprints_drone";

        // PORTED_RVA: 0x5131ca4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5131ca8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5131cc0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<WeaponBlueprintsExchangeContainer>("weapon_blueprints_exchange");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);

            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(DialogDescription.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(DialogDescription.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.MessageLabel.text = LocalizationManager.GetTermTranslation(DialogDescription.Description);
            _container.AvatarIcon.sprite = Manager.LoadManager.GetSprite(GetDialogParam<string>("avatar_icon"));
            _container.RewardIcon.sprite = Manager.LoadManager.GetSprite(GetDialogParam<string>("reward_icon"));
            _container.RewardIcon.SetNativeSize();
            _container.TakeButtonLabel.text = LocalizationManager.GetTermTranslation(GetDialogParam<string>("button_label"));

            List<string> priceIcons = DialogDescription.Params.GetStringList("price_icons");
            _container.SetIcons(Manager, priceIcons);

            _action = Manager.References.Actions[GetDialogParam<string>("action_id")];
            _resource = Player.Resources[GetDialogParam<string>("resource_id")];
            _pointsAmount = Manager.References.Amounts[GetDialogParam<string>("points_amount_id")].Amount;
            _experienceAmount = Manager.References.Amounts[GetDialogParam<string>("experience_amount_id")].Amount;
            _currentPoints = (int)_pointsAmount.Generate(Player);
            _currentBarFill = (float)_experienceAmount.Generate(Player);

            _container.StackDropController.Init(Manager, InventoryUiController, DialogDescription.Params.GetStringList("price_stack_ids"));
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);

            AttachButtons();
            AttachModels();
            ResetPrice();
            UpdateProgress(true);
            UpdateTakeButton();
            ResetRewardCellAnimation();
        }

        // PORTED_RVA: 0x5132f00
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

            if (_container != null)
            {
                _container.StackDropController.Dispose();
                _container.CounterAnimation.Stop();
                _container.SpriteFeelAnimation.Stop();
                _container = null;
            }
        }

        // PORTED_RVA: 0x51331d4
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateTakeButton();
        }

        // PORTED_RVA: 0x51331d8
        private void OnResourceAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateProgress(newvalue <= oldvalue);
            UpdateTakeButton();
        }

        // PORTED_RVA: 0x51329dc
        private void UpdateProgress(bool immideate)
        {
            float prevBarFill = _currentBarFill;
            _currentBarFill = (float)_experienceAmount.Generate(Player);
            int prevPoints = _currentPoints;
            int currentPoints = (int)_pointsAmount.Generate(Player);
            _pointsDif = currentPoints - prevPoints;
            _currentPoints = currentPoints;

            _container.CounterAnimation.Stop();
            _container.SpriteFeelAnimation.Stop();

            float duration = _pointsDif > 0 ? 0.2f : 0.3f;
            _container.CounterAnimation.Duration = duration;
            _container.SpriteFeelAnimation.Duration = duration;
            _container.CounterAnimation.From = prevBarFill;
            if (_pointsDif > 0)
            {
                _container.CounterAnimation.To = 1f;
                _container.SpriteFeelAnimation.From = prevBarFill;
                _container.SpriteFeelAnimation.To = 1f;
                if (!immideate)
                {
                    _container.SpriteFeelAnimation.AddOnFinish(_ => UpdateReward());
                }
                else
                {
                    _container.RewardAmountLabel.text = _currentPoints.ToString();
                    _container.RewardIcon.SetAlpha(_currentPoints > 0 ? 1f : 0.3f);
                }
            }
            else
            {
                _container.CounterAnimation.To = _currentBarFill;
                _container.SpriteFeelAnimation.From = prevBarFill;
                _container.SpriteFeelAnimation.To = _currentBarFill;
                if (immideate)
                {
                    _container.RewardAmountLabel.text = _currentPoints.ToString();
                    _container.RewardIcon.SetAlpha(_currentPoints > 0 ? 1f : 0.3f);
                }
            }

            _container.CounterAnimation.Play(immideate);
            _container.SpriteFeelAnimation.Play(immideate);
        }

        // PORTED_RVA: 0x51331f8
        private void UpdateReward()
        {
            int prevDif = _pointsDif;
            _pointsDif = prevDif - 1;
            int shownPoints = _currentPoints - _pointsDif;
            _container.RewardAmountLabel.text = shownPoints.ToString();
            _container.RewardIcon.SetAlpha(_currentPoints > 0 ? 1f : 0.3f);

            bool hasMore = false;
            if (prevDif > 0)
            {
                PlayRewardCellAnimation();
                hasMore = _pointsDif > 0;
            }

            _container.CounterAnimation.Stop();
            _container.SpriteFeelAnimation.Stop();

            float duration = hasMore ? 0.2f : 0.3f;
            _container.CounterAnimation.Duration = duration;
            _container.SpriteFeelAnimation.Duration = duration;
            _container.CounterAnimation.From = 0f;
            _container.SpriteFeelAnimation.From = 0f;
            if (hasMore)
            {
                _container.CounterAnimation.To = 1f;
                _container.SpriteFeelAnimation.To = 1f;
                _container.SpriteFeelAnimation.AddOnFinish(_ => UpdateReward());
            }
            else
            {
                _container.CounterAnimation.To = _currentBarFill;
                _container.SpriteFeelAnimation.To = _currentBarFill;
            }

            _container.CounterAnimation.Play();
            _container.SpriteFeelAnimation.Play();
        }

        // PORTED_RVA: 0x5132ccc
        private void UpdateTakeButton()
        {
            _container.TakeButton.interactable = Player.Character.Inventories.FreeCellsCount() > 0 && _action.Price.Check(Player);
        }

        // PORTED_RVA: 0x51334a4
        private void OnDropStack(IInventoryCell cell)
        {
            _container.PriceNotifyLabelGo.SetSafeActive(false);
            string stackId = cell.Stack.Id;
            int count = cell.Stack.GetAmount();
            IStackToResourceExchange exchange = Manager.References.StackToResourceExchanges["default"][cell.Stack.GetDescription().Id];
            exchange.Make(Manager.Player, cell);

            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }

            InventoryStackView stackView = Manager.References.InventoryStackViews[stackId];
            _container.PriceIcon.sprite = Manager.LoadManager.GetSprite(stackView.Sprite);
            _container.PriceIcon.SetNativeSize();
            _container.PriceIcon.enabled = true;
            _container.PriceLabel.enabled = true;
            _priceAnimation = StartCoroutine(AnimatePrice(count, 0.3f));
        }

        // PORTED_RVA: 0x51339c0
        private IEnumerator AnimatePrice(int amount, float duration)
        {
            _container.ScaleAnimation.StopAndReset();
            _container.ScaleAnimation.Play();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                int current = (int)(amount - elapsed * amount / duration);
                _container.PriceLabel.text = current > 0 ? current.ToString() : string.Empty;
                yield return new WaitForEndOfFrame();
                elapsed += Time.deltaTime;
            }

            ResetPrice();
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x513297c
        private void ResetPrice()
        {
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            _container.PriceNotifyLabelGo.SetActive(true);
        }

        // PORTED_RVA: 0x51333e4
        private void PlayRewardCellAnimation()
        {
            AnimationState state = _container.RewardCellAnimation[_container.RewardCellAnimation.clip.name];
            state.speed = 1f;
            state.time = 0f;
            _container.RewardCellAnimation.Play();
        }

        // PORTED_RVA: 0x5132e40
        private void ResetRewardCellAnimation()
        {
            AnimationState state = _container.RewardCellAnimation[_container.RewardCellAnimation.clip.name];
            state.speed = -1f;
            state.time = 0f;
            _container.RewardCellAnimation.Play();
        }

        // PORTED_RVA: 0x5133a54
        private void OnTakeClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_action.Price.Check(Player))
            {
                _action.Make(Player);
            }
        }

        // PORTED_RVA: 0x5133bc0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5132758
        private void AttachModels()
        {
            _container.StackDropController.OnDropStack += OnDropStack;
            _resource.AmountChanged += OnResourceAmountChanged;
            Player.Character.Inventories.InventoryChanged += OnInventoryChanged;
        }

        // PORTED_RVA: 0x5133bc8
        private void DetachModels()
        {
            if (_container != null)
            {
                _container.StackDropController.OnDropStack -= OnDropStack;
            }

            if (_resource != null)
            {
                _resource.AmountChanged -= OnResourceAmountChanged;
            }

            Player.Character.Inventories.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x5132658
        private void AttachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.TakeButton.onClick.AddListener(OnTakeClick);
        }

        // PORTED_RVA: 0x5133e2c
        private void DetachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_container != null)
            {
                _container.TakeButton.onClick.RemoveListener(OnTakeClick);
            }
        }

        // PORTED_RVA: 0x513314c
        private void InnerDispose()
        {
            DetachButtons();
            DetachModels();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
                ResetPrice();
                _priceAnimation = null;
            }
        }

        // PORTED_RVA: 0x5133f78
        protected override void OnDispose()
        {
            if (IsShowComplete)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x5133f88
        public DroneBlueprintsExchangeDialog()
        {
        }
    }
}
