// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsAndBunkersDialog
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Extensions;
using LdoeClient.Utils;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsAndBunkersDialog : DialogController
    {
        [SerializeField]
        private ActsAndBunkersContainer _container;
        private BottomPanelController _bottomPanel;

        // PORTED_RVA: 0x52e661c
        public override string DialogId => "acts_and_bunkers_dialog";

        // PORTED_RVA: 0x52e665c
        protected override void OnInit()
        {
            UpdateFirstShowPlayerPrefs();
            _container.ActsPanel.Init(Manager, Manager.Player.ActsAndBunkers);
            _container.ChaptersPanel.Init(Manager);
            _container.BunkersPanel.Init(Manager);
            _bottomPanel = new BottomPanelController(_container.BottomPanelContainer, Manager.Player.ActsAndBunkers);
            _bottomPanel.Activate();
            Attach();
        }

        // PORTED_RVA: 0x52e6784
        private void UpdateFirstShowPlayerPrefs()
        {
            if (LdoePlayerPrefs.GetInt("acts_button_animation_first_show", 0) <= 0)
            {
                LdoePlayerPrefs.SetInt("acts_button_animation_first_show", 1);
            }
        }

        // PORTED_RVA: 0x52e6ae4
        protected override void OnShow()
        {
            _container.Root.SetSafeActive(true);
            Manager.AnalyticsManager.CustomTrack(true, true, "acts", "open", string.Empty, 1, string.Empty);
            if (Manager.Player.ActsAndBunkers.ActModel != null)
            {
                SetSelectedPanel(GetParam("id", "acts"));
            }
        }

        // PORTED_RVA: 0x52e6e58
        private void DrawPanel(string panelId)
        {
            if (panelId == "acts")
            {
                DrawActs();
            }
            else if (panelId == "bunkers")
            {
                DrawBunkers();
            }
        }

        // PORTED_RVA: 0x52e6c70
        private void SetSelectedPanel(string panelId)
        {
            if (Manager.Player.ActsAndBunkers.ActModel == null)
            {
                return;
            }

            if (panelId == "acts")
            {
                Manager.Player.ActsAndBunkers.SelectionPanel.Item = Manager.Player.ActsAndBunkers.ActModel;
            }
            else if (Manager.Player.ActsAndBunkers.BunkersModel != null && panelId == "bunkers")
            {
                Manager.Player.ActsAndBunkers.SelectionPanel.Item = Manager.Player.ActsAndBunkers.BunkersModel;
            }
        }

        // PORTED_RVA: 0x52e6f68
        private void DrawActs()
        {
            _container.BunkersPanel.Hide();
            _container.ChaptersPanel.Hide();
            _container.ActsPanel.Show();
            Manager.Player.ActsAndBunkers.ActModel.IsPanelInDefaultState = true;
        }

        // PORTED_RVA: 0x52e706c
        private void DrawChapters()
        {
            _container.ActsPanel.Hide();
            _container.BunkersPanel.Hide();
            _container.ChaptersPanel.Show();
            Manager.Player.ActsAndBunkers.ActModel.IsPanelInDefaultState = false;
        }

        // PORTED_RVA: 0x52e7008
        private void DrawBunkers()
        {
            _container.ActsPanel.Hide();
            _container.ChaptersPanel.Hide();
            _container.BunkersPanel.Show();
            Manager.Player.ActsAndBunkers.BunkersModel.ResetNotify();
        }

        // PORTED_RVA: 0x52e7140
        private void OnActOpened(IActDescription actDescription)
        {
            _container.ChaptersPanel.Setup(actDescription);
            DrawChapters();
        }

        // PORTED_RVA: 0x52e7170
        private void OnPanelSelected(Selection<IPanelModel> self, IPanelModel oldItem, IPanelModel newItem)
        {
            if (newItem == null)
            {
                return;
            }

            if (oldItem == null || oldItem.Id != newItem.Id)
            {
                DrawPanel(newItem.Id);
            }
            else if (!newItem.IsPanelInDefaultState)
            {
                DrawPanel(newItem.Id);
            }
        }

        // PORTED_RVA: 0x52e7224
        protected override void OnHide()
        {
            Manager.Player.ActsAndBunkers.SelectionPanel.Item = null;
        }

        // PORTED_RVA: 0x52e7294
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52e729c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x52e695c
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ActsPanel.ActOpened += OnActOpened;
            Manager.Player.ActsAndBunkers.SelectionPanel.Selected += OnPanelSelected;
        }

        // PORTED_RVA: 0x52e72b4
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ActsPanel.ActOpened -= OnActOpened;
            Manager.Player.ActsAndBunkers.SelectionPanel.Selected -= OnPanelSelected;
        }

        // PORTED_RVA: 0x52e743c
        protected override void OnDispose()
        {
            Detach();
            Manager.Player.ActsAndBunkers.SelectionPanel.Item = null;
            _container.ActsPanel.Dispose();
            _container.BunkersPanel.Dispose();
            _container.ChaptersPanel.Dispose();
            _bottomPanel.Deactivate();
        }

        // PORTED_RVA: 0x52e7518
        public ActsAndBunkersDialog()
        {
        }
    }
}
