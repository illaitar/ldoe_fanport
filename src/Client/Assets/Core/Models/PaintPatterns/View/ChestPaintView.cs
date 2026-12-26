// PORTED_CLASS: Assets.Core.Models.PaintPatterns.View.ChestPaintView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PaintPatterns.View
{
    public class ChestPaintView
    {
        private List<byte> _defaultColor = new List<byte> { 255, 255, 255 };

        // PORTED_RVA: 0x5e34d70
        // PORTED_RVA: 0x5e34d78
        public List<KeyValuePair<string, int>> Paints { get; private set; }

        // PORTED_RVA: 0x5e34d80
        // PORTED_RVA: 0x5e34d8c
        public Color UiColor { get; private set; }

        // PORTED_RVA: 0x5e34d98
        // PORTED_RVA: 0x5e34da0
        public Color32 Color32 { get; private set; }

        // PORTED_RVA: 0x5e34da8
        public ChestPaintView(IDictionary<string, object> node)
        {
            Paints = new List<KeyValuePair<string, int>>();
            foreach (IDictionary<string, object> paintNode in node.GetNodeList("paints"))
            {
                Paints.Add(new KeyValuePair<string, int>(paintNode.GetString("paint_id", string.Empty), paintNode.GetInt("count", 0)));
            }
            List<byte> color = node.GetByteList("color");
            if (color.Count == 0)
            {
                color = _defaultColor;
            }
            Color32 = new Color32(color[0], color[1], color[2], 255);
            List<byte> uiColor = node.GetByteList("ui_color");
            if (uiColor.Count == 0)
            {
                uiColor = _defaultColor;
            }
            UiColor = new Color(uiColor[0] / 255f, uiColor[1] / 255f, uiColor[2] / 255f, 1f);
        }
    }
}
