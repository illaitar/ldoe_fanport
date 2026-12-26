// PORTED_CLASS: Assets.Core.Game.Shop.ResourceViewDescriptions.ServerResourceViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Shop.ResourceViewDescriptions
{
    public class ServerResourceViewDescription : ResourceViewDescription
    {
        public Color Color { get; }
        public string TextIcon { get; }
        public string Sound { get; }
        public string StoreIcon { get; private set; }
        public string StoreIconSmall { get; private set; }

        // PORTED_RVA: 0x48f7b18
        public ServerResourceViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Color = descrNode.GetColorHex("color", Color.white);
            TextIcon = descrNode.GetString("text_icon", "");
            Sound = descrNode.GetString("sound", "");
            StoreIcon = descrNode.GetString("store_icon", "");
            StoreIconSmall = descrNode.GetString("store_icon_small", "");
        }
    }
}
