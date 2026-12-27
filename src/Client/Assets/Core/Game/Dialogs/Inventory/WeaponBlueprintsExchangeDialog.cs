// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WeaponBlueprintsExchangeDialog
using System;
using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class WeaponBlueprintsExchangeDialog : DialogController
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

        // PORTED_RVA: 0x5088854
        public override string DialogId => "weapon_blueprints_exchange";

        // PORTED_RVA: 0x5088894
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5088898
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50888b0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<WeaponBlueprintsExchangeContainer>("weapon_blueprints_exchange");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            _container.TitleLabel.text = LocalizationManager.GetTranslation(DialogDescription.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(DialogDescription.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.MessageLabel.text = LocalizationManager.GetTranslation(DialogDescription.Description);
            _container.AvatarIcon.sprite = Manager.LoadManager.GetSprite(GetDialogParam<string>("avatar_icon"));
            _container.RewardIcon.sprite = Manager.LoadManager.GetSprite(GetDialogParam<string>("reward_icon"));
            _container.RewardIcon.SetNativeSize();
            _container.TakeButtonLabel.text = LocalizationManager.GetTranslation(GetDialogParam<string>("button_label"));
            _container.SetIcons(Manager, DialogDescription.Params.GetStringList("price_icons"));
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

        // PORTED_RVA: 0x5089af0
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
            if (_container != null)
            {
                _container.StackDropController.Dispose();
                _container.CounterAnimation.Stop();
                _container.SpriteFeelAnimation.Stop();
                _container = null;
            }
        }

        // PORTED_RVA: 0x5089dc4
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateTakeButton();
        }

        // PORTED_RVA: 0x5089dc8
        private void OnResourceAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateProgress(newvalue <= oldvalue);
            UpdateTakeButton();
        }

        // PORTED_RVA: 0x50895cc
        // PORTED_RVA: 0x508aba0
        private void UpdateProgress(bool immideate)
        {
            float prevBarFill = _currentBarFill;
            _currentBarFill = (float)_experienceAmount.Generate(Player);
            int prevPoints = _currentPoints;
            int newPoints = (int)_pointsAmount.Generate(Player);
            _pointsDif = newPoints - prevPoints;
            _currentPoints = newPoints;
            _container.CounterAnimation.Stop();
            _container.SpriteFeelAnimation.Stop();
            float duration = _pointsDif > 0 ? 0.2f : 0.3f;
            _container.CounterAnimation.Duration = duration;
            _container.SpriteFeelAnimation.Duration = duration;
            _container.CounterAnimation.From = prevBarFill;
            _container.SpriteFeelAnimation.From = prevBarFill;
            if (_pointsDif > 0)
            {
                _container.CounterAnimation.To = 1f;
                _container.SpriteFeelAnimation.To = 1f;
                if (immideate)
                {
                    _container.RewardAmountLabel.text = _currentPoints.ToString();
                    _container.RewardIcon.SetAlpha(_currentPoints > 0 ? 1f : 0.3f);
                }
                else
                {
                    _container.SpriteFeelAnimation.AddOnFinish(_ => UpdateReward());
                }
            }
            else
            {
                _container.CounterAnimation.To = _currentBarFill;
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

        // PORTED_RVA: 0x5089de8
        // PORTED_RVA: 0x508aba4
        private void UpdateReward()
        {
            int remainingDiff = _pointsDif - 1;
            int displayPoints = _currentPoints - remainingDiff;
            _pointsDif = remainingDiff;
            _container.RewardAmountLabel.text = displayPoints.ToString();
            _container.RewardIcon.SetAlpha(_currentPoints > 0 ? 1f : 0.3f);
            bool hasMorePoints;
            if (remainingDiff + 1 > 0)
            {
                PlayRewardCellAnimation();
                hasMorePoints = _pointsDif > 0;
            }
            else
            {
                hasMorePoints = false;
            }
            _container.CounterAnimation.Stop();
            _container.SpriteFeelAnimation.Stop();
            float duration = hasMorePoints ? 0.2f : 0.3f;
            _container.CounterAnimation.Duration = duration;
            _container.SpriteFeelAnimation.Duration = duration;
            _container.CounterAnimation.From = 0f;
            _container.SpriteFeelAnimation.From = 0f;
            if (hasMorePoints)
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
            _container.CounterAnimation.Play(false);
            _container.SpriteFeelAnimation.Play(false);
        }

        // PORTED_RVA: 0x50898bc
        private void UpdateTakeButton()
        {
            _container.TakeButton.interactable = Player.Character.Inventories.FreeCellsCount() >= 1 && _action.Check(Player);
        }

        // PORTED_RVA: 0x508a094
        private void OnDropStack(IInventoryCell cell)
        {
            _container.PriceNotifyLabelGo.SetSafeActive(false);
            string stackId = cell.Stack.Id;
            int amount = cell.Stack.GetAmount();
            Manager.References.StackToResourceExchanges["default"][cell.Stack.GetDescription().Id].Make(Manager.Player, cell);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }
            _container.PriceIcon.sprite = Manager.LoadManager.GetSprite(Manager.References.InventoryStackViews[stackId].Sprite);
            _container.PriceIcon.SetNativeSize();
            _container.PriceIcon.enabled = true;
            _container.PriceLabel.enabled = true;
            _priceAnimation = StartCoroutine(AnimatePrice(amount, 0.3f));
        }

        // PORTED_RVA: 0x508a5b0
        // PORTED_RVA: 0x508a63c
        // PORTED_RVA: 0x508aba8
        // PORTED_RVA: 0x508abac
        // PORTED_RVA: 0x508ad6c
        // PORTED_RVA: 0x508ad74
        // PORTED_RVA: 0x508adac
        private IEnumerator AnimatePrice(int amount, float duration)
        {
            _container.ScaleAnimation.StopAndReset();
            _container.ScaleAnimation.Play(false);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                int current = (int)(amount - elapsed * amount / duration);
                _container.PriceLabel.text = current < 1 ? string.Empty : current.ToString();
                yield return new WaitForEndOfFrame();
                elapsed += Time.deltaTime;
            }
            ResetPrice();
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x508956c
        private void ResetPrice()
        {
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            if (!_container.PriceNotifyLabelGo.activeSelf)
            {
                _container.PriceNotifyLabelGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x5089fd4
        private void PlayRewardCellAnimation()
        {
            AnimationClip clip = _container.RewardCellAnimation.clip;
            _container.RewardCellAnimation[clip.name].speed = 1f;
            _container.RewardCellAnimation[clip.name].time = 0f;
            _container.RewardCellAnimation.Play();
        }

        // PORTED_RVA: 0x5089a30
        private void ResetRewardCellAnimation()
        {
            AnimationClip clip = _container.RewardCellAnimation.clip;
            _container.RewardCellAnimation[clip.name].speed = -1f;
            _container.RewardCellAnimation[clip.name].time = 0f;
            _container.RewardCellAnimation.Play();
        }

        // PORTED_RVA: 0x508a664
        private void OnTakeClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_action.Check(Player))
            {
                _action.Make(Player);
            }
        }

        // PORTED_RVA: 0x508a7d0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5089348
        private void AttachModels()
        {
            _container.StackDropController.OnDropStack += OnDropStack;
            _resource.AmountChanged += OnResourceAmountChanged;
            Player.Character.Inventories.InventoryChanged += OnInventoryChanged;
        }

        // PORTED_RVA: 0x508a7d8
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

        // PORTED_RVA: 0x5089248
        private void AttachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.TakeButton.onClick.AddListener(OnTakeClick);
        }

        // PORTED_RVA: 0x508aa3c
        private void DetachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_container != null)
            {
                _container.TakeButton.onClick.RemoveListener(OnTakeClick);
            }
        }

        // PORTED_RVA: 0x5089d3c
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

        // PORTED_RVA: 0x508ab88
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x508ab98
        public WeaponBlueprintsExchangeDialog()
        {
        }
    }
}
