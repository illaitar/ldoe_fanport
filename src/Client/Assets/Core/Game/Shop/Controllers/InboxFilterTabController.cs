// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxFilterTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Shop.Controllers
{
    public class InboxFilterTabController
    {
        private readonly string _filterTag;
        private readonly string _tabNameTerm;
        private readonly InboxFilterTabContainer _container;
        private ICollection<InboxFilterTabController> _tabs;
        private readonly InboxCollectionSorter _collectionSorter;

        // PORTED_RVA: 0x492a288
        public InboxFilterTabController(string filterTag, string tabNameTerm, InboxFilterTabContainer container, InboxCollectionSorter collectionSorter)
        {
            _filterTag = filterTag;
            _tabNameTerm = tabNameTerm;
            _container = container;
            _collectionSorter = collectionSorter;
        }

        // PORTED_RVA: 0x492a2fc
        public void Init(ICollection<InboxFilterTabController> tabs)
        {
            _tabs = tabs;
            _container.ChooseButton.onClick.AddListener(OnTabClick);
        }

        // PORTED_RVA: 0x492a3ac
        private void OnTabClick()
        {
            foreach (InboxFilterTabController tab in _tabs)
            {
                tab.SwitchTab(_filterTag);
            }
        }

        // PORTED_RVA: 0x492a684
        public void UpdateNewState(string tabTag, bool value)
        {
            if (_filterTag == tabTag)
            {
                _container.TabNewState.State = value ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x492a654
        public void SwitchTab(string tabTag)
        {
            if (_filterTag != tabTag)
            {
                SetTabInactive();
            }
            else
            {
                SetTabActive();
            }
        }

        // PORTED_RVA: 0x492a728
        private void SetTabActive()
        {
            _container.TabState.State = 1;
            _container.ChooseButton.enabled = false;
            _collectionSorter.OnTabSwitch(_filterTag);
        }

        // PORTED_RVA: 0x492a6dc
        private void SetTabInactive()
        {
            _container.TabState.State = 0;
            _container.ChooseButton.enabled = true;
        }

        // PORTED_RVA: 0x492a784
        public void Dispose()
        {
            _container.ChooseButton.onClick.RemoveListener(OnTabClick);
        }
    }
}
