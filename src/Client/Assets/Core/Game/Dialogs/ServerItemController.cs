// PORTED_CLASS: Assets.Core.Game.Dialogs.ServerItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class ServerItemController : ControllerBase
    {
        public Image Background;
        public CustomText NameLabel;
        public Button ItemButton;
        private Selection<ServerItemController> _selection;
        public bool IsActive;

        public int Id { get; private set; }
        public string ServerName { get; private set; }
        public int Rating { get; private set; }

        // PORTED_RVA: 0x4d30244
        public void Init(GameManager manager, int id, IDictionary<string, object> data, Selection<ServerItemController> selection)
        {
            Id = id;
            _selection = selection;
            ServerName = data.GetString("name", "");
            NameLabel.text = ServerName;
            ItemButton.onClick.AddListener(OnClick);
            Rating = data.GetInt("rating");
        }

        // PORTED_RVA: 0x4d30398
        private void OnClick()
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4d303ec
        public override void Dispose()
        {
            ItemButton.onClick.RemoveListener(OnClick);
        }

        // PORTED_RVA: 0x4d3047c
        public void SetColor(Color color)
        {
            Background.SetPreparedColor(color);
        }

        // PORTED_RVA: 0x4d30488
        public ServerItemController()
        {
        }
    }
}
