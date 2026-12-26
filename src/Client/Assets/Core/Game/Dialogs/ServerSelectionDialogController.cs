// PORTED_CLASS: Assets.Core.Game.Dialogs.ServerSelectionDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class ServerSelectionDialogController : ModalDialogController
    {
        public Button ButtonPlay;
        public Color InActive;
        public Color Active;
        public List<ServerItemController> ServerItems;
        private Selection<ServerItemController> _currentItem;

        private event Action<string> _onClose;

        // PORTED_RVA: 0x4d305f0
        protected override void OnInit()
        {
            var nodeList = _manager.BaseRawData.GetNodeList("servers");
            for (int i = 0; i < nodeList.Count; i++)
            {
                ServerItems[i].Init(_manager, i, nodeList[i], _currentItem);
                ServerItems[i].Background.SetPreparedColor(InActive);
            }
            _currentItem.Selected += CurrentItemOnSelected;
            _currentItem.Item = ServerItems[0];
        }

        // PORTED_RVA: 0x4d30870
        private void CurrentItemOnSelected(Selection<ServerItemController> self, ServerItemController oldItem, ServerItemController newItem)
        {
            if (oldItem != null)
            {
                oldItem.Background.SetPreparedColor(InActive);
            }
            if (newItem != null)
            {
                newItem.Background.SetPreparedColor(Active);
            }
            ButtonPlay.interactable = newItem.IsActive;
        }

        // PORTED_RVA: 0x4d30954
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d30958
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d3095c
        protected override void OnHidden()
        {
            _onClose?.Invoke(_currentItem.Item.ServerName);
            _onClose = null;
        }

        // PORTED_RVA: 0x4d309dc
        public void AddOnClosed(Action<string> onClose)
        {
            _onClose = onClose;
        }

        // PORTED_RVA: 0x4d309ec
        public override void Dispose()
        {
            foreach (ServerItemController serverItem in ServerItems)
            {
                serverItem.Dispose();
            }
            _onClose = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4d30b44
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d30bd8
        public ServerSelectionDialogController()
        {
            ServerItems = new List<ServerItemController>();
            _currentItem = new Selection<ServerItemController>();
        }
    }
}
