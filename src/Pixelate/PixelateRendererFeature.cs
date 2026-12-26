// PORTED_CLASS: PixelateRendererFeature
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class PixelateRendererFeature : ScriptableRendererFeature
{
    [Serializable]
    public class Settings
    {
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

        // PORTED_RVA: 0x904f9f0
        public Settings()
        {
        }
    }

    private sealed class PixelatePass : ScriptableRenderPass
    {
        private class PassData
        {
            public TextureHandle colorTexture;
            public TextureHandle pixelateTexture;
            public Material material;
            public Mesh quadMesh;
            public Vector4 clipRect;
            public int texturePropertyID;
            public int textureTexelSizePropertyID;
            public int textureWidth;
            public int textureHeight;
            public Matrix4x4 viewMatrix;
            public Matrix4x4 projectionMatrix;

            // PORTED_RVA: 0x9050894
            public PassData()
            {
            }
        }

        // PORTED_RVA: 0x905082c
        private static readonly int PixelateTextureTexelSizeID = Shader.PropertyToID("_PixelateTexture_TexelSize");

        private Mesh _quadMesh;
        private readonly Dictionary<RenderTexture, RTHandle> _textureHandles =
            new Dictionary<RenderTexture, RTHandle>();

        // PORTED_RVA: 0x904f698
        public PixelatePass()
        {
            requiresIntermediateTexture = true;
        }

        // PORTED_RVA: 0x904f754
        public void Dispose()
        {
            foreach (RTHandle handle in _textureHandles.Values)
            {
                handle?.Release();
            }

            _textureHandles.Clear();
        }

        // PORTED_RVA: 0x90501c4
        private RTHandle GetTextureHandle(RenderTexture texture)
        {
            if (!_textureHandles.TryGetValue(texture, out RTHandle handle))
            {
                handle = RTHandles.Alloc(texture);
                _textureHandles.Add(texture, handle);
            }

            return handle;
        }

        // PORTED_RVA: 0x90502a0
        private Mesh GetQuadMesh()
        {
            if (_quadMesh != null)
            {
                return _quadMesh;
            }

            _quadMesh = new Mesh { name = "CommandBufferPixelate.Quad" };
            _quadMesh.vertices = new Vector3[]
            {
                new Vector3(-1f, -1f, 0f),
                new Vector3(-1f, 1f, 0f),
                new Vector3(1f, 1f, 0f),
                new Vector3(1f, -1f, 0f),
            };
            _quadMesh.uv = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0f),
            };
            _quadMesh.SetTriangles(new int[] { 0, 1, 2, 0, 2, 3 }, 0);
            _quadMesh.UploadMeshData(true);
            return _quadMesh;
        }

        // PORTED_RVA: 0x904fa00
        // PORTED_RVA: 0x905090c
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            Camera camera = cameraData.camera;
            if (!CommandBufferPixelate.TryGet(camera, out CommandBufferPixelate pixelate, out bool reflection))
            {
                return;
            }

            if (!pixelate.TryGetQuad(camera, out Vector4 clipRect))
            {
                return;
            }

            RenderTexture texture = pixelate.GetTexture(reflection);
            if (texture == null)
            {
                return;
            }

            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            TextureHandle activeColorTexture = resourceData.activeColorTexture;
            TextureHandle pixelateTexture = renderGraph.ImportTexture(GetTextureHandle(texture));

            using (IUnsafeRenderGraphBuilder builder =
                renderGraph.AddUnsafePass<PassData>("Command Buffer Pixelate", out PassData passData))
            {
                passData.colorTexture = activeColorTexture;
                passData.pixelateTexture = pixelateTexture;
                passData.material = pixelate.Material;
                passData.quadMesh = GetQuadMesh();
                passData.clipRect = clipRect;
                passData.texturePropertyID = pixelate.PixelateTexturePropertyID;
                passData.textureTexelSizePropertyID = PixelateTextureTexelSizeID;
                passData.textureWidth = texture.width;
                passData.textureHeight = texture.height;
                passData.viewMatrix = camera.worldToCameraMatrix;
                passData.projectionMatrix = camera.projectionMatrix;

                builder.UseTexture(passData.colorTexture, AccessFlags.ReadWrite);
                builder.UseTexture(passData.pixelateTexture, AccessFlags.ReadWrite);
                builder.AllowGlobalStateModification(true);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc((PassData data, UnsafeGraphContext context) => ExecutePass(data, context));
            }
        }

        // PORTED_RVA: 0x9050500
        private static void ExecutePass(PassData data, UnsafeGraphContext context)
        {
            CommandBuffer nativeCmd = CommandBufferHelpers.GetNativeCommandBuffer(context.cmd);
            context.cmd.SetRenderTarget(data.pixelateTexture);
            Blitter.BlitTexture(nativeCmd, data.colorTexture, new Vector4(1f, 1f, 0f, 0f), 0f, false);
            context.cmd.SetGlobalTexture(data.texturePropertyID, data.pixelateTexture);
            context.cmd.SetGlobalVector(
                data.textureTexelSizePropertyID,
                new Vector4(1f / data.textureWidth, 1f / data.textureHeight, data.textureWidth, data.textureHeight));
            context.cmd.SetRenderTarget(data.colorTexture);
            context.cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);

            Vector3 position = new Vector3(
                (data.clipRect.x + data.clipRect.z) * 0.5f,
                (data.clipRect.y + data.clipRect.w) * 0.5f,
                0f);
            Vector3 scale = new Vector3(
                (data.clipRect.z - data.clipRect.x) * 0.5f,
                (data.clipRect.w - data.clipRect.y) * 0.5f,
                1f);
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
            context.cmd.DrawMesh(data.quadMesh, matrix, data.material, 0, 0);
            context.cmd.SetViewProjectionMatrices(data.viewMatrix, data.projectionMatrix);
        }
    }

    public Settings settings = new Settings();
    private PixelatePass _pass;

    // PORTED_RVA: 0x904f97c
    public PixelateRendererFeature()
    {
    }

    // PORTED_RVA: 0x904f624
    public override void Create()
    {
        _pass = new PixelatePass();
        _pass.renderPassEvent = settings.renderPassEvent;
    }

    // PORTED_RVA: 0x904f8c8
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (CommandBufferPixelate.TryGet(renderingData.cameraData.camera, out _, out _))
        {
            renderer.EnqueuePass(_pass);
        }
    }

    // PORTED_RVA: 0x904f72c
    protected override void Dispose(bool disposing)
    {
        _pass?.Dispose();
        _pass = null;
    }
}
