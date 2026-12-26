// PORTED_CLASS: Assets.Core.Any.XWeaponTrail.WeaponTrail
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.XWeaponTrail
{
    public class WeaponTrail : MonoBehaviour
    {
        public class Element
        {
            public Vector3 PointStart;
            public Vector3 PointEnd;

            // PORTED_RVA: 0x53312c4
            public Vector3 Pos => (PointStart + PointEnd) / 2f;

            // PORTED_RVA: 0x5332080
            public Element(Vector3 start, Vector3 end)
            {
                PointStart = start;
                PointEnd = end;
            }

            // PORTED_RVA: 0x53321f0
            public Element()
            {
            }
        }

        public class ElementPool
        {
            private readonly Stack<Element> _stack = new Stack<Element>();

            // PORTED_RVA: 0x5332260
            public int CountAll { get; private set; }

            // PORTED_RVA: 0x5332270
            public int CountActive => CountAll - CountInactive;

            // PORTED_RVA: 0x5332288
            public int CountInactive => _stack.Count;

            // PORTED_RVA: 0x5330bb8
            public ElementPool(int preCount)
            {
                for (int i = 0; i < preCount; i++)
                {
                    Element element = new Element();
                    _stack.Push(element);
                    CountAll++;
                }
            }

            // PORTED_RVA: 0x5331f44
            public Element Get()
            {
                Element element;
                if (_stack.Count == 0)
                {
                    element = new Element();
                    CountAll++;
                }
                else
                {
                    element = _stack.Pop();
                }
                return element;
            }

            // PORTED_RVA: 0x5331fec
            public void Release(Element element)
            {
                if (_stack.Count > 0)
                {
                    _ = _stack.Peek();
                }
                _stack.Push(element);
            }
        }

        // PORTED_RVA: 0x53321f8
        public static string Version = "1.2.0";

        public bool UseWith2D;
        public string SortingLayerName;
        public int SortingOrder;
        public Transform PointStart;
        public Transform PointEnd;
        public int MaxFrame = 14;
        public int Granularity = 60;
        public Color MyColor = Color.white;
        public Material MyMaterial;
        protected float MTrailWidth;
        protected Element MHeadElem = new Element();
        protected List<Element> MSnapshotList = new List<Element>();
        protected ElementPool MElemPool;
        protected Spline MSpline = new Spline();
        protected float MFadeT = 1f;
        protected bool MIsFading;
        protected float MFadeTime = 1f;
        protected float MElapsedTime;
        protected float MFadeElapsedime;
        protected GameObject MMeshObj;
        protected VertexPool MVertexPool;
        protected VertexPool.VertexSegment MVertexSegment;
        protected bool MInited;

        // PORTED_RVA: 0x53309fc
        public Vector3 CurHeadPos => (PointStart.position + PointEnd.position) / 2f;

        // PORTED_RVA: 0x5330a68
        public float TrailWidth => MTrailWidth;

        // PORTED_RVA: 0x5330a70
        public void Init()
        {
            if (MInited)
            {
                return;
            }
            MElemPool = new ElementPool(MaxFrame);
            MTrailWidth = (PointStart.position - PointEnd.position).magnitude;
            InitMeshObj();
            InitOriginalElements();
            InitSpline();
            MInited = true;
        }

        // PORTED_RVA: 0x5331074
        public void Activate()
        {
            Init();
            gameObject.SetActive(true);
            MVertexPool.SetMeshObjectActive(true);
            MFadeT = 1f;
            MIsFading = false;
            MFadeTime = 1f;
            MFadeElapsedime = 0f;
            MElapsedTime = 0f;
            for (int i = 0; i < MSnapshotList.Count; i++)
            {
                MSnapshotList[i].PointStart = PointStart.position;
                MSnapshotList[i].PointEnd = PointEnd.position;
                MSpline.ControlPoints[i].Position = MSnapshotList[i].Pos;
                MSpline.ControlPoints[i].Normal = MSnapshotList[i].PointEnd - MSnapshotList[i].PointStart;
            }
            RefreshSpline();
            UpdateVertex();
        }

        // PORTED_RVA: 0x5331898
        public void Deactivate()
        {
            gameObject.SetActive(false);
            if (MVertexPool != null)
            {
                MVertexPool.SetMeshObjectActive(false);
            }
            MInited = false;
        }

        // PORTED_RVA: 0x53318d8
        public void StopSmoothly(float fadeTime)
        {
            MIsFading = true;
            MFadeTime = fadeTime;
        }

        // PORTED_RVA: 0x53318e8
        public void Update()
        {
            if (!MInited)
            {
                return;
            }
            UpdateHeadElem();
            RecordCurElem();
            RefreshSpline();
            UpdateFade();
            UpdateVertex();
        }

        // PORTED_RVA: 0x5331b5c
        public void LateUpdate()
        {
            if (!MInited)
            {
                return;
            }
            MVertexPool.LateUpdate();
        }

        // PORTED_RVA: 0x5331b7c
        public void OnDestroy()
        {
            if (MVertexPool != null)
            {
                MVertexPool.Destroy();
            }
        }

        // PORTED_RVA: 0x5331b94
        public void Start()
        {
            MInited = false;
            Init();
            Deactivate();
        }

        // PORTED_RVA: 0x5331bb0
        public void OnDrawGizmos()
        {
            if (PointEnd == null || PointStart == null)
            {
                return;
            }
            float dist = (PointStart.position - PointEnd.position).magnitude;
            if (dist < Mathf.Epsilon)
            {
                return;
            }
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(PointStart.position, dist * 0.04f);
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(PointEnd.position, dist * 0.04f);
        }

        // PORTED_RVA: 0x5330fa4
        private void InitSpline()
        {
            MSpline.Granularity = Granularity;
            MSpline.Clear();
            for (int i = 0; i < MaxFrame; i++)
            {
                MSpline.AddControlPoint(CurHeadPos, PointStart.position - PointEnd.position);
            }
        }

        // PORTED_RVA: 0x53312f4
        private void RefreshSpline()
        {
            for (int i = 0; i < MSnapshotList.Count; i++)
            {
                MSpline.ControlPoints[i].Position = MSnapshotList[i].Pos;
                MSpline.ControlPoints[i].Normal = MSnapshotList[i].PointEnd - MSnapshotList[i].PointStart;
            }
            MSpline.RefreshSpline();
        }

        // PORTED_RVA: 0x5331484
        private void UpdateVertex()
        {
            VertexPool pool = MVertexSegment.Pool;
            for (int i = 0; i < Granularity; i++)
            {
                int baseIdx = MVertexSegment.VertStart + i * 3;
                float uvSegment = (float)i / Granularity;
                float fadeT = uvSegment * MFadeT;
                Vector2 uvCoord = Vector2.zero;
                Vector3 pos = MSpline.InterpolateByLen(fadeT);
                Vector3 up = MSpline.InterpolateNormalByLen(fadeT);
                Vector3 pos0 = pos + up.normalized * MTrailWidth * 0.5f;
                Vector3 pos1 = pos - up.normalized * MTrailWidth * 0.5f;

                pool.Vertices[baseIdx] = pos0;
                pool.Colors[baseIdx] = MyColor;
                uvCoord.x = 0f;
                uvCoord.y = uvSegment;
                pool.UVs[baseIdx] = uvCoord;

                pool.Vertices[baseIdx + 1] = pos;
                pool.Colors[baseIdx + 1] = MyColor;
                uvCoord.x = 0.5f;
                uvCoord.y = uvSegment;
                pool.UVs[baseIdx + 1] = uvCoord;

                pool.Vertices[baseIdx + 2] = pos1;
                pool.Colors[baseIdx + 2] = MyColor;
                uvCoord.x = 1f;
                uvCoord.y = uvSegment;
                pool.UVs[baseIdx + 2] = uvCoord;
            }
            MVertexSegment.Pool.UVChanged = true;
            MVertexSegment.Pool.VertChanged = true;
            MVertexSegment.Pool.ColorChanged = true;
        }

        // PORTED_RVA: 0x5331da0
        private void UpdateIndices()
        {
            VertexPool pool = MVertexSegment.Pool;
            for (int i = 0; i < Granularity - 1; i++)
            {
                int baseIdx = MVertexSegment.VertStart + i * 3;
                int nextBaseIdx = MVertexSegment.VertStart + (i + 1) * 3;
                int iidx = MVertexSegment.IndexStart + i * 12;

                pool.Indices[iidx] = nextBaseIdx;
                pool.Indices[iidx + 1] = nextBaseIdx + 1;
                pool.Indices[iidx + 2] = baseIdx;
                pool.Indices[iidx + 3] = nextBaseIdx + 1;
                pool.Indices[iidx + 4] = baseIdx + 1;
                pool.Indices[iidx + 5] = baseIdx;
                pool.Indices[iidx + 6] = nextBaseIdx + 1;
                pool.Indices[iidx + 7] = nextBaseIdx + 2;
                pool.Indices[iidx + 8] = baseIdx + 1;
                pool.Indices[iidx + 9] = nextBaseIdx + 2;
                pool.Indices[iidx + 10] = baseIdx + 2;
                pool.Indices[iidx + 11] = baseIdx + 1;
            }
            pool.IndiceChanged = true;
        }

        // PORTED_RVA: 0x5331924
        private void UpdateHeadElem()
        {
            MSnapshotList[0].PointStart = PointStart.position;
            MSnapshotList[0].PointEnd = PointEnd.position;
        }

        // PORTED_RVA: 0x5331afc
        private void UpdateFade()
        {
            if (!MIsFading)
            {
                return;
            }
            MFadeElapsedime += Time.deltaTime;
            MFadeT = 1f - MFadeElapsedime / MFadeTime;
            if (MFadeT < 0f)
            {
                Deactivate();
            }
        }

        // PORTED_RVA: 0x53319d8
        private void RecordCurElem()
        {
            Element elem = MElemPool.Get();
            elem.PointStart = PointStart.position;
            elem.PointEnd = PointEnd.position;
            if (MSnapshotList.Count >= MaxFrame)
            {
                MElemPool.Release(MSnapshotList[MSnapshotList.Count - 1]);
                MSnapshotList.RemoveAt(MSnapshotList.Count - 1);
            }
            MSnapshotList.Insert(1, elem);
        }

        // PORTED_RVA: 0x5330d6c
        private void InitOriginalElements()
        {
            MSnapshotList.Clear();
            MSnapshotList.Add(new Element(PointStart.position, PointEnd.position));
            MSnapshotList.Add(new Element(PointStart.position, PointEnd.position));
        }

        // PORTED_RVA: 0x5330cc4
        private void InitMeshObj()
        {
            MVertexPool = new VertexPool(MyMaterial, this);
            MVertexSegment = MVertexPool.GetVertices(Granularity * 3, (Granularity - 1) * 12);
            UpdateIndices();
        }

        // PORTED_RVA: 0x53320d4
        public WeaponTrail()
        {
        }
    }
}
