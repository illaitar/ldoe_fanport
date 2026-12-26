// PORTED_CLASS: Assets.Core.Models.Avatar.View.RareAvatarColorsViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar.View
{
    public class RareAvatarColorsViewDescription
    {
        // PORTED_RVA: 0x5f4134c
        public Color32 DefaultColor { get; private set; }

        // PORTED_RVA: 0x5f4135c
        public Dictionary<string, Color32> Colors { get; private set; }

        // PORTED_RVA: 0x5f4136c
        public RareAvatarColorsViewDescription(IDictionary<string, object> descrNode)
        {
            DefaultColor = descrNode.GetColor32("default_color", default);
            Colors = new Dictionary<string, Color32>();
            IDictionary<string, object> colorsNode = descrNode.GetNode("colors");
            foreach (KeyValuePair<string, object> pair in colorsNode)
            {
                Colors[pair.Key] = colorsNode.GetColor32(pair.Key, default);
            }
        }

        // PORTED_RVA: 0x5f41720
        public Color32 GetRimColor(string avatarId)
        {
            return Colors.TryGetValue(avatarId, out Color32 color) ? color : DefaultColor;
        }
    }
}
