// PORTED_CLASS: Kefir.Runtime.UI.SpriteGroup.SpriteGroupImage
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.SpriteGroup
{
    public sealed class SpriteGroupImage : Image
    {
        [SerializeField]
        private int _group;

        // PORTED_RVA: 0x88abb98
        // PORTED_RVA: 0x88abba0
        public int Group
        {
            get => _group;
            set => _group = value;
        }

        // PORTED_RVA: 0x88abba8
        public override Texture mainTexture => null;

        // PORTED_RVA: 0x88abd04
        public SpriteGroupImage()
        {
        }

        // PORTED_RVA: 0x88abbb0
        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            base.OnPopulateMesh(vertexHelper);
            SpriteGroupUtility.SetGroup(vertexHelper, _group);
        }
    }
}
