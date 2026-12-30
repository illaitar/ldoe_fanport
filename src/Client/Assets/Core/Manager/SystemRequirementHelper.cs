using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Kefir;
using UnityEngine;

namespace Assets.Core.Manager
{
    public static class SystemRequirementHelper
    {
        private const int ExtraLowMemorySize = 2300;
        private const int LowMemorySize = 3300;
        private const int HighMemorySize = 6000;
        private const float UltraWideScreenAspectRatioThreshold = 1.8f;

        public static bool IsAndroid()
        {
            return true;
        }

        public static bool IsIos()
        {
            return false;
        }

        private static bool AndroidMemoryValidate()
        {
            return SystemInfo.systemMemorySize >= LowMemorySize;
        }

        private static bool IosMemoryValidate()
        {
            return false;
        }

        public static bool OpenGLESValidate()
        {
            return SystemInfo.graphicsShaderLevel > 44;
        }

        public static bool HighMemory()
        {
            return SystemInfo.systemMemorySize >= HighMemorySize;
        }

        public static bool LowMemory()
        {
            return SystemInfo.systemMemorySize <= LowMemorySize;
        }

        public static DevicePerformanceType GetDeviceType()
        {
            int mem = SystemInfo.systemMemorySize;
            if (mem <= LowMemorySize)
            {
                return DevicePerformanceType.Low;
            }
            if (mem >= HighMemorySize)
            {
                return DevicePerformanceType.High;
            }
            return DevicePerformanceType.Middle;
        }

        public static DeviceRAMType GetDeviceRAMType()
        {
            int mem = SystemInfo.systemMemorySize;
            if (mem <= ExtraLowMemorySize)
            {
                return DeviceRAMType.ExtraLow;
            }
            if (mem <= LowMemorySize)
            {
                return DeviceRAMType.Low;
            }
            if (mem >= HighMemorySize)
            {
                return DeviceRAMType.High;
            }
            return DeviceRAMType.Middle;
        }

        public static int GetDeviceDefaultFps(Player player, References references)
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc
                || Application.platform == RuntimePlatform.IPhonePlayer
                || Application.platform == RuntimePlatform.OSXPlayer
                || Application.platform == RuntimePlatform.OSXEditor
                || Application.platform == RuntimePlatform.WindowsPlayer
                || Application.platform == RuntimePlatform.LinuxPlayer)
            {
                return 120;
            }

            IDictionary<string, object> paramsNode = references.ContentViews["60_fps_settings"].ParamsNode;
            string reqId = paramsNode.GetString("enable_requirement", "false_requirement");
            if (references.Requirements[reqId].Requirement.Check(player, null))
            {
                int highMem = paramsNode.GetInt("android_high_memory_size", 0);
                if (SystemInfo.systemMemorySize >= highMem)
                {
                    string gpuName = SystemInfo.graphicsDeviceName;
                    IList<string> gpus = paramsNode.GetStringList("android_high_level_gpus");
                    if (gpus.Any(gpuFilterName => gpuName.ContainsCaseInsensitive(gpuFilterName)))
                    {
                        return 60;
                    }
                }
            }
            return 30;
        }

        public static int GetAutoQualityLevel()
        {
            int mem = SystemInfo.systemMemorySize;
            if (mem <= LowMemorySize)
            {
                return 0;
            }
            if (mem >= HighMemorySize)
            {
                return 2;
            }
            return 1;
        }

        public static bool IosVersionValidate()
        {
            return false;
        }

        public static bool IosDeviceValidate()
        {
            return false;
        }

        public static bool IsLongScreen()
        {
            return (float)Screen.width / Screen.height > UltraWideScreenAspectRatioThreshold;
        }

        public static bool IsIpadScreen()
        {
            float aspect = (float)Screen.width / Screen.height;
            return aspect > 1.3f && aspect < 1.4f;
        }

        public static bool ForceTouchAvailable()
        {
            return false;
        }

        public static bool Validate()
        {
            return AndroidMemoryValidate() && OpenGLESValidate();
        }

        public static bool BunkerValidate()
        {
            return true;
        }

        public static int GetSDKLevel()
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                return 33;
            }
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                return version.GetStatic<int>("SDK_INT");
            }
        }

        public static bool CanCache(References references)
        {
            IDictionary<string, object> paramsNode = references.ContentViews["content_cache"].ParamsNode;
            if (paramsNode.TryGetValue("cache", out object value))
            {
                return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
            }
            return false;
        }
    }
}
