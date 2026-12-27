// PORTED_CLASS: Assets.Core.Game.Dialogs.CalendarBossDialog.CalendarBossDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.CalendarBossDialog
{
    public sealed class CalendarBossDialogController : ModalDialogController
    {
        [SerializeField]
        private CalendarBossDialogContainer _container;
        private string _contentId;
        private CalendarBossDialogDescription _description;
        private readonly Selection<CalendarBossTabController> _tabSelection;
        private readonly IList<CalendarBossTabController> _tabs;

        // PORTED_RVA: 0x529506c
        protected override void OnInit()
        {
            base.OnInit();
            _contentId = GetParam("content_id", "calendar_2_boss_dialog");
            _description = new CalendarBossDialogDescription(_contentId, _manager.References.ContentViews[_contentId].ParamsNode);
            CreateTabsControllers();
        }

        // PORTED_RVA: 0x5295c40
        protected override void OnShow()
        {
            base.OnShow();
            _container.HeaderText.SetText(LocalizationManager.GetTermTranslation(_description.VulnerabilitiesTerm));
            _container.DeadText.SetText(LocalizationManager.GetTermTranslation(_description.BossDeadButtonTerm));
            SelectFirstVisibleTab();
            _container.DrawSelectedTab(_manager, _tabSelection.Item.Description);
            foreach (CalendarBossTabController tab in _tabs)
            {
                tab.Activate();
            }

            Attach();
        }

        // PORTED_RVA: 0x529621c
        private void OnStartButtonClick()
        {
            CalendarBossTabController selected = _tabSelection.Item;
            if (selected == null)
            {
                return;
            }

            if (selected.Description.StartButtonRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                selected.Description.StartButtonReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            Hide();
        }

        // PORTED_RVA: 0x5295ff8
        private void SelectFirstVisibleTab()
        {
            if (_tabSelection.Item != null)
            {
                return;
            }

            _tabSelection.Item = _tabs.FirstOrDefault(i => i.Description.AliveRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                ?? _tabs.FirstOrDefault();
        }

        // PORTED_RVA: 0x5296420
        private void OnItemSelected(Selection<CalendarBossTabController> self, CalendarBossTabController oldItem, CalendarBossTabController newItem)
        {
            _container.DrawSelectedTab(_manager, newItem.Description);
        }

        // PORTED_RVA: 0x5295718
        private void CreateTabsControllers()
        {
            int index = 0;
            foreach (CalendarBossTabDescription tabDescription in _description.Tabs.Values)
            {
                if (index >= _container.TabsContainers.Count)
                {
                    break;
                }

                _tabs.Add(new CalendarBossTabController(_manager, _tabSelection, _container.TabsContainers[index], tabDescription));
                index++;
            }
        }

        // PORTED_RVA: 0x529610c
        private void Attach()
        {
            _tabSelection.Selected += OnItemSelected;
            _container.StartBattleButton.onClick.AddListener(OnStartButtonClick);
        }

        // PORTED_RVA: 0x52964bc
        private void Detach()
        {
            _tabSelection.Selected -= OnItemSelected;
            _container.StartBattleButton.onClick.RemoveListener(OnStartButtonClick);
        }

        // PORTED_RVA: 0x52965cc
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x52965dc
        private void InnerDispose()
        {
            foreach (CalendarBossTabController tab in _tabs)
            {
                tab.Deactivate();
            }

            Detach();
        }

        // PORTED_RVA: 0x5296884
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x52968a0
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
            _tabs.Clear();
        }

        // PORTED_RVA: 0x5296958
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52969ec
        public CalendarBossDialogController()
        {
            _tabSelection = new Selection<CalendarBossTabController>();
            _tabs = new List<CalendarBossTabController>();
        }
    }
}
