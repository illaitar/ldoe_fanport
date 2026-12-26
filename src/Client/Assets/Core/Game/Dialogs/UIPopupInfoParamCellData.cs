// PORTED_CLASS: Assets.Core.Game.Dialogs.UIPopupInfoParamCellData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public readonly struct UIPopupInfoParamCellData
    {
        // PORTED_RVA: 0x4d3e104
        public Sprite Icon { get; }
        // PORTED_RVA: 0x4d3e10c
        public string Text { get; }
        // PORTED_RVA: 0x4d3e114
        public string FirstAmount { get; }
        // PORTED_RVA: 0x4d3e11c
        public string SecondAmount { get; }

        // PORTED_RVA: 0x4d3e124
        public UIPopupInfoParamCellData(Sprite icon, string text, string firstAmount, string secondAmount)
        {
            Icon = icon;
            Text = text;
            FirstAmount = firstAmount;
            SecondAmount = secondAmount;
        }
    }
}
