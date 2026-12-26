using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using LdoeClient.Utils;
using UnityEngine;

namespace Client.UI.Common.TabView
{
    public class TabsViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly RectTransform _root;
        private readonly GameObject _tabTemplate;
        private readonly IDictionary<string, TabViewController> _tabs = new Dictionary<string, TabViewController>();
        private readonly Selection<string> _selectedPage = new Selection<string>();

        public event Action<string> TabSelected;

        public string CurrentSelectedItem => _selectedPage.Item;

        public TabsViewController(GameManager manager, GameObject tabTemplate, RectTransform root, IEnumerable<ITabViewModel> tabsConfigs)
        {
            _manager = manager;
            _root = root;
            _tabTemplate = tabTemplate;
            CreateTabs(_root, _tabTemplate, tabsConfigs);
        }

        protected override void OnActivate()
        {
            _selectedPage.Selected += OnTabSelected;
        }

        public void SelectTab(string id)
        {
            _selectedPage.Item = id;
        }

        private void CreateTabs(RectTransform root, GameObject tabTemplate, IEnumerable<ITabViewModel> configs)
        {
            foreach (ITabViewModel config in configs)
            {
                GameObject tabObject = UnityEngine.Object.Instantiate(tabTemplate, root, false);
                TabViewController controller = new TabViewController(_manager, tabObject.GetComponent<View.TabView>(), config, _selectedPage);
                controller.Activate();
                _tabs[config.Id] = controller;
            }
        }

        private void OnTabSelected(Selection<string> selection, string oldItem, string newItem)
        {
            TabSelected?.Invoke(newItem);
        }

        protected override void OnDeactivate()
        {
            foreach (KeyValuePair<string, TabViewController> pair in _tabs)
            {
                pair.Value.Deactivate();
            }
            _tabs.Clear();
            _selectedPage.Selected -= OnTabSelected;
        }
    }
}
