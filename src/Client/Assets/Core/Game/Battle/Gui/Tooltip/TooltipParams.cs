// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipParams
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class TooltipParams
    {
        public Vector3 Position;
        public Vector3 Offset;
        public string Caption;
        public string Text;
        public string AdditionalText;
        public Color? CaptionColor;
        public Color? TextColor;
        public bool ShowSeparator;

        // PORTED_RVA: 0x4c926cc
        public TooltipParams()
        {
        }
    }
}
