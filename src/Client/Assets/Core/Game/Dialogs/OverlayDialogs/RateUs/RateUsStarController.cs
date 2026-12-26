// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RateUs.RateUsStarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RateUs
{
    public class RateUsStarController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        public Image StarIcon;
        public Animation StarPressAnimation;
        private Selection<RateUsStarController> _selection;

        // PORTED_RVA: 0x4f6f194
        // PORTED_RVA: 0x4f6f19c
        public int Id { get; private set; }

        // PORTED_RVA: 0x4f6e788
        public void Init(int id, Selection<RateUsStarController> selection)
        {
            Id = id;
            _selection = selection;
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4f6f1a4
        private void OnSelected(Selection<RateUsStarController> self, RateUsStarController olditem, RateUsStarController newitem)
        {
            if (newitem != null && newitem.Id >= Id)
            {
                StarIcon.enabled = true;
            }
            else
            {
                StarPressAnimation.Reset();
                StarIcon.enabled = false;
            }
        }

        // PORTED_RVA: 0x4f6f250
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
            if (StarPressAnimation.clip != null)
            {
                AnimationState state = StarPressAnimation[StarPressAnimation.clip.name];
                state.speed = 1f;
                state.time = 0f;
                StarPressAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4f6f2b0
        public override void Dispose()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
        }

        // PORTED_RVA: 0x4f6f360
        public RateUsStarController()
        {
        }
    }
}
