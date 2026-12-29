// PORTED_CLASS: Client.Utils.GraphicsStartupDiagnostics
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using fastJSON;
using UnityEngine;
using UnityEngine.Rendering;

namespace Client.Utils
{
    public static class GraphicsStartupDiagnostics
    {
        private static bool _tracked;

        // PORTED_RVA: 0x48e0900
        public static void TrackOnce(AnalyticsManager analyticsManager)
        {
            if (_tracked)
            {
                return;
            }
            try
            {
                Dictionary<string, object> fields = Collect();
                analyticsManager.CustomTrack(true, false, "graphics_startup_init", "", "", 1, "", fields);
                _tracked = true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        // PORTED_RVA: 0x48e0a68
        public static Dictionary<string, object> Collect()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("unity_gpu_api", SystemInfo.graphicsDeviceType.ToString());
            dictionary.Add("graphics_diagnostics_schema_version", 1);
            dictionary.Add("startup_stage", "analytics_ready");
            dictionary.Add("startup_elapsed_seconds", Time.realtimeSinceStartupAsDouble);
            dictionary.Add("startup_frame", Time.frameCount);
            dictionary.Add("unity_version", Application.unityVersion);
            dictionary.Add("app_version", Application.version);
            dictionary.Add("app_identifier", Application.identifier);
            dictionary.Add("runtime_platform", Application.platform.ToString());
            dictionary.Add("is_editor", Application.isEditor);
            dictionary.Add("is_debug_build", Debug.isDebugBuild);
            dictionary.Add("process_is_64_bit", Environment.Is64BitProcess);
            dictionary.Add("device_model", SystemInfo.deviceModel);
            dictionary.Add("device_type", SystemInfo.deviceType.ToString());
            dictionary.Add("operating_system", SystemInfo.operatingSystem);
            dictionary.Add("cpu_type", SystemInfo.processorType);
            dictionary.Add("cpu_count", SystemInfo.processorCount);
            dictionary.Add("cpu_frequency_mhz", SystemInfo.processorFrequency);
            dictionary.Add("system_memory_mb", SystemInfo.systemMemorySize);
            dictionary.Add("graphics_api", SystemInfo.graphicsDeviceType.ToString());
            dictionary.Add("graphics_device_name", SystemInfo.graphicsDeviceName);
            dictionary.Add("graphics_device_vendor", SystemInfo.graphicsDeviceVendor);
            dictionary.Add("graphics_device_id", SystemInfo.graphicsDeviceID);
            dictionary.Add("graphics_device_vendor_id", SystemInfo.graphicsDeviceVendorID);
            dictionary.Add("graphics_device_version", SystemInfo.graphicsDeviceVersion);
            dictionary.Add("graphics_memory_mb", SystemInfo.graphicsMemorySize);
            dictionary.Add("graphics_shader_level", SystemInfo.graphicsShaderLevel);
            dictionary.Add("graphics_multithreaded", SystemInfo.graphicsMultiThreaded);
            dictionary.Add("graphics_rendering_threading_mode", SystemInfo.renderingThreadingMode.ToString());
            dictionary.Add("supports_compute_shaders", SystemInfo.supportsComputeShaders);
            dictionary.Add("supports_instancing", SystemInfo.supportsInstancing);
            dictionary.Add("max_texture_size", SystemInfo.maxTextureSize);
            dictionary.Add("render_pipeline", (GraphicsSettings.currentRenderPipeline == null) ? "BuiltIn" : GraphicsSettings.currentRenderPipeline.GetType().FullName);
            dictionary.Add("quality_level", QualitySettings.GetQualityLevel());
            dictionary.Add("active_color_space", QualitySettings.activeColorSpace.ToString());
            dictionary.Add("screen_width", Screen.width);
            dictionary.Add("screen_height", Screen.height);
            dictionary.Add("screen_dpi", Screen.dpi);
            dictionary.Add("target_frame_rate", Application.targetFrameRate);
            dictionary.Add("v_sync_count", QualitySettings.vSyncCount);
            if (Application.platform == RuntimePlatform.Android)
            {
                try
                {
                    using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    {
                        using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
                        {
                            string json = androidJavaObject.Call<string>("getGraphicsStartupDiagnostics", Array.Empty<object>());
                            IDictionary<string, object> dictionary2 = (IDictionary<string, object>)JSON.Parse(json, false);
                            foreach (KeyValuePair<string, object> item in dictionary2)
                            {
                                dictionary[item.Key] = item.Value;
                            }
                            if (dictionary.TryGetValue("vkquality_recommendation", out object value) && value != null)
                            {
                                dictionary["vkquality_recommendation_name"] = GetRecommendationName(Convert.ToInt32(value));
                            }
                            if (dictionary.TryGetValue("vkquality_init_result", out object value2) && value2 != null)
                            {
                                dictionary["vkquality_init_result_name"] = GetInitializationResultName(Convert.ToInt32(value2));
                            }
                            bool flag = dictionary.TryGetValue("requested_graphics_api", out object value3) && string.Equals(value3 as string, SystemInfo.graphicsDeviceType.ToString(), StringComparison.Ordinal);
                            dictionary["requested_graphics_api_matches_actual"] = flag;
                        }
                    }
                }
                catch (Exception ex)
                {
                    dictionary["android_diagnostics_status"] = "bridge_error";
                    dictionary["android_diagnostics_error"] = ex.GetType().Name + ": " + ex.Message;
                }
            }
            return dictionary;
        }

        // PORTED_RVA: 0x48e2054
        private static string GetRecommendationName(int recommendation)
        {
            switch (recommendation)
            {
                case -2:
                    return "not_ready";
                case -1:
                    return "error_not_initialized";
                case 0:
                    return "vulkan_device_match";
                case 1:
                    return "vulkan_prediction_match";
                case 2:
                    return "vulkan_future_android";
                case 3:
                    return "gles_old_device";
                case 4:
                    return "gles_old_driver";
                case 5:
                    return "gles_no_device_match";
                case 6:
                    return "gles_prediction_match";
                default:
                    return "unknown";
            }
        }

        // PORTED_RVA: 0x48e2120
        private static string GetInitializationResultName(int result)
        {
            switch (result)
            {
                case -5:
                    return "missing_data_file";
                case -4:
                    return "invalid_data_file";
                case -3:
                    return "invalid_data_version";
                case -2:
                    return "no_vulkan";
                case -1:
                    return "initialization_failure";
                case 0:
                    return "success";
                default:
                    return "unknown";
            }
        }
    }
}
