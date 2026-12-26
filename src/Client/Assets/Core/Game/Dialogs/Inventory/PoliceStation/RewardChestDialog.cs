// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialog
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class RewardChestDialog : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::UnityEngine.Coroutine _priceAnimation;
        private global::UnityEngine.WaitForSeconds _delay;
        private global::Assets.Core.Models.Resources.LimitedResource _attemptsResource;
        private global::UnityEngine.Color _attemptSpentColor = new global::UnityEngine.Color(1f, 124f / 255f, 124f / 255f, 1f);
        private global::UnityEngine.Color _attemptsColor = new global::UnityEngine.Color(1f, 1f, 1f, 150f / 255f);
        private global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogViewDescription _dialogView;

        // PORTED_RVA: 0x50ae9cc
        public override string DialogId => "reward_chest";

        // PORTED_RVA: 0x50aea0c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50aea10
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50aea28
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogContainer>("reward_chest");
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.Root, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.InventoryUiGo, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.BackpackSlotsController.Container.Root, true);
            DialogsController.SceneController.SetEnableFog(false);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _dialogView = new global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogViewDescription(DialogDescription.Params);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _container.StackDropController.Init(Manager, InventoryUiController, _dialogView.PriceStackIds, null);
            _container.StackDropController.OnDropStack += OnDropStack;
            _container.TitleLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(DialogDescription.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(DialogDescription.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.DescriptionLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(DialogDescription.Description);
            _attemptsResource = Player.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>(_dialogView.AttemptsResourceId);
            _attemptsResource.AmountChanged += OnAttemptsChanged;
            UpdateAttemptsCountLabel();
            UpdateAttemptsLabel();
            UpdateDropSlot();
            _delay = new global::UnityEngine.WaitForSeconds(0.6f);
            ResetRewardCellAnimation();
        }

        // PORTED_RVA: 0x50af810
        private void OnAttemptsChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateAttemptsCountLabel();
            UpdateAttemptsLabel();
            UpdateDropSlot();
        }

        // PORTED_RVA: 0x50af748
        private void UpdateDropSlot()
        {
            _container.StackDropController.Locked = !HasAttempts();
        }

        // PORTED_RVA: 0x50af528
        private void UpdateAttemptsCountLabel()
        {
            _container.AttemptsAmountLabel.text = HasAttempts()
                ? string.Format("{0}/{1}", _attemptsResource.GetAmount(), _attemptsResource.Maximum)
                : "";
        }

        // PORTED_RVA: 0x50af62c
        private void UpdateAttemptsLabel()
        {
            bool hasAttempts = HasAttempts();
            _container.AttemptsLabel.color = hasAttempts ? _attemptsColor : _attemptSpentColor;
            _container.AttemptsLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(
                hasAttempts ? _dialogView.RemainedAttemptsLabel : _dialogView.AttemptsAreSpentLabel);
        }

        // PORTED_RVA: 0x50af830
        private bool HasAttempts()
        {
            return _attemptsResource.GetAmount() < (double)_attemptsResource.Maximum;
        }

        // PORTED_RVA: 0x50af884
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50afccc
        private void OnDropStack(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            var stackView = Manager.References.InventoryStackViews[cell.Stack.Id];
            var location = ((global::Assets.Core.Game.Battle.BattleController)DialogsController.SceneController).Location;
            var reqArgs = new global::Assets.Core.Models.Arguments.Arguments();
            reqArgs.AddEntity("location", location);
            foreach (var kvp in _dialogView.Chests)
            {
                if (!Manager.References.Requirements[kvp.Value.RequirementId].Requirement.Check(Player, reqArgs))
                {
                    continue;
                }
                var reward = Manager.References.Rewards[_dialogView.RewardId].Reward;
                var awardArgs = new global::Assets.Core.Models.Arguments.Arguments();
                awardArgs.AddEntity("player", Manager.Player);
                awardArgs.AddEntity("location", location);
                awardArgs.AddEntity("character", Manager.Player.Character);
                awardArgs.AddString("inventory_id", "inventories");
                awardArgs.AddString("distributor_chest_resource_id", kvp.Value.LocationResourceId);
                awardArgs.AddLong("part_id", cell.InventoryIndex);
                awardArgs.AddLong("cell_id", Player.Character.Inventories.InventoryParts[cell.InventoryIndex].Cells.IndexOf(cell));
                reward.Award(global::System.Linq.Enumerable.First(location.LootObjects[kvp.Key]), awardArgs);
                _container.StackIcon.sprite = Manager.LoadManager.GetSprite(stackView.Sprite);
                _container.StackIcon.SetNativeSize();
                if (_priceAnimation != null)
                {
                    StopCoroutine(_priceAnimation);
                }
                _priceAnimation = StartCoroutine(AnimatePrice());
                break;
            }
        }

        // PORTED_RVA: 0x50b0844
        private global::System.Collections.IEnumerator AnimatePrice()
        {
            SetStack(true);
            PlayRewardCellAnimation();
            yield return _delay;
            SetStack(false);
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x50b08d8
        private void SetStack(bool isActive)
        {
            _container.CellLabel.enabled = !isActive;
            _container.StackIcon.enabled = isActive;
        }

        // PORTED_RVA: 0x50b0930
        private void PlayRewardCellAnimation()
        {
            var anim = _container.Animation;
            string clipName = anim.clip.name;
            anim[clipName].speed = 1f;
            anim[clipName].time = 0f;
            anim.Play();
        }

        // PORTED_RVA: 0x50af778
        private void ResetRewardCellAnimation()
        {
            var anim = _container.Animation;
            string clipName = anim.clip.name;
            anim[clipName].speed = -1f;
            anim[clipName].time = 0f;
            anim.Play();
        }

        // PORTED_RVA: 0x50b09c8
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50afa28
        private void InnerDispose()
        {
            if (_attemptsResource != null && _container != null)
            {
                UpdateAttemptsCountLabel();
                UpdateAttemptsLabel();
                UpdateDropSlot();
            }
            StopAllCoroutines();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            if (_attemptsResource != null)
            {
                _attemptsResource.AmountChanged -= OnAttemptsChanged;
            }
            _delay = null;
            _priceAnimation = null;
            if (_container != null)
            {
                SetStack(false);
                _container.StackDropController.OnDropStack -= OnDropStack;
                _container.StackDropController.Dispose();
                _container = null;
            }
        }

        // PORTED_RVA: 0x50b09d0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50b09d4
        public RewardChestDialog()
        {
        }
    }
}
