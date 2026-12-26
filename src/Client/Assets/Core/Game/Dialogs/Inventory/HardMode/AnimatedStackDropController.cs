// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.AnimatedStackDropController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class AnimatedStackDropController : StackDropController
    {
        [Space]
        public RectTransform CellTransform;
        public Image CellBackground;
        public Image CellBorder;
        public Color InactiveColor;
        public Color HighlightColor;
        [Space]
        public GuiTriggerController GuiTrigger;
        [Space]
        public AlphaAnimation AlphaAnimation;
        private DragAndDropCellController _dragCell;
        private bool _animate;
        private float _maxDist;

        // PORTED_RVA: 0x50c29a4
        public override void Init(GameManager manager, InventoryUiController inventoryUiController, List<string> inputStackIds, Predicate<IInventoryStack> checkPredicate = null)
        {
            if (InitedController)
            {
                return;
            }

            base.Init(manager, inventoryUiController, inputStackIds, checkPredicate);
            _dragCell = inventoryUiController.Container.DragAndDropCellController;
            GuiTrigger.AddAction(GuiTriggerOnPointerEnter);
            CellBorder.enabled = true;
            if (CellBackground != null)
            {
                CellBackground.color = InactiveColor;
            }
        }

        // PORTED_RVA: 0x50c2c60
        private void GuiTriggerOnPointerEnter(PointerEventData pointerEventData, bool state)
        {
            if (!_animate)
            {
                return;
            }

            AlphaAnimation.Stop();
            if (state)
            {
                AlphaAnimation.Play();
            }
            else
            {
                AlphaAnimation.PlayInvert();
            }
        }

        // PORTED_RVA: 0x50c2cdc
        protected override void InnerDragBegin(IInventoryCell newitem)
        {
            _animate = true;
            _maxDist = (CellTransform.position - InventoryViewModel.Slots[newitem].CachedTransform.position).sqrMagnitude;
        }

        // PORTED_RVA: 0x50c2e04
        protected override void InnerDragEnd()
        {
            if (_animate)
            {
                AlphaAnimation.PlayInvert();
            }

            _animate = false;
            if (CellBackground != null)
            {
                CellBackground.color = InactiveColor;
            }
        }

        // PORTED_RVA: 0x50c2e4c
        public void Update()
        {
            if (!_animate)
            {
                return;
            }

            float t = _maxDist != 0f
                ? Mathf.Clamp01((CellTransform.position - _dragCell.CachedTransform.position).sqrMagnitude / _maxDist)
                : 0f;

            if (CellBackground != null)
            {
                CellBackground.color = Color.Lerp(HighlightColor, InactiveColor, t);
            }
        }

        // PORTED_RVA: 0x50c2f3c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _animate = false;
            AlphaAnimation.StopAndReset();
            GuiTrigger.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x50c3110
        public AnimatedStackDropController()
        {
        }
    }
}
