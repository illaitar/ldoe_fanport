// PORTED_CLASS: BakeMeshContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BakeMeshContainer
{
    public Mesh MeshCopy;
    public Bounds Bounds;
    public VertexBakeObject VertexBakeObject;
    public List<Vector3> VertexList = new List<Vector3>();
    public List<Vector3> NormalsList = new List<Vector3>();
    public Color[] ColorsList;
    public Matrix4x4 LocalMatrix;
    public Quaternion TransformRotation;
    public bool Visible;
    public bool NeedUpdate;
    public bool IsDirty;

    // PORTED_RVA: 0x44c466c
    public BakeMeshContainer(Mesh meshCopy)
    {
        MeshCopy = meshCopy;
    }
}
