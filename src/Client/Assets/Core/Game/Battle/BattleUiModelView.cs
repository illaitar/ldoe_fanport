// PORTED_CLASS: Assets.Core.Game.Battle.BattleUiModelView
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class BattleUiModelView
    {
        public Selection<UiState> UiSelection = new Selection<UiState>();
        public Selection<LocationState> LocationSelection = new Selection<LocationState>();

        public event Func<RectTransform> OnGetCanvasEffectTransform;

        // PORTED_RVA: 0x4a0a028
        public RectTransform GetCanvasEffectTransform()
        {
            return OnGetCanvasEffectTransform?.Invoke();
        }

        // PORTED_RVA: 0x4a0a048
        public BattleUiModelView()
        {
        }
    }
}
