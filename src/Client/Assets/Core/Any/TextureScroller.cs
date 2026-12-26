// PORTED_CLASS: Assets.Core.Any.TextureScroller
using UnityEngine;

namespace Assets.Core.Any
{
    public class TextureScroller : MonoBehaviour
    {
        public Renderer Renderer;
        public string TextureField;
        public Vector2 Direction;

        // PORTED_RVA: 0x532b724
        public void FixedUpdate()
        {
            float time = Time.time;
            float offsetY = (time * Direction.y) % 1f;
            float offsetX = (time * Direction.x) % 1f;
            Renderer.sharedMaterial.SetTextureOffset(TextureField, new Vector2(offsetX, offsetY));
        }

        // PORTED_RVA: 0x532b7ac
        public TextureScroller()
        {
        }
    }
}
