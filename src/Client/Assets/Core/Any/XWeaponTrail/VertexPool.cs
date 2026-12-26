// PORTED_CLASS: Assets.Core.Any.XWeaponTrail.VertexPool
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Core.Any.XWeaponTrail
{
    public class VertexPool
    {
        public class VertexSegment
        {
            public int VertStart;
            public int IndexStart;
            public int VertCount;
            public int IndexCount;
            public VertexPool Pool;

            // PORTED_RVA: 0x5330724
            public VertexSegment(int start, int count, int istart, int icount, VertexPool pool)
            {
                VertStart = start;
                VertCount = count;
                IndexCount = icount;
                IndexStart = istart;
                Pool = pool;
            }

            // PORTED_RVA: 0x533098c
            public void ClearIndices()
            {
                for (int i = IndexStart; i < IndexStart + IndexCount; i++)
                {
                    Pool.Indices[i] = 0;
                }
                Pool.IndiceChanged = true;
            }
        }

        public Vector3[] Vertices;
        public int[] Indices;
        public Vector2[] UVs;
        public Color[] Colors;
        public bool IndiceChanged;
        public bool ColorChanged;
        public bool UVChanged;
        public bool VertChanged;
        public bool UV2Changed;
        protected int VertexTotal;
        protected int VertexUsed;
        protected int IndexTotal;
        protected int IndexUsed;
        public bool FirstUpdate = true;
        protected bool VertCountChanged;
        public const int BlockSize = 108;
        public float BoundsScheduleTime = 1f;
        public float ElapsedTime;
        protected WeaponTrail Owner;
        protected MeshFilter MeshFilter;
        protected Mesh Mesh2D;
        protected Material Material;

        // PORTED_RVA: 0x532fc14
        public Mesh MyMesh
        {
            get
            {
                if (!Owner.UseWith2D)
                {
                    return Mesh2D;
                }
                if (MeshFilter == null || MeshFilter.gameObject == null)
                {
                    return null;
                }
                return MeshFilter.sharedMesh;
            }
        }

        // PORTED_RVA: 0x532fcf8
        public void RecalculateBounds()
        {
            MyMesh.RecalculateBounds();
        }

        // PORTED_RVA: 0x532fd14
        public void SetMeshObjectActive(bool flag)
        {
            if (MeshFilter == null)
            {
                return;
            }
            MeshFilter.gameObject.SetActive(flag);
        }

        // PORTED_RVA: 0x532fdb8
        private void CreateMeshObj(WeaponTrail owner, Material material)
        {
            GameObject go = new GameObject("_XWeaponTrailMesh:|material:" + material.name);
            go.layer = owner.gameObject.layer;
            go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>();
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;
            MeshFilter = (MeshFilter)go.GetComponent(typeof(MeshFilter));
            MeshRenderer meshRenderer = (MeshRenderer)go.GetComponent(typeof(MeshRenderer));
            meshRenderer.shadowCastingMode = ShadowCastingMode.On;
            meshRenderer.receiveShadows = true;
            meshRenderer.GetComponent<Renderer>().sharedMaterial = material;
            meshRenderer.sortingLayerName = Owner.SortingLayerName;
            meshRenderer.sortingOrder = Owner.SortingOrder;
            MeshFilter.sharedMesh = new Mesh();
        }

        // PORTED_RVA: 0x5330168
        public void Destroy()
        {
            if (!Owner.UseWith2D)
            {
                Object.DestroyImmediate(Mesh2D);
            }
            else if (MeshFilter != null)
            {
                Object.Destroy(MeshFilter.gameObject);
            }
        }

        // PORTED_RVA: 0x5330240
        public VertexPool(Material material, WeaponTrail owner)
        {
            VertexTotal = VertexUsed = 0;
            VertCountChanged = false;
            Owner = owner;
            if (owner.UseWith2D)
            {
                CreateMeshObj(owner, material);
            }
            else
            {
                Mesh2D = new Mesh();
            }
            Material = material;
            InitArrays();
            IndiceChanged = ColorChanged = UVChanged = UV2Changed = VertChanged = true;
        }

        // PORTED_RVA: 0x533043c
        public VertexSegment GetVertices(int vcount, int icount)
        {
            int vAdd = 0;
            int iAdd = 0;
            if (VertexUsed + vcount >= VertexTotal)
            {
                vAdd = (vcount / BlockSize + 1) * BlockSize;
            }
            if (IndexUsed + icount >= IndexTotal)
            {
                iAdd = (icount / BlockSize + 1) * BlockSize;
            }
            VertexUsed += vcount;
            IndexUsed += icount;
            if (vAdd != 0 || iAdd != 0)
            {
                EnlargeArrays(vAdd, iAdd);
                VertexTotal += vAdd;
                IndexTotal += iAdd;
            }
            return new VertexSegment(VertexUsed - vcount, vcount, IndexUsed - icount, icount, this);
        }

        // PORTED_RVA: 0x5330330
        protected void InitArrays()
        {
            Vertices = new Vector3[4];
            UVs = new Vector2[4];
            Colors = new Color[4];
            Indices = new int[6];
            VertexTotal = 4;
            IndexTotal = 6;
        }

        // PORTED_RVA: 0x5330580
        public void EnlargeArrays(int count, int icount)
        {
            Vector3[] oldVerts = Vertices;
            Vertices = new Vector3[Vertices.Length + count];
            oldVerts.CopyTo(Vertices, 0);

            Vector2[] oldUvs = UVs;
            UVs = new Vector2[UVs.Length + count];
            oldUvs.CopyTo(UVs, 0);

            Color[] oldColors = Colors;
            Colors = new Color[Colors.Length + count];
            oldColors.CopyTo(Colors, 0);

            int[] oldIndices = Indices;
            Indices = new int[Indices.Length + icount];
            oldIndices.CopyTo(Indices, 0);

            VertCountChanged = true;
            IndiceChanged = true;
            ColorChanged = true;
            UVChanged = true;
            VertChanged = true;
            UV2Changed = true;
        }

        // PORTED_RVA: 0x533077c
        public void LateUpdate()
        {
            if (VertCountChanged)
            {
                MyMesh.Clear();
            }
            MyMesh.vertices = Vertices;
            if (UVChanged)
            {
                MyMesh.uv = UVs;
            }
            if (ColorChanged)
            {
                MyMesh.colors = Colors;
            }
            if (IndiceChanged)
            {
                MyMesh.triangles = Indices;
            }
            ElapsedTime += Time.deltaTime;
            if (ElapsedTime > BoundsScheduleTime || FirstUpdate)
            {
                RecalculateBounds();
                ElapsedTime = 0f;
            }
            if (ElapsedTime > BoundsScheduleTime)
            {
                FirstUpdate = false;
            }
            VertCountChanged = false;
            IndiceChanged = false;
            ColorChanged = false;
            UVChanged = false;
            UV2Changed = false;
            VertChanged = false;
            if (!Owner.UseWith2D)
            {
                Graphics.DrawMesh(MyMesh, Matrix4x4.identity, Material, Owner.gameObject.layer, null, 0, null, false, false);
            }
        }
    }
}
