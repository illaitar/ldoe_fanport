// PORTED_CLASS: UnityEngine.UI.Extensions.UIFlippable

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform), typeof(Graphic))]
    [DisallowMultipleComponent]
    [AddComponentMenu("UI/Effects/Extensions/Flippable")]
    public class UIFlippable : MonoBehaviour, IMeshModifier
    {
        [SerializeField]
        private bool m_Horizontal;

        [SerializeField]
        private bool m_Veritical;

        public bool horizontal
        {
            // PORTED_RVA: 0x95618b0
            get => m_Horizontal;
            // PORTED_RVA: 0x95618b8
            set => m_Horizontal = value;
        }

        public bool vertical
        {
            // PORTED_RVA: 0x95618c0
            get => m_Veritical;
            // PORTED_RVA: 0x95618c8
            set => m_Veritical = value;
        }

        // PORTED_RVA: 0x95618d0
        protected void OnValidate()
        {
            GetComponent<Graphic>().SetVerticesDirty();
        }

        // PORTED_RVA: 0x9561930
        public void ModifyMesh(VertexHelper verts)
        {
            RectTransform rectTransform = transform as RectTransform;
            for (int i = 0; i < verts.currentVertCount; i++)
            {
                UIVertex vertex = default(UIVertex);
                verts.PopulateUIVertex(ref vertex, i);
                vertex.position = new Vector3(
                    m_Horizontal ? (vertex.position.x + (rectTransform.rect.center.x - vertex.position.x) * 2f) : vertex.position.x,
                    m_Veritical ? (vertex.position.y + (rectTransform.rect.center.y - vertex.position.y) * 2f) : vertex.position.y,
                    vertex.position.z);
                verts.SetUIVertex(vertex, i);
            }
        }

        // PORTED_RVA: 0x9561b34
        public void ModifyMesh(Mesh mesh)
        {
        }

        // PORTED_RVA: 0x9561b38
        public UIFlippable()
        {
        }
    }
}
