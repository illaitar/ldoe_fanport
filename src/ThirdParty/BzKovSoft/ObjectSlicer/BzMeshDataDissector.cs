// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzMeshDataDissector
using System;
using System.Collections.Generic;
using BzKovSoft.ObjectSlicer.Polygon;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class BzMeshDataDissector
    {
        private const float MinWidth = 0.001f;
        private readonly IBzSliceAdapter _adapter;
        private readonly bool _objectGrouping;
        private readonly Plane _plane;
        private readonly BzMeshData _meshData;
        private readonly int[][] _subMeshes;
        private Material _defaultSliceMaterial;
        private bool _sliced;

        // PORTED_RVA: 0x9594390
        // PORTED_RVA: 0x9594398
        public Material DefaultSliceMaterial
        {
            get
            {
                return _defaultSliceMaterial;
            }
            set
            {
                _defaultSliceMaterial = value;
            }
        }

        // PORTED_RVA: 0x95943a0
        public IBzSliceAdapter Adapter
        {
            get
            {
                return _adapter;
            }
        }

        // PORTED_RVA: 0x95943a8
        public BzMeshData MeshData
        {
            get
            {
                return _meshData;
            }
        }

        // PORTED_RVA: 0x95943b0
        // PORTED_RVA: 0x95943b8
        public SliceConfigurationDto Configuration { get; private set; }

        // PORTED_RVA: 0x95943c0
        // PORTED_RVA: 0x95943c8
        public List<PolyMeshData> CapResult { get; private set; }

        // PORTED_RVA: 0x95943d0
        public BzMeshDataDissector(Mesh mesh, Plane plane, Material[] materials, IBzSliceAdapter adapter, SliceConfigurationDto configuration, bool objectGrouping)
        {
            _adapter = adapter;
            _plane = plane;
            Configuration = configuration;
            _objectGrouping = objectGrouping;
            _meshData = new BzMeshData(mesh, materials);
            _subMeshes = new int[mesh.subMeshCount][];
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                _subMeshes[i] = mesh.GetTriangles(i);
            }
        }

        // PORTED_RVA: 0x9594574
        public SliceResult Slice()
        {
            if (_sliced)
            {
                throw new InvalidOperationException("Object already sliced");
            }
            _sliced = true;
            switch (Configuration.SliceType)
            {
                case SliceType.Slice:
                    return SliceMesh(Configuration.SliceMaterial ?? _defaultSliceMaterial);
                case SliceType.Duplicate:
                    return SliceResult.Duplicate;
                case SliceType.KeepOne:
                    return _plane.GetSide(_adapter.GetObjectCenterInWorldSpace()) ? SliceResult.Pos : SliceResult.Neg;
                default:
                    throw new NotSupportedException();
            }
        }

        // PORTED_RVA: 0x9594700
        private SliceResult SliceMesh(Material sectionViewMaterial)
        {
            List<Vector3> worldVertices = new List<Vector3>(_meshData.Vertices.Count);
            for (int i = 0; i < _meshData.Vertices.Count; i++)
            {
                worldVertices.Add(_adapter.GetWorldPos(_meshData, i));
            }
            _meshData.WorldVertices = worldVertices;
            BzMeshDataEditor editor = new BzMeshDataEditor(_meshData, _plane, _adapter, Configuration.SkipIfNotClosed);
            for (int subMeshIndex = 0; subMeshIndex < _subMeshes.Length; subMeshIndex++)
            {
                int[] subMesh = _subMeshes[subMeshIndex];
                int capacity = (int)Math.Round((float)(subMesh.Length / 3) * 1.2f);
                List<BzTriangle> triangles = new List<BzTriangle>(capacity);
                for (int i = 0; i < subMesh.Length; i += 3)
                {
                    int i1 = subMesh[i];
                    int i2 = subMesh[i + 1];
                    int i3 = subMesh[i + 2];
                    Vector3 v1 = _meshData.WorldVertices[i1];
                    Vector3 v2 = _meshData.WorldVertices[i2];
                    Vector3 v3 = _meshData.WorldVertices[i3];
                    bool side1 = _plane.GetSide(v1);
                    bool side2 = _plane.GetSide(v2);
                    bool side3 = _plane.GetSide(v3);
                    bool sidePos = side1 & side2 & side3;
                    bool sideNeg = !side1 & !side2 & !side3;
                    if (sidePos | sideNeg)
                    {
                        if (sidePos & sideNeg)
                        {
                            throw new InvalidOperationException();
                        }
                        triangles.Add(new BzTriangle(i1, i2, i3, v1, v2, v3, subMeshIndex, sidePos));
                    }
                    else
                    {
                        editor.DivideByPlane(i1, i2, i3, triangles, subMeshIndex, side1, side2, side3);
                    }
                }
                MeshTriangleOptimizer.OptimizeEdgeTriangles(editor, _meshData, triangles);
                _meshData.Triangles.AddRange(triangles);
            }
            if (Configuration.CreateCap)
            {
                CapResult = editor.CapSlice(sectionViewMaterial);
            }
            BzSlicerHelper.GroupTrianglesToMeshes(_meshData, _objectGrouping);
            if (!CheckMinWidth(_meshData, false))
            {
                return SliceResult.Pos;
            }
            if (!CheckMinWidth(_meshData, true))
            {
                return SliceResult.Neg;
            }
            return SliceResult.Sliced;
        }

        // PORTED_RVA: 0x9595750
        private bool CheckMinWidth(BzMeshData meshData, bool side)
        {
            foreach (BzMeshItemData meshItem in meshData.Meshes)
            {
                foreach (BzTriangle tr in meshItem.triangles)
                {
                    if (tr.side != side)
                    {
                        continue;
                    }
                    if (Math.Abs(_plane.GetDistanceToPoint(tr.v1)) > MinWidth)
                    {
                        return true;
                    }
                    if (Math.Abs(_plane.GetDistanceToPoint(tr.v2)) > MinWidth)
                    {
                        return true;
                    }
                    if (Math.Abs(_plane.GetDistanceToPoint(tr.v3)) > MinWidth)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
