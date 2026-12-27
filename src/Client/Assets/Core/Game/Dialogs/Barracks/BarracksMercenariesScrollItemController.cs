// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BarracksMercenariesScrollItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BarracksMercenariesScrollItemController : global::Assets.Core.Game.UI.InfinityScrollView.Script.InfinityBaseItem
    {
        public global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryItemPanelContainer Container;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> _collection;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel _viewModel;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription _currentDescription;
        private string _prefsId;
        private const int SelectState = 0;
        private const int DefaultState = 1;
        private const int LockState = 2;
        private const int LockSelectState = 3;

        // PORTED_RVA: 0x52bb164
        public override void Init(global::OneP.InfinityScrollView.IInfinityScrollView infinity, global::Assets.Core.Manager.GameManager manager, global::System.Collections.ICollection collection)
        {
            Manager = manager;
            InfinityScrollView = infinity;
            _collection = (global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription>)collection;
            _viewModel = (global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel)((global::Assets.Core.Game.Dialogs.Barracks.InfinityBarracksMercenariesScrollView)infinity).ViewModel;
            Attach();
        }

        // PORTED_RVA: 0x52bb51c
        private void OnMercenariesContractsUpdated()
        {
            UpdateUpgradeIcon();
        }

        // PORTED_RVA: 0x52bb5f4
        private void OnMercenariesTokenUpdated()
        {
            UpdateUpgradeIcon();
        }

        // PORTED_RVA: 0x52bb520
        private void UpdateUpgradeIcon()
        {
            if (_currentDescription == null)
            {
                return;
            }
            var mercenaries = Manager.Player.NewMercenaries;
            bool levelUpAvailable = mercenaries.CheckMercenaryLevelUpAvailable(_currentDescription.Id);
            bool evolveAvailable = mercenaries.CheckMercenaryEvolveAvailable(_currentDescription.Id);
            Container.CanUpgradeIcon.SetSafeActive(levelUpAvailable || evolveAvailable);
            Container.CanUpgradeIconState.State = evolveAvailable ? 1 : 0;
        }

        // PORTED_RVA: 0x52bb5f8
        public override void Reload(int index)
        {
            base.Reload(index);
            RedrawView(_collection[index]);
        }

        // PORTED_RVA: 0x52bb6f8
        private void OnMercenarySelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> self, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription olditem, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription newitem)
        {
            if (_currentDescription == newitem)
            {
                Container.StateGroup.State = IsAvailable() ? SelectState : LockSelectState;
                return;
            }
            UpdateState();
        }

        // PORTED_RVA: 0x52bb66c
        private void DisposePrevItems()
        {
        }

        // PORTED_RVA: 0x52bb670
        private void RedrawView(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription)
        {
            _currentDescription = mercenaryDescription;
            _prefsId = "barracks_dialog_" + _currentDescription.Id;
            UpdateMercenaryView();
        }

        // PORTED_RVA: 0x52bbb18
        private void OnButtonClicked()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            _viewModel.MercenarySelection.Item = _currentDescription;
            if (global::Utils.LdoePlayerPrefs.GetInt(_prefsId, 0) == 1)
            {
                global::Utils.LdoePlayerPrefs.SetInt(_prefsId, 2);
                UpdatedMercenaryIsNew();
            }
        }

        // PORTED_RVA: 0x52bba58
        private void UpdateMercenaryView()
        {
            Container.NameLabel.Term = _currentDescription.Name;
            Container.Icon.sprite = Manager.LoadManager.GetSprite(_currentDescription.Icon);
            Container.RarityState.State = _currentDescription.Rarity;
            UpdateUpgradeIcon();
            UpdateState();
            UpdatedMercenaryIsNew();
        }

        // PORTED_RVA: 0x52bb748
        private bool IsAvailable()
        {
            return Manager.EntityContext.SyncModels.UserEntities.UserEntity.Mercenaries.GetMercenary(_currentDescription.Id).IsRight;
        }

        // PORTED_RVA: 0x52bbcec
        private bool IsUnlocked()
        {
            return _currentDescription.UnlockRequirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x52bb9ec
        private void UpdateState()
        {
            if (!IsAvailable())
            {
                Container.StateGroup.State = LockState;
                return;
            }
            Container.StateGroup.State = IsUnlocked() ? DefaultState : LockState;
        }

        // PORTED_RVA: 0x52bbc1c
        private void UpdatedMercenaryIsNew()
        {
            Container.NewIcon.SetActive(IsNew());
            if (IsNew() && global::Utils.LdoePlayerPrefs.GetInt(_prefsId, 0) != 1)
            {
                global::Utils.LdoePlayerPrefs.SetInt(_prefsId, 1);
            }
        }

        // PORTED_RVA: 0x52bbdb0
        private bool IsNew()
        {
            if (_currentDescription == null)
            {
                return false;
            }
            if (global::Utils.LdoePlayerPrefs.GetInt(_prefsId, 0) >= 2)
            {
                return false;
            }
            return IsAvailable();
        }

        // PORTED_RVA: 0x52bb338
        private void Attach()
        {
            Container.Button.onClick.AddListener(OnButtonClicked);
            Manager.Player.NewMercenaries.TokensUpdated += OnMercenariesTokenUpdated;
            Manager.Player.NewMercenaries.ContractsUpdated += OnMercenariesContractsUpdated;
            _viewModel.MercenarySelection.Selected += OnMercenarySelected;
        }

        // PORTED_RVA: 0x52bbe38
        private void Detach()
        {
            Container.Button.onClick.RemoveListener(OnButtonClicked);
            Manager.Player.NewMercenaries.TokensUpdated -= OnMercenariesTokenUpdated;
            Manager.Player.NewMercenaries.ContractsUpdated -= OnMercenariesContractsUpdated;
            _viewModel.MercenarySelection.Selected -= OnMercenarySelected;
        }

        // PORTED_RVA: 0x52bc01c
        public override void Dispose()
        {
            base.Dispose();
            Detach();
            CallDisposed();
        }

        public BarracksMercenariesScrollItemController() { }
    }
}
