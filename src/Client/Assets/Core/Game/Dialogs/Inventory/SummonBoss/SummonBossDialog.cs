// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private SummonBossDialogContainer _uiContainer;
        private SummonBossDialogDescription _description;
        private int _selectedIndex;
        private InventoryButtonsHandler _buttonsHandler;

        public override string DialogId
        {
            // PORTED_RVA: 0x50953a4
            get => "summon_boss";
        }

        // PORTED_RVA: 0x50953e4
        protected override GameObject GetRoot()
        {
            return _uiContainer.Root;
        }

        // PORTED_RVA: 0x50953fc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5095400
        protected override void OnShow()
        {
            _uiContainer = InventoryUiController.Container.Get<SummonBossDialogContainer>("summon_boss");
            _uiContainer.Root.SetActive(true);
            ContentView contentView = Manager.References.ContentViews["summon_boss_panel"];
            _description = new SummonBossDialogDescription(contentView.ParamsNode);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            Manager.Player.Character.Inventories.InventoryChanged += PlayerInventoryChanged;
            _uiContainer.FightButton.onClick.AddListener(SummonBoss);
            CheckAndResetBosses();
            InitBosses();
            UpdateAvailability();
            _selectedIndex = 0;
            SelectBoss(0);
            InitTimer();
        }

        // PORTED_RVA: 0x509649c
        protected override void OnHide()
        {
            _uiContainer.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5095ff8
        private void InitBosses()
        {
            for (int i = 0; i < _description.Bosses.Count; i++)
            {
                SummonBossItemController item = _uiContainer.Bosses[i];
                item.Init(Manager, _description.Bosses[i], this, i);
                item.SetSelected(false);
            }
        }

        // PORTED_RVA: 0x5096ad0
        private void DisposeBosses()
        {
            for (int i = 0; i < _uiContainer.Bosses.Count; i++)
            {
                _uiContainer.Bosses[i].Dispose();
            }
        }

        // PORTED_RVA: 0x509633c
        public void SelectBoss(int index)
        {
            _uiContainer.Bosses[_selectedIndex].SetSelected(false);
            _selectedIndex = index;
            _uiContainer.Bosses[index].SetSelected(true);
            UpdateFightButton();
        }

        // PORTED_RVA: 0x509612c
        private void UpdateAvailability()
        {
            for (int i = 0; i < _description.Bosses.Count; i++)
            {
                GetBossInfo(i, out SummonBossDescription bossDescription, out int level);
                IActionDescription action = Manager.References.Actions[bossDescription.Levels[level].ActionId];
                _uiContainer.Bosses[i].SetAvailability(action.Check(Manager.Player));
            }
            UpdateFightButton();
        }

        // PORTED_RVA: 0x5096bf0
        private void UpdateFightButton()
        {
            IActionDescription action = GetSelectBossPriceAction();
            _uiContainer.FightButton.interactable = action.Check(Manager.Player);
        }

        // PORTED_RVA: 0x5096f74
        private void SummonBoss()
        {
            IActionDescription action = GetSelectBossPriceAction();
            if (!action.Check(Manager.Player))
            {
                return;
            }

            Arguments arguments = new Arguments();
            arguments.AddEntity("player", Manager.Player);
            arguments.AddEntity("location", Manager.LocationsManager.Current);
            arguments.AddEntity("character", Manager.Player.Character);
            action.Make(Manager.Player, arguments);
            CloseDialog();
        }

        // PORTED_RVA: 0x5096640
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Manager.Player.Character.Inventories.InventoryChanged -= PlayerInventoryChanged;
            Manager.ModelView.SecondsRate.OnTick -= TickTimer;
            if (_uiContainer != null)
            {
                _uiContainer.FightButton.onClick.RemoveListener(SummonBoss);
                DisposeBosses();
            }
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x5096cd8
        private void GetBossInfo(int index, out SummonBossDescription bossDescription, out int level)
        {
            bossDescription = _description.Bosses[index];
            level = (int)Manager.Player.Resources[bossDescription.LevelResourceId].GetAmount();
        }

        // PORTED_RVA: 0x50971b8
        private void GetSelectBossInfo(out SummonBossDescription bossDescription, out int level)
        {
            GetBossInfo(_selectedIndex, out bossDescription, out level);
        }

        // PORTED_RVA: 0x5095d94
        private void CheckAndResetBosses()
        {
            if (Manager.References.Requirements[_description.ResetRequirementId].Requirement.Check(Manager.Player))
            {
                Manager.References.Actions[_description.ResetActionId].Make(Manager.Player);
            }
        }

        // PORTED_RVA: 0x50963fc
        private void InitTimer()
        {
            Manager.ModelView.SecondsRate.OnTick += TickTimer;
            TickTimer();
        }

        // PORTED_RVA: 0x50971cc
        private void TickTimer()
        {
            double targetTs = Manager.References.Amounts[_description.ResetAmountId].Amount.Generate(Manager.Player);
            int seconds = (int)(targetTs - Manager.TsNow.Now) + 1;
            if (seconds == 0)
            {
                CheckAndResetBosses();
                for (int i = 0; i < _description.Bosses.Count; i++)
                {
                    _uiContainer.Bosses[i].UpdateBoss();
                }
                return;
            }

            _uiContainer.Timer.text = TextHelper.ParsTime(seconds);
        }

        // PORTED_RVA: 0x5096ea8
        private IActionDescription GetSelectBossPriceAction()
        {
            GetSelectBossInfo(out SummonBossDescription bossDescription, out int level);
            return Manager.References.Actions[bossDescription.Levels[level].ActionId];
        }

        // PORTED_RVA: 0x5097910
        private void PlayerInventoryChanged(IInventories inventories)
        {
            UpdateAvailability();
        }

        // PORTED_RVA: 0x5097914
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x509791c
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5097924
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5097928
        public SummonBossDialog()
        {
        }
    }
}
