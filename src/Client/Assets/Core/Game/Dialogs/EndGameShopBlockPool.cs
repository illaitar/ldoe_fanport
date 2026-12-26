// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopBlockPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopBlockPool : TemplateViewPool<EndGameShopBlockController, VisualElement>
    {
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly VisualElement _viewport;
        private readonly UiToolkitPreviewRigPool _rigPool;
        private readonly EndGameShopSlotPayments _payments;

        // PORTED_RVA: 0x4d5dcac
        public EndGameShopBlockPool(GameManager manager, EndGameShopDialogModel model, VisualTreeAsset template, Stack<VisualElement> stock, VisualElement viewport, UiToolkitPreviewRigPool rigPool, EndGameShopSlotPayments payments)
            : base(template, stock)
        {
            _manager = manager;
            _model = model;
            _viewport = viewport;
            _rigPool = rigPool;
            _payments = payments;
        }

        // PORTED_RVA: 0x4d5dd88
        protected override void BuildView(VisualElement view)
        {
        }

        // PORTED_RVA: 0x4d5dd8c
        protected override EndGameShopBlockController CreateItem(VisualElement view)
        {
            return new EndGameShopBlockController(_manager, _model, view, _viewport, _rigPool, _payments);
        }
    }
}
