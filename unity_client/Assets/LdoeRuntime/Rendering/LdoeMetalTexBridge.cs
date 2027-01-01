using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Native Apple Silicon Metal texture bridge:
    /// Decodes HEIC/HEVC-Intra texture bytes via Apple Hardware ImageIO/VideoToolbox
    /// and transcodes directly on GPU via Metal Compute Shader into a native hardware
    /// ASTC 4x4/6x6/8x8 or BC1/BC3 MTLTexture exposed to Unity via CreateExternalTexture.
    /// </summary>
    public static class LdoeMetalTexBridge
    {
        public enum GpuFormat : int
        {
            BC1 = 0,
            BC3 = 1,
            Astc4x4 = 2,
            Astc6x6 = 3,
            Astc8x8 = 4,
        }

        private static bool _initialized;

#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        private const string LibName = "LdoeMetalTex";

        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)]
        private static extern bool LdoeMetalTex_Init(string metalSourcePath);

        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr LdoeMetalTex_DecodeHeicToMetalTexture(
            byte[] heicBytes,
            int heicLength,
            int fmt,
            out int outWidth,
            out int outHeight,
            out double outDecodeMs,
            out double outGpuMs);

        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)]
        private static extern void LdoeMetalTex_ReleaseMetalTexture(IntPtr ptr);
#endif

        public static bool EnsureInitialized()
        {
            if (_initialized) return true;
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            try
            {
                _initialized = LdoeMetalTex_Init(null);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[LdoeMetalTexBridge] Native plugin init failed: " + ex.Message);
                _initialized = false;
            }
#endif
            return _initialized;
        }

        public static Texture2D LoadHeicTexture(
            byte[] heicBytes,
            GpuFormat format,
            out double decodeMs,
            out double gpuMs,
            out IntPtr nativeMetalTexture)
        {
            decodeMs = 0;
            gpuMs = 0;
            nativeMetalTexture = IntPtr.Zero;
            if (heicBytes == null || heicBytes.Length == 0 || !EnsureInitialized())
            {
                return null;
            }

#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            IntPtr mtlPtr = LdoeMetalTex_DecodeHeicToMetalTexture(
                heicBytes,
                heicBytes.Length,
                (int)format,
                out int w,
                out int h,
                out decodeMs,
                out gpuMs);
            if (mtlPtr == IntPtr.Zero || w <= 0 || h <= 0)
            {
                return null;
            }

            TextureFormat unityFmt = format switch
            {
                GpuFormat.BC1 => TextureFormat.DXT1,
                GpuFormat.BC3 => TextureFormat.DXT5,
                GpuFormat.Astc4x4 => TextureFormat.ASTC_4x4,
                GpuFormat.Astc6x6 => TextureFormat.ASTC_6x6,
                GpuFormat.Astc8x8 => TextureFormat.ASTC_8x8,
                _ => TextureFormat.ASTC_4x4,
            };

            nativeMetalTexture = mtlPtr;
            return Texture2D.CreateExternalTexture(w, h, unityFmt, false, false, mtlPtr);
#else
            return null;
#endif
        }

        public static void ReleaseNativeTexture(IntPtr nativeMetalTexture)
        {
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            if (nativeMetalTexture != IntPtr.Zero)
            {
                LdoeMetalTex_ReleaseMetalTexture(nativeMetalTexture);
            }
#endif
        }
    }
}
