// PORTED_CLASS: VectorImageUtils
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class VectorImageUtils
{
    // PORTED_CLASS: VectorImageUtils+VectorImageStripped
    public struct VectorImageStripped
    {
        public global::UnityEngine.Vector3 position;
        public global::UnityEngine.Color32 tint;
        public global::UnityEngine.Vector2 uv;
        public uint settingIndex;
        public global::UnityEngine.Color32 flags;
        public global::UnityEngine.Vector4 circle;
        public static global::UnityEngine.Rendering.VertexAttributeDescriptor[] Descriptors;

        // PORTED_RVA: 0x44c2388
        static VectorImageStripped()
        {
            Descriptors = new global::UnityEngine.Rendering.VertexAttributeDescriptor[6]
            {
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Position, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 3),
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Color, global::UnityEngine.Rendering.VertexAttributeFormat.UInt8, 4),
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.TexCoord0, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 2),
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.TexCoord5, global::UnityEngine.Rendering.VertexAttributeFormat.UInt32, 1),
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.TexCoord6, global::UnityEngine.Rendering.VertexAttributeFormat.UInt8, 4),
                new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.TexCoord7, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 4)
            };
        }
    }

    private static global::System.Type _vectorImageType;
    private static global::System.Reflection.FieldInfo _verticesFieldInfo;
    private static global::System.Reflection.FieldInfo _indexesFieldInfo;

    private static global::System.Type VectorImageType
    {
        // PORTED_RVA: 0x44c20fc
        get
        {
            if (_vectorImageType == null)
            {
                _vectorImageType = typeof(global::UnityEngine.UIElements.VectorImage);
            }
            return _vectorImageType;
        }
    }

    private static global::System.Reflection.FieldInfo VerticesFieldInfo
    {
        // PORTED_RVA: 0x44c21a8
        get
        {
            if (_verticesFieldInfo == null)
            {
                _verticesFieldInfo = VectorImageType.GetField("vertices", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);
            }
            return _verticesFieldInfo;
        }
    }

    private static global::System.Reflection.FieldInfo IndexesFieldInfo
    {
        // PORTED_RVA: 0x44c224c
        get
        {
            if (_indexesFieldInfo == null)
            {
                _indexesFieldInfo = VectorImageType.GetField("indices", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);
            }
            return _indexesFieldInfo;
        }
    }

    // PORTED_RVA: 0x44c22f0
    private static global::VectorImageUtils.VectorImageStripped[] GetViVertices(object obj)
    {
        return (global::VectorImageUtils.VectorImageStripped[])VerticesFieldInfo.GetValue(obj);
    }

    // PORTED_RVA: 0x44c231c
    private static ushort[] GetViIndices(object obj)
    {
        return (ushort[])IndexesFieldInfo.GetValue(obj);
    }

    // PORTED_RVA: 0x44c2380
    public static global::VectorImageUtils.VectorImageStripped[] GetVertices(this global::UnityEngine.UIElements.VectorImage img)
    {
        return GetViVertices(img);
    }

    // PORTED_RVA: 0x44c2384
    public static ushort[] GetIndices(this global::UnityEngine.UIElements.VectorImage img)
    {
        return GetViIndices(img);
    }
}
