// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ChestRecoloring.ChestColorButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Content;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.ChestRecoloring
{
    public class ChestColorButton : ControllerBase
    {
        public GameObject Root;
        public Button Button;
        public Image ButtonBack;
        public Image ButtonHighlight;
        private Selection<ChestColorButton> _colorSelection;

        // PORTED_RVA: 0x5151be8
        // PORTED_RVA: 0x5151bf0
        public string Id { get; private set; }

        // PORTED_RVA: 0x5151bf8
        public void Init(string id, ChestPaintViews paints, Selection<ChestColorButton> colorSelection)
        {
            Id = id;
            _colorSelection = colorSelection;
            ButtonBack.SetPreparedColor(paints[Id].UiColor);
            Button.onClick.AddListener(OnSelect);
            Root.SetSafeActive(true);
            ButtonHighlight.enabled = false;
        }

        // PORTED_RVA: 0x5151d2c
        public void SetSelected(bool selected)
        {
            ButtonHighlight.enabled = selected;
        }

        // PORTED_RVA: 0x5151d48
        private void OnSelect()
        {
            _colorSelection.Item = this;
        }

        // PORTED_RVA: 0x5151d9c
        public override void Dispose()
        {
            Button.onClick.RemoveListener(OnSelect);
        }

        // PORTED_RVA: 0x5151e2c
        public ChestColorButton()
        {
        }
    }
}
