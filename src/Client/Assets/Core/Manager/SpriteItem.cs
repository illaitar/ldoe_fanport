using UnityEngine;

namespace Assets.Core.Manager
{
    public class SpriteItem : ISpriteItem
    {
        public static readonly Color StandardColor = default;

        public Sprite Sprite { get; }
        public Color Color { get; set; }
        public Material Material { get; set; }
        public bool IsColored => Color != StandardColor;

        public SpriteItem(Sprite sprite)
        {
            Sprite = sprite;
            Color = StandardColor;
        }
    }
}
