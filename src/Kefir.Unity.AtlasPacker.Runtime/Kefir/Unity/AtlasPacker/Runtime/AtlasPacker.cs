// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.AtlasPacker
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public static class AtlasPacker
    {
        public enum Compress
        {
            None = 0,
            Compress = 1,
        }

        // PORTED_RVA: 0x8c50440
        private static readonly int DestinationProperty = Shader.PropertyToID("_Destination");
        private static readonly ITextureProvider TextureProvider = new SimpleTextureProvider();
        private static Material _atlasPackerMaterial;
        private static PackingRectangle[] _packingRectangle;

        // PORTED_RVA: 0x8c4f7f4
        private static Material AtlasPackerMaterial
        {
            get
            {
                if (_atlasPackerMaterial != null)
                {
                    return _atlasPackerMaterial;
                }

                _atlasPackerMaterial = new Material(Shader.Find("Kefir/AtlasPacker"));
                return _atlasPackerMaterial;
            }
        }

        // PORTED_RVA: 0x8c4f924
        public static Vector2Int CalculateLayout(List<Texture2D> textures, ref Rect[] uvs)
        {
            ArrayHelper.EnsureCapacity(ref _packingRectangle, textures.Count);
            Span<PackingRectangle> rectangles = new Span<PackingRectangle>(_packingRectangle, 0, textures.Count);
            for (int i = 0; i < textures.Count; i++)
            {
                rectangles[i] = new PackingRectangle(0u, 0u, (uint)textures[i].width, (uint)textures[i].height, i);
            }

            RectanglePacker.Pack(rectangles, out PackingRectangle bounds);
            ArrayHelper.EnsureCapacity(ref uvs, textures.Count);
            for (int i = 0; i < rectangles.Length; i++)
            {
                ref PackingRectangle r = ref rectangles[i];
                uvs[r.Id] = new Rect(
                    (float)r.X / bounds.Width,
                    (float)r.Y / bounds.Height,
                    (float)r.Width / bounds.Width,
                    (float)r.Height / bounds.Height);
            }

            Array.Clear(_packingRectangle, 0, rectangles.Length);
            return new Vector2Int((int)bounds.Width, (int)bounds.Height);
        }

        // PORTED_RVA: 0x8c4fc84
        public static Texture2D BakeTextures(List<Texture2D> textures, Span<Rect> uvs, Vector2Int size, TextureFormat preferredFormat = TextureFormat.RGBA32, Compress compress = Compress.None)
        {
            GraphicsFormat format = SystemInfo.GetCompatibleFormat(GraphicsFormatUtility.GetGraphicsFormat(preferredFormat, true), FormatUsage.Render);
            return BakeTextures(textures, uvs, size, format, compress);
        }

        // PORTED_RVA: 0x8c4fd60
        public static Texture2D BakeTextures(List<Texture2D> textures, Span<Rect> uvs, Vector2Int size, GraphicsFormat textureTargetFormat, Compress compress = Compress.None)
        {
            return BakeTextures(textures, uvs, size, textureTargetFormat, TextureProvider, compress);
        }

        // PORTED_RVA: 0x8c4fe00
        public static Texture2D BakeTextures(List<Texture2D> textures, Span<Rect> uvs, Vector2Int size, GraphicsFormat textureTargetFormat, ITextureProvider textureProvider, Compress compress = Compress.None)
        {
            if (textures.Count == 0 || textures.Count != uvs.Length)
            {
                return Texture2D.blackTexture;
            }

            Texture2D result = textureProvider.GetTexture(size.x, size.y, textureTargetFormat);
            RenderTexture rt = RenderTexture.GetTemporary(size.x, size.y, 0, textureTargetFormat);
            using (CommandBuffer cb = new CommandBuffer())
            {
                cb.Blit(Texture2D.blackTexture, rt);
                for (int i = 0; i < textures.Count; i++)
                {
                    Texture2D tex = textures[i];
                    if (tex == null)
                    {
                        continue;
                    }

                    Rect uv = uvs[i];
                    cb.SetGlobalVector(DestinationProperty, new Vector4(uv.x, uv.y, uv.width, uv.height));
                    cb.Blit(tex, rt, AtlasPackerMaterial);
                }

                Graphics.ExecuteCommandBuffer(cb);
                switch (compress)
                {
                    case Compress.None:
                        Graphics.CopyTexture(rt, result);
                        RenderTexture.ReleaseTemporary(rt);
                        break;
                    case Compress.Compress:
                        RenderTexture active = RenderTexture.active;
                        RenderTexture.active = rt;
                        result.ReadPixels(new Rect(0f, 0f, size.x, size.y), 0, 0);
                        RenderTexture.active = active;
                        RenderTexture.ReleaseTemporary(rt);
                        result.Compress(true);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(compress), compress, null);
                }
            }

            return result;
        }
    }
}
