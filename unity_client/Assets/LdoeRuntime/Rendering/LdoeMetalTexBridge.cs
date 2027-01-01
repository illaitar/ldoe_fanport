using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Native Apple Silicon Metal texture bridge (macOS ARM64 .dylib + iOS ARM64 static .mm):
    /// Decodes HEIC/HEVC-Intra texture bytes via Apple Hardware ImageIO/VideoToolbox
    /// and transcodes directly on GPU via Metal Compute Shader into a native mipmapped
    /// ASTC 4x4/6x6/8x8 MTLTexture exposed to Unity via Texture2D.CreateExternalTexture.
    /// </summary>
    public static class LdoeMetalTexBridge
    {
        public enum GpuFormat : int
        {
            Astc4x4 = 2,
            Astc6x6 = 3,
            Astc8x8 = 4,
        }

        private static bool _initialized;
        private static bool _initFailed;

#if UNITY_IOS && !UNITY_EDITOR
        private const string LibName = "__Internal";
        private const bool PlatformSupported = true;
#elif UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        private const string LibName = "LdoeMetalTex";
        private const bool PlatformSupported = true;
#else
        private const string LibName = "LdoeMetalTex";
        private const bool PlatformSupported = false;
#endif

#if (UNITY_IOS && !UNITY_EDITOR) || UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)]
        private static extern bool LdoeMetalTex_Init(string metalSourcePath);

        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr LdoeMetalTex_DecodeHeicToMetalTexture(
            byte[] heicBytes,
            int heicLength,
            int fmt,
            int generateMipmaps,
            int flipVertical,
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
            if (_initFailed || !PlatformSupported) return false;
#if (UNITY_IOS && !UNITY_EDITOR) || UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            try
            {
                _initialized = LdoeMetalTex_Init(null);
                if (!_initialized) _initFailed = true;
            }
            catch (Exception ex)
            {
                _initFailed = true;
                Debug.LogWarning("[LdoeMetalTexBridge] Native Metal plugin unavailable: " + ex.Message);
                _initialized = false;
            }
#endif
            return _initialized;
        }

        public static Texture2D LoadHeicTexture(
            byte[] heicBytes,
            GpuFormat format,
            bool generateMipmaps,
            bool flipVertical,
            out double decodeMs,
            out double gpuMs,
            out IntPtr nativeMetalTexture)
        {
            return LoadHeicTexture(
                heicBytes,
                heicBytes != null ? heicBytes.Length : 0,
                format,
                generateMipmaps,
                flipVertical,
                out decodeMs,
                out gpuMs,
                out nativeMetalTexture);
        }

        public static Texture2D LoadHeicTexture(
            byte[] heicBytes,
            int heicLength,
            GpuFormat format,
            bool generateMipmaps,
            bool flipVertical,
            out double decodeMs,
            out double gpuMs,
            out IntPtr nativeMetalTexture)
        {
            decodeMs = 0;
            gpuMs = 0;
            nativeMetalTexture = IntPtr.Zero;
            if (heicBytes == null || heicLength <= 0 || heicLength > heicBytes.Length || !EnsureInitialized())
            {
                return null;
            }

#if (UNITY_IOS && !UNITY_EDITOR) || UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            IntPtr mtlPtr = LdoeMetalTex_DecodeHeicToMetalTexture(
                heicBytes,
                heicLength,
                (int)format,
                generateMipmaps ? 1 : 0,
                flipVertical ? 1 : 0,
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
                GpuFormat.Astc4x4 => TextureFormat.ASTC_4x4,
                GpuFormat.Astc6x6 => TextureFormat.ASTC_6x6,
                GpuFormat.Astc8x8 => TextureFormat.ASTC_8x8,
                _ => TextureFormat.ASTC_4x4,
            };

            nativeMetalTexture = mtlPtr;
            // linear=false (Gamma-compatible wrapper; underlying MTLTexture is ASTC_*_LDR passthrough)
            return Texture2D.CreateExternalTexture(w, h, unityFmt, generateMipmaps, false, mtlPtr);
#else
            return null;
#endif
        }

        public static void ReleaseNativeTexture(IntPtr nativeMetalTexture)
        {
#if (UNITY_IOS && !UNITY_EDITOR) || UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            if (nativeMetalTexture != IntPtr.Zero)
            {
                LdoeMetalTex_ReleaseMetalTexture(nativeMetalTexture);
            }
#endif
        }
    }
}
