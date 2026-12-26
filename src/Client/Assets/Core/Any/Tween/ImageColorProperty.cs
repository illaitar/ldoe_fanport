// PORTED_CLASS: Assets.Core.Any.Tween.ImageColorProperty
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any.Tween
{
    [ExecuteInEditMode]
    public class ImageColorProperty : MonoBehaviour
    {
        [SerializeField]
        private Image Image;

        [SerializeField]
        private Color Color;

        [SerializeField]
        [Range(0f, 3f)]
        private int SpriteType;

        // PORTED_RVA: 0x5335c8c
        private static readonly Color32[] Colors = new Color32[]
        {
            new Color32(255, 255, 255, 255),
            new Color32(255, 0, 0, 255),
            new Color32(0, 255, 0, 255),
            new Color32(0, 0, 255, 255)
        };

        private int _oldSpriteType;

        // PORTED_RVA: 0x5335b8c
        private void OnEnable()
        {
            Color = Image.color;
            SpriteType = 0;
        }

        // PORTED_RVA: 0x5335bc4
        public void Update()
        {
            if (Color != Image.color || SpriteType != _oldSpriteType)
            {
                Image.SetPreparedColor(Color);
                Color = Image.color;
            }
        }

        // PORTED_RVA: 0x5335c84
        public ImageColorProperty()
        {
        }
    }
}
