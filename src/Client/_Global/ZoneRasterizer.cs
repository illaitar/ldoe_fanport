// PORTED_CLASS: ZoneRasterizer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public sealed class ZoneRasterizer
{
    public enum ColorChannel
    {
        Red = 0,
        Green = 1,
        Blue = 2,
    }

    private static readonly int ColorId;
    private readonly global::UnityEngine.RenderTexture _renderTexture;
    private global::UnityEngine.UIElements.Painter2D _painter2D;
    private readonly global::UnityEngine.Rendering.CommandBuffer _buffer;
    private readonly global::UnityEngine.Vector2 _canvasSize;
    private readonly global::UnityEngine.Vector2 _canvasHalfSize;
    private readonly global::UnityEngine.Material[] _channelMaterials;
    private readonly global::System.Collections.Generic.List<global::UnityEngine.Material> _materials;
    private readonly global::System.Collections.Generic.List<global::UnityEngine.Mesh> _vectorMeshes;
    private readonly global::System.Collections.Generic.List<global::UnityEngine.UIElements.VectorImage> _vectorImages;
    private readonly bool _useMaterialsInsteadOfChannels;
    private const string ShaderName = "Hidden/VectorDrawer";

    // PORTED_RVA: 0x44c4604
    static ZoneRasterizer()
    {
        ColorId = global::UnityEngine.Shader.PropertyToID("_Color");
    }

    // PORTED_RVA: 0x44c254c
    public ZoneRasterizer(global::UnityEngine.Vector2Int locationSize, bool useMaterialsInsteadOfChannels, global::UnityEngine.Color32 minValue = default)
    {
        _useMaterialsInsteadOfChannels = useMaterialsInsteadOfChannels;
        _canvasSize = locationSize + global::UnityEngine.Vector2Int.one * 100;
        _canvasHalfSize = -_canvasSize;
        if (!useMaterialsInsteadOfChannels)
        {
            _channelMaterials = global::System.Buffers.ArrayPool<global::UnityEngine.Material>.Shared.Rent(3);
            SetChannelMaterial(ColorChannel.Red, new global::UnityEngine.Color(1f, 0f, 0f, 1f));
            SetChannelMaterial(ColorChannel.Green, new global::UnityEngine.Color(0f, 1f, 0f, 1f));
            SetChannelMaterial(ColorChannel.Blue, new global::UnityEngine.Color(0f, 0f, 1f, 1f));
        }
        else
        {
            _materials = global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Material>, global::UnityEngine.Material>.Get();
        }

        _renderTexture = global::UnityEngine.RenderTexture.GetTemporary(locationSize.x, locationSize.y);
        _vectorMeshes = global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Mesh>, global::UnityEngine.Mesh>.Get();
        _vectorImages = global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.UIElements.VectorImage>, global::UnityEngine.UIElements.VectorImage>.Get();
        _buffer = new global::UnityEngine.Rendering.CommandBuffer();
        _buffer.SetRenderTarget(_renderTexture);
        _buffer.ClearRenderTarget(true, true, minValue);
        global::UnityEngine.Matrix4x4 viewMatrix = global::UnityEngine.Matrix4x4.Translate(new global::UnityEngine.Vector3(0f, 0f, 10f)).inverse;
        float halfW = locationSize.x / 2f;
        float halfH = locationSize.y / 2f;
        global::UnityEngine.Matrix4x4 projMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(global::UnityEngine.Matrix4x4.Ortho(-halfW, halfW, -halfH, halfH, 0.3f, 1000f), false);
        _buffer.SetViewProjectionMatrices(viewMatrix, projMatrix);
    }

    // PORTED_RVA: 0x44c2a38
    private void SetChannelMaterial(global::ZoneRasterizer.ColorChannel channel, global::UnityEngine.Color color)
    {
        global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(ShaderName));
        material.SetVector(ColorId, color);
        _channelMaterials[(int)channel] = material;
    }

    // PORTED_RVA: 0x44c2b84
    public void DrawPolygonShapes(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Vector3>> shapes, global::ZoneRasterizer.ColorChannel channel, bool isSmooth = false)
    {
        global::UnityEngine.Material material = _channelMaterials[(int)channel];
        global::UnityEngine.Color color = material.GetColor(ColorId);
        foreach (global::System.Collections.Generic.List<global::UnityEngine.Vector3> shape in shapes)
        {
            _painter2D = new global::UnityEngine.UIElements.Painter2D();
            DrawCorners();
            _painter2D.fillColor = color;
            if (isSmooth)
            {
                BuildSmoothShape(shape);
            }
            else
            {
                BuildPolygonShape(shape);
            }
            global::UnityEngine.Mesh mesh = CreateMesh();
            _buffer.DrawMesh(mesh, global::UnityEngine.Matrix4x4.Translate(_canvasHalfSize), material);
            _painter2D.Dispose();
        }
    }

    // PORTED_RVA: 0x44c39d8
    public void DrawHardShapes(global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Color, global::System.Collections.Generic.List<global::UnityEngine.Vector3>>> shapes)
    {
        foreach ((global::UnityEngine.Color color, global::System.Collections.Generic.List<global::UnityEngine.Vector3> points) in shapes)
        {
            global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(ShaderName));
            _materials.Add(material);
            material.SetVector(ColorId, color);
            global::UnityEngine.Color fillColor = material.GetColor(ColorId);
            _painter2D = new global::UnityEngine.UIElements.Painter2D();
            DrawCorners();
            _painter2D.fillColor = fillColor;
            BuildPolygonShape(points);
            global::UnityEngine.Mesh mesh = CreateMesh();
            _buffer.DrawMesh(mesh, global::UnityEngine.Matrix4x4.Translate(_canvasHalfSize), material);
            _painter2D.Dispose();
        }
    }

    // PORTED_RVA: 0x44c3dc4
    public void DrawSmoothShapes(global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Color, global::System.Collections.Generic.List<global::UnityEngine.Vector3>>> shapes)
    {
        foreach ((global::UnityEngine.Color color, global::System.Collections.Generic.List<global::UnityEngine.Vector3> points) in shapes)
        {
            global::UnityEngine.Material material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(ShaderName));
            _materials.Add(material);
            material.SetVector(ColorId, color);
            global::UnityEngine.Color fillColor = material.GetColor(ColorId);
            _painter2D = new global::UnityEngine.UIElements.Painter2D();
            DrawCorners();
            _painter2D.fillColor = fillColor;
            BuildSmoothShape(points);
            global::UnityEngine.Mesh mesh = CreateMesh();
            _buffer.DrawMesh(mesh, global::UnityEngine.Matrix4x4.Translate(_canvasHalfSize), material);
            _painter2D.Dispose();
        }
    }

    // PORTED_RVA: 0x44c41b0
    public global::UnityEngine.Texture2D Rasterize()
    {
        global::UnityEngine.Graphics.ExecuteCommandBuffer(_buffer);
        global::UnityEngine.RenderTexture prevActive = global::UnityEngine.RenderTexture.active;
        global::UnityEngine.RenderTexture.active = _renderTexture;
        global::UnityEngine.Texture2D texture = new global::UnityEngine.Texture2D(_renderTexture.width, _renderTexture.height, global::UnityEngine.TextureFormat.RGBA32, false);
        texture.ReadPixels(new global::UnityEngine.Rect(0f, 0f, _renderTexture.width, _renderTexture.height), 0, 0);
        texture.Apply();
        global::UnityEngine.RenderTexture.ReleaseTemporary(_renderTexture);
        global::UnityEngine.RenderTexture.active = prevActive;

        for (int i = 0; i < _vectorMeshes.Count; i++)
        {
            global::Location.GeneratorController.GeneratorController.SafeDestroy(_vectorMeshes[i]);
        }
        for (int i = 0; i < _vectorImages.Count; i++)
        {
            global::Location.GeneratorController.GeneratorController.SafeDestroy(_vectorImages[i]);
        }
        if (!_useMaterialsInsteadOfChannels)
        {
            global::System.Buffers.ArrayPool<global::UnityEngine.Material>.Shared.Return(_channelMaterials);
        }
        else
        {
            for (int i = 0; i < _materials.Count; i++)
            {
                global::Location.GeneratorController.GeneratorController.SafeDestroy(_materials[i]);
            }
            global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Material>, global::UnityEngine.Material>.Release(_materials);
        }

        _buffer.Dispose();
        global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.Mesh>, global::UnityEngine.Mesh>.Release(_vectorMeshes);
        global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::UnityEngine.UIElements.VectorImage>, global::UnityEngine.UIElements.VectorImage>.Release(_vectorImages);
        return texture;
    }

    // PORTED_RVA: 0x44c2e80
    private void DrawCorners()
    {
        _painter2D.strokeColor = new global::UnityEngine.Color(0f, 0f, 0f, 0.01f);
        _painter2D.lineWidth = 2f;
        _painter2D.BeginPath();
        _painter2D.MoveTo(new global::UnityEngine.Vector2(-_canvasSize.x, -_canvasSize.y));
        _painter2D.LineTo(new global::UnityEngine.Vector2(1f - _canvasSize.x, -_canvasSize.y));
        _painter2D.Stroke();
        _painter2D.BeginPath();
        _painter2D.MoveTo(new global::UnityEngine.Vector2(_canvasSize.x, _canvasSize.y));
        _painter2D.LineTo(new global::UnityEngine.Vector2(_canvasSize.x - 1f, _canvasSize.y));
        _painter2D.Stroke();
    }

    // PORTED_RVA: 0x44c35e4
    private void BuildPolygonShape(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points)
    {
        _painter2D.BeginPath();
        _painter2D.MoveTo(new global::UnityEngine.Vector2(points[0].x, points[0].z));
        for (int i = 1; i < points.Count; i++)
        {
            _painter2D.LineTo(new global::UnityEngine.Vector2(points[i].x, points[i].z));
        }
        _painter2D.Fill();
    }

    // PORTED_RVA: 0x44c2f74
    private void BuildSmoothShape(global::System.Collections.Generic.List<global::UnityEngine.Vector3> points)
    {
        if (points == null || points.Count < 2)
        {
            return;
        }

        global::System.Collections.Generic.List<global::UnityEngine.Vector2> pts = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>(points.Count);
        foreach (global::UnityEngine.Vector3 p in points)
        {
            pts.Add(new global::UnityEngine.Vector2(p.x, p.z));
        }

        int count = pts.Count;
        global::UnityEngine.Vector2[] tangents = new global::UnityEngine.Vector2[count];
        for (int i = 0; i < count; i++)
        {
            global::UnityEngine.Vector2 curr = pts[i];
            global::UnityEngine.Vector2 prev = pts[(i - 1 + count) % count];
            global::UnityEngine.Vector2 next = pts[(i + 1) % count];
            global::UnityEngine.Vector2 dirPrev = (curr - prev).normalized;
            global::UnityEngine.Vector2 dirNext = (next - curr).normalized;
            float distPrev = global::UnityEngine.Vector2.Distance(curr, prev);
            float distNext = global::UnityEngine.Vector2.Distance(curr, next);
            global::UnityEngine.Vector2 tangent = (dirPrev * (distNext / (distPrev + distNext)) + dirNext * (distPrev / (distPrev + distNext))).normalized;
            float minDist = global::UnityEngine.Mathf.Min(distPrev, distNext);
            float angle = global::UnityEngine.Vector2.Angle(dirPrev, dirNext);
            float sinHalf = global::UnityEngine.Mathf.Sin(angle * global::UnityEngine.Mathf.Deg2Rad * 0.5f);
            tangents[i] = tangent * (minDist * 0.333f * sinHalf);
        }

        _painter2D.BeginPath();
        _painter2D.MoveTo(pts[0]);
        for (int i = 0; i < count; i++)
        {
            int nextIdx = (i + 1) % count;
            _painter2D.BezierCurveTo(pts[i] + tangents[i], pts[nextIdx] - tangents[nextIdx], pts[nextIdx]);
        }
        _painter2D.Fill();
    }

    // PORTED_RVA: 0x44c3708
    private global::UnityEngine.Mesh CreateMesh()
    {
        global::UnityEngine.UIElements.VectorImage vectorImage = global::UnityEngine.ScriptableObject.CreateInstance<global::UnityEngine.UIElements.VectorImage>();
        _vectorImages.Add(vectorImage);
        _painter2D.SaveToVectorImage(vectorImage);
        global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
        global::VectorImageUtils.VectorImageStripped[] vertices = vectorImage.GetVertices();
        mesh.SetVertexBufferParams(vertices.Length, global::VectorImageUtils.VectorImageStripped.Descriptors);
        mesh.SetVertexBufferData(vertices, 0, 0, vertices.Length);
        ushort[] indices = vectorImage.GetIndices();
        mesh.SetIndexBufferParams(indices.Length, global::UnityEngine.Rendering.IndexFormat.UInt16);
        mesh.SetIndexBufferData(indices, 0, 0, indices.Length);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new global::UnityEngine.Rendering.SubMeshDescriptor(0, indices.Length));
        _vectorMeshes.Add(mesh);
        return mesh;
    }
}
