// PORTED_CLASS: Assets.Core.Game.Dialogs.CalendarBossDialog.CalendarBossTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;

namespace Assets.Core.Game.Dialogs.CalendarBossDialog
{
    public sealed class CalendarBossTabController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<CalendarBossTabController> _selection;
        private readonly CalendarBossTabContainer _container;

        // PORTED_RVA: 0x5297100
        public CalendarBossTabDescription Description { get; }

        // PORTED_RVA: 0x5296448
        public CalendarBossTabController(GameManager manager, Selection<CalendarBossTabController> selection, CalendarBossTabContainer container, CalendarBossTabDescription description)
        {
            _manager = manager;
            _selection = selection;
            _container = container;
            Description = description;
        }

        // PORTED_RVA: 0x5297108
        protected override void OnActivate()
        {
            _container.SetupView(_manager, Description);
            SelectTab(_selection.Item);
            _container.SelfButton.onClick.AddListener(OnSelfButtonClicked);
            _selection.Selected += OnItemSelected;
        }

        // PORTED_RVA: 0x5297284
        private void OnItemSelected(Selection<CalendarBossTabController> self, CalendarBossTabController olditem, CalendarBossTabController newitem)
        {
            SelectTab(newitem);
        }

        // PORTED_RVA: 0x5297248
        private void SelectTab(CalendarBossTabController tab)
        {
            if (tab == this)
            {
                _container.SelectTab(_manager, Description);
            }
            else
            {
                _container.DeselectTab(_manager, Description);
            }
        }

        // PORTED_RVA: 0x529728c
        private void OnSelfButtonClicked()
        {
            if (_selection.Item != this)
            {
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x5297304
        protected override void OnDeactivate()
        {
            _container.SelfButton.onClick.RemoveListener(OnSelfButtonClicked);
            _selection.Selected -= OnItemSelected;
        }
    }
}
