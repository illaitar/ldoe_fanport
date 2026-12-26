// PORTED_CLASS: UnityEngine.UI.Extensions.UIMesh
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Primitives/UI Mesh")]
    [RequireComponent(typeof(CanvasRenderer))]
    [ExecuteInEditMode]
    public class UIMesh : MaskableGraphic
    {
        [SerializeField]
        private Mesh m_mesh;

        [SerializeField]
        private List<Material> m_materials;

        public Mesh Mesh
        {
            // PORTED_RVA: 0x956fb7c
            get => m_mesh;
            // PORTED_RVA: 0x956fb84
            set
            {
                if (!(m_mesh == value))
                {
                    m_mesh = value;
                    SetVerticesDirty();
                    SetMaterialDirty();
                }
            }
        }

        public List<Material> Materials
        {
            // PORTED_RVA: 0x956fc40
            get => m_materials;
            // PORTED_RVA: 0x956fc48
            set
            {
                if (m_materials != value)
                {
                    m_materials = value;
                    SetVerticesDirty();
                    SetMaterialDirty();
                }
            }
        }

        // PORTED_RVA: 0x956fc98
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            Debug.Log("Populate Mesh Data");
            vh.Clear();
            vh.FillMesh(m_mesh);
            base.OnPopulateMesh(vh);
        }

        // PORTED_RVA: 0x956fd44
        public UIMesh()
        {
        }
    }
}
