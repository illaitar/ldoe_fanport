// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RateUs.GameReviewItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RateUs
{
    public class GameReviewItemController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        public Image Mark;
        private Selection<GameReviewItemController> _selection;

        // PORTED_RVA: 0x4f6e35c
        // PORTED_RVA: 0x4f6e364
        public int Id { get; private set; }

        // PORTED_RVA: 0x4f6df00
        public void Init(int id, Selection<GameReviewItemController> selection)
        {
            Id = id;
            _selection = selection;
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4f6e36c
        private void OnSelected(Selection<GameReviewItemController> self, GameReviewItemController olditem, GameReviewItemController newitem)
        {
            Mark.enabled = newitem == this;
        }

        // PORTED_RVA: 0x4f6e3f0
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4f6e444
        public override void Dispose()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
        }

        // PORTED_RVA: 0x4f6e4f4
        public GameReviewItemController()
        {
        }
    }
}
