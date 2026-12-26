// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipColorView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TaskTipColorView
    {
        private List<byte> _defaultColor = new List<byte> { 255, 255, 255 };

        // PORTED_RVA: 0x4c98874
        // PORTED_RVA: 0x4c9887c
        public Color32 Color32 { get; private set; }

        // PORTED_RVA: 0x4c98884
        public TaskTipColorView(IDictionary<string, object> node)
        {
            List<byte> colorBytes = node.GetByteList("color");
            if (colorBytes.Count == 0)
            {
                colorBytes = _defaultColor;
            }

            Color32 = new Color32(colorBytes[0], colorBytes[1], colorBytes[2], 255);
        }
    }
}
