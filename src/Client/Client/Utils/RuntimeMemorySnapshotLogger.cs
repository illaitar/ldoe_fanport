// PORTED_CLASS: Client.Utils.RuntimeMemorySnapshotLogger
using System;
using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace Client.Utils
{
    public static class RuntimeMemorySnapshotLogger
    {
        private struct TopObjectEntry
        {
            public global::UnityEngine.Object Object;
            public long SizeBytes;
        }

        private const string ReportPrefix = "[MEMORY_REPORT]";
        private const int MaxCachedBuilderCapacity = 262144;

        [ThreadStatic]
        private static StringBuilder _cachedBuilder;

        // PORTED_RVA: 0x48e21c8
        public static string LogDetailedRuntimeMemory(string tag = default, bool includeObjectBreakdown = true, int topAssetsPerCategory = 12, bool oneLineSummaryOnly = false)
        {
            if (topAssetsPerCategory < 1)
            {
                topAssetsPerCategory = 1;
            }
            if (oneLineSummaryOnly)
            {
                StringBuilder stringBuilder = AcquireBuilder(512);
                BuildOneLineMemorySummary(stringBuilder, tag);
                return ReleaseBuilder(stringBuilder);
            }
            StringBuilder stringBuilder2 = AcquireBuilder(65536);
            AppendHeader(stringBuilder2, tag);
            AppendEnvironmentInfo(stringBuilder2);
            AppendCoreMemoryStats(stringBuilder2);
            AppendProcessStats(stringBuilder2);
            if (includeObjectBreakdown)
            {
                AppendObjectBreakdown(stringBuilder2, topAssetsPerCategory);
            }
            return ReleaseBuilder(stringBuilder2);
        }

        // PORTED_RVA: 0x48e2250
        private static StringBuilder AcquireBuilder(int capacity)
        {
            StringBuilder cachedBuilder = _cachedBuilder;
            if (cachedBuilder != null)
            {
                _cachedBuilder = null;
                cachedBuilder.Clear();
                if (cachedBuilder.Capacity < capacity)
                {
                    cachedBuilder.Capacity = capacity;
                }
                return cachedBuilder;
            }
            return new StringBuilder(capacity);
        }

        // PORTED_RVA: 0x48e25f4
        private static string ReleaseBuilder(StringBuilder builder)
        {
            string result = builder.ToString();
            if (builder.Capacity <= MaxCachedBuilderCapacity)
            {
                _cachedBuilder = builder;
            }
            return result;
        }

        // PORTED_RVA: 0x48e2320
        private static void BuildOneLineMemorySummary(StringBuilder sb, string tag)
        {
            long totalReservedMemoryLong = Profiler.GetTotalReservedMemoryLong();
            long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
            long totalUnusedReservedMemoryLong = Profiler.GetTotalUnusedReservedMemoryLong();
            long monoHeapSizeLong = Profiler.GetMonoHeapSizeLong();
            long monoUsedSizeLong = Profiler.GetMonoUsedSizeLong();
            long allocatedMemoryForGraphicsDriver = Profiler.GetAllocatedMemoryForGraphicsDriver();
            long value = Math.Max(0L, totalAllocatedMemoryLong - monoUsedSizeLong);
            long value2 = Math.Max(0L, totalReservedMemoryLong - monoHeapSizeLong);
            sb.Append(ReportPrefix).Append(' ');
            if (!string.IsNullOrEmpty(tag))
            {
                sb.Append("tag=").Append(tag).Append(" | ");
            }
            AppendOneLineBytesField(sb, "reserved", totalReservedMemoryLong, true);
            AppendOneLineBytesField(sb, "allocated", totalAllocatedMemoryLong, false);
            AppendOneLineBytesField(sb, "unusedReserved", totalUnusedReservedMemoryLong, false);
            AppendOneLineBytesField(sb, "monoUsed", monoUsedSizeLong, false);
            AppendOneLineBytesField(sb, "monoHeap", monoHeapSizeLong, false);
            AppendOneLineBytesField(sb, "nativeAlloc~", value, false);
            AppendOneLineBytesField(sb, "nativeReserved~", value2, false);
            AppendOneLineBytesField(sb, "gfx", allocatedMemoryForGraphicsDriver, false);
        }

        // PORTED_RVA: 0x48e2684
        private static void AppendHeader(StringBuilder sb, string tag)
        {
            AppendLine(sb, "==================================================");
            AppendValueLine(sb, "Runtime Memory Report");
            AppendValueLine(sb, "UTC", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture));
            AppendValueLine(sb, "Frame", Time.frameCount);
            AppendValueLine(sb, "TimeSinceStartup", Time.realtimeSinceStartup.ToString("F3", CultureInfo.InvariantCulture) + "s");
            if (!string.IsNullOrEmpty(tag))
            {
                AppendValueLine(sb, "Tag", tag);
            }
            AppendLine(sb, "==================================================");
        }

        // PORTED_RVA: 0x48e28bc
        private static void AppendEnvironmentInfo(StringBuilder sb)
        {
            AppendValueLine(sb, "[Environment]");
            AppendValueLine(sb, "UnityVersion", Application.unityVersion);
            AppendValueLine(sb, "Platform", Application.platform.ToString());
            AppendValueLine(sb, "IsEditor", Application.isEditor);
            AppendValueLine(sb, "DeviceModel", SystemInfo.deviceModel);
            AppendValueLine(sb, "DeviceType", SystemInfo.deviceType.ToString());
            AppendValueLine(sb, "OperatingSystem", SystemInfo.operatingSystem);
            AppendValueLine(sb, "CPU", SystemInfo.processorType + " (" + SystemInfo.processorCount + " cores)");
            AppendValueLine(sb, "SystemMemory", SystemInfo.systemMemorySize + " MB");
            AppendValueLine(sb, "GPU", SystemInfo.graphicsDeviceName + " / " + SystemInfo.graphicsDeviceType.ToString());
            AppendValueLine(sb, "GraphicsMemory", SystemInfo.graphicsMemorySize + " MB");
            int sceneCount = SceneManager.sceneCount;
            Scene activeScene = SceneManager.GetActiveScene();
            AppendValueLine(sb, "LoadedScenes", sceneCount);
            for (int i = 0; i < sceneCount; i++)
            {
                Scene sceneAt = SceneManager.GetSceneAt(i);
                bool flag = sceneAt == activeScene;
                sb.Append(ReportPrefix).Append("   - ").Append(sceneAt.name).Append(" (loaded=").Append(sceneAt.isLoaded ? "true" : "false").Append(')');
                if (flag)
                {
                    sb.Append(" [active]");
                }
                sb.AppendLine();
            }
        }

        // PORTED_RVA: 0x48e2e5c
        private static void AppendCoreMemoryStats(StringBuilder sb)
        {
            long totalReservedMemoryLong = Profiler.GetTotalReservedMemoryLong();
            long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
            long totalUnusedReservedMemoryLong = Profiler.GetTotalUnusedReservedMemoryLong();
            long monoHeapSizeLong = Profiler.GetMonoHeapSizeLong();
            long monoUsedSizeLong = Profiler.GetMonoUsedSizeLong();
            long totalMemory = GC.GetTotalMemory(false);
            long allocatedMemoryForGraphicsDriver = Profiler.GetAllocatedMemoryForGraphicsDriver();
            long num = Math.Max(0L, monoHeapSizeLong - monoUsedSizeLong);
            long bytes = Math.Max(0L, totalAllocatedMemoryLong - monoUsedSizeLong);
            long bytes2 = Math.Max(0L, totalReservedMemoryLong - monoHeapSizeLong);
            long bytes3 = Math.Max(0L, totalUnusedReservedMemoryLong - num);
            AppendValueLine(sb, "[Core Memory]");
            AppendMemoryLine(sb, "TotalReserved", totalReservedMemoryLong);
            AppendMemoryLine(sb, "TotalAllocated", totalAllocatedMemoryLong);
            AppendMemoryLine(sb, "TotalUnusedReserved", totalUnusedReservedMemoryLong);
            AppendMemoryLine(sb, "ReservedHeadroom(Reserved-Allocated)", Math.Max(0L, totalReservedMemoryLong - totalAllocatedMemoryLong));
            AppendMemoryLine(sb, "MonoHeapReserved", monoHeapSizeLong);
            AppendMemoryLine(sb, "MonoUsed", monoUsedSizeLong);
            AppendMemoryLine(sb, "MonoFree", num);
            AppendMemoryLine(sb, "GC.GetTotalMemory", totalMemory);
            AppendMemoryLine(sb, "GraphicsDriverAllocated", allocatedMemoryForGraphicsDriver);
            AppendValueLine(sb, "[Derived Native Approximation]");
            AppendMemoryLine(sb, "NativeAllocatedApprox", bytes);
            AppendMemoryLine(sb, "NativeReservedApprox", bytes2);
            AppendMemoryLine(sb, "NativeUnusedReservedApprox", bytes3);
            AppendValueLine(sb, "Note", "native approximation = Unity totals - managed heap values");
        }

        // PORTED_RVA: 0x48e31dc
        private static void AppendProcessStats(StringBuilder sb)
        {
            AppendValueLine(sb, "[Process Memory]");
            try
            {
                using (Process currentProcess = Process.GetCurrentProcess())
                {
                    AppendMemoryLine(sb, "WorkingSet", currentProcess.WorkingSet64);
                    AppendMemoryLine(sb, "PrivateMemory", currentProcess.PrivateMemorySize64);
                    AppendMemoryLine(sb, "PagedMemory", currentProcess.PagedMemorySize64);
                    AppendMemoryLine(sb, "VirtualMemory", currentProcess.VirtualMemorySize64);
                }
            }
            catch (Exception ex)
            {
                AppendValueLine(sb, "Process memory unavailable: " + ex.GetType().Name + " (" + ex.Message + ")");
            }
        }

        // PORTED_RVA: 0x48e3584
        private static void AppendObjectBreakdown(StringBuilder sb, int topAssetsPerCategory)
        {
            AppendValueLine(sb, "[Loaded Objects Breakdown]");
            AppendValueLine(sb, "This part is expensive and intended for diagnostics only.");
            AppendObjectTypeBreakdown<Texture2D>(sb, "Texture2D", topAssetsPerCategory);
            AppendObjectTypeBreakdown<RenderTexture>(sb, "RenderTexture", topAssetsPerCategory);
            AppendObjectTypeBreakdown<Mesh>(sb, "Mesh", topAssetsPerCategory);
            AppendObjectTypeBreakdown<Material>(sb, "Material", topAssetsPerCategory);
            AppendObjectTypeBreakdown<Shader>(sb, "Shader", topAssetsPerCategory);
            AppendObjectTypeBreakdown<AudioClip>(sb, "AudioClip", topAssetsPerCategory);
            AppendObjectTypeBreakdown<AnimationClip>(sb, "AnimationClip", topAssetsPerCategory);
            AppendObjectTypeBreakdown<RuntimeAnimatorController>(sb, "RuntimeAnimatorController", topAssetsPerCategory);
            AppendObjectTypeBreakdown<Sprite>(sb, "Sprite", topAssetsPerCategory);
            AppendObjectTypeBreakdown<Font>(sb, "Font", topAssetsPerCategory);
            AppendObjectTypeBreakdown<TextAsset>(sb, "TextAsset", topAssetsPerCategory);
            AppendObjectTypeBreakdown<GameObject>(sb, "GameObject", topAssetsPerCategory);
        }

        // PORTED_RVA: 0x684a158
        private static void AppendObjectTypeBreakdown<T>(StringBuilder sb, string typeName, int topAssetsPerCategory) where T : global::UnityEngine.Object
        {
            T[] array = Resources.FindObjectsOfTypeAll<T>();
            if (array == null || array.Length == 0)
            {
                sb.Append(ReportPrefix).Append(' ').Append(typeName).Append(": count=0, total=0 B").AppendLine();
                return;
            }
            TopObjectEntry[] array2 = ArrayPool<TopObjectEntry>.Shared.Rent(topAssetsPerCategory);
            int count = 0;
            try
            {
                long num = 0L;
                int num2 = 0;
                long num3 = 0L;
                global::UnityEngine.Object @object = null;
                for (int i = 0; i < array.Length; i++)
                {
                    T val = array[i];
                    if (val == null)
                    {
                        continue;
                    }
                    long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong(val);
                    if (runtimeMemorySizeLong >= 0L)
                    {
                        if (runtimeMemorySizeLong > num3)
                        {
                            num3 = runtimeMemorySizeLong;
                            @object = val;
                        }
                        TryInsertTopEntry(array2, ref count, topAssetsPerCategory, val, runtimeMemorySizeLong);
                        num += runtimeMemorySizeLong;
                        num2++;
                    }
                }
                long bytes = (num2 > 0) ? (num / num2) : 0L;
                sb.Append(ReportPrefix).Append(' ').Append(typeName).Append(": count=").Append(num2).Append(", total=");
                AppendBytes(sb, num);
                sb.Append(", avg=");
                AppendBytes(sb, bytes);
                sb.Append(", largest=");
                AppendBytes(sb, num3);
                sb.Append(" [");
                if (@object != null)
                {
                    sb.Append(BuildObjectLabel(@object));
                }
                else
                {
                    sb.Append("-");
                }
                sb.Append(']').AppendLine();
                for (int j = 0; j < count; j++)
                {
                    TopObjectEntry topObjectEntry = array2[j];
                    sb.Append(ReportPrefix).Append("   #").Append(j + 1).Append(' ');
                    AppendBytes(sb, topObjectEntry.SizeBytes);
                    sb.Append(" | ").Append(BuildObjectLabel(topObjectEntry.Object)).AppendLine();
                }
            }
            finally
            {
                for (int k = 0; k < count; k++)
                {
                    array2[k].Object = null;
                    array2[k].SizeBytes = 0L;
                }
                ArrayPool<TopObjectEntry>.Shared.Return(array2, false);
            }
        }

        // PORTED_RVA: 0x48e3dc4
        private static void TryInsertTopEntry(TopObjectEntry[] entries, ref int count, int capacity, global::UnityEngine.Object obj, long sizeBytes)
        {
            for (int i = 0; i < count; i++)
            {
                if (sizeBytes > entries[i].SizeBytes)
                {
                    int num = (count < capacity) ? count : (capacity - 1);
                    for (int j = num; j > i; j--)
                    {
                        entries[j] = entries[j - 1];
                    }
                    entries[i].Object = obj;
                    entries[i].SizeBytes = sizeBytes;
                    if (count < capacity)
                    {
                        count++;
                    }
                    return;
                }
            }
            if (count < capacity)
            {
                entries[count].Object = obj;
                entries[count].SizeBytes = sizeBytes;
                count++;
            }
        }

        // PORTED_RVA: 0x48e3f48
        private static string BuildObjectLabel(global::UnityEngine.Object obj)
        {
            if (obj == null)
            {
                return "<null>";
            }
            string text = string.IsNullOrEmpty(obj.name) ? "<unnamed>" : obj.name;
            string name = obj.GetType().Name;
            if (obj is Component component && component.gameObject != null)
            {
                return text + " [" + name + "] scene=" + component.gameObject.scene.name;
            }
            if (obj is GameObject gameObject)
            {
                return text + " [GameObject] scene=" + gameObject.scene.name;
            }
            return text + " [" + name + "]";
        }

        // PORTED_RVA: 0x48e38e0
        private static void AppendOneLineBytesField(StringBuilder sb, string key, long value, bool isFirst)
        {
            if (!isFirst)
            {
                sb.Append(" | ");
            }
            sb.Append(key).Append('=');
            AppendBytes(sb, value);
        }

        // PORTED_RVA: 0x48e3d04
        private static void AppendMemoryLine(StringBuilder sb, string key, long bytes)
        {
            sb.Append(ReportPrefix).Append(' ').Append(key).Append(": ");
            AppendBytes(sb, bytes);
            sb.AppendLine();
        }

        // PORTED_RVA: 0x48e3980
        private static void AppendLine(StringBuilder sb, string text)
        {
            sb.Append(ReportPrefix).Append(' ').Append(text).AppendLine();
        }

        // PORTED_RVA: 0x48e3a04
        private static void AppendValueLine(StringBuilder sb, string text)
        {
            sb.Append(ReportPrefix).Append(' ').Append(text).AppendLine();
        }

        // PORTED_RVA: 0x48e3a88
        private static void AppendValueLine(StringBuilder sb, string key, string value)
        {
            sb.Append(ReportPrefix).Append(' ').Append(key).Append(": ").Append(value).AppendLine();
        }

        // PORTED_RVA: 0x48e3b4c
        private static void AppendValueLine(StringBuilder sb, string key, int value)
        {
            sb.Append(ReportPrefix).Append(' ').Append(key).Append(": ").Append(value).AppendLine();
        }

        // PORTED_RVA: 0x48e3c10
        private static void AppendValueLine(StringBuilder sb, string key, bool value)
        {
            sb.Append(ReportPrefix).Append(' ').Append(key).Append(": ").Append(value ? "true" : "false").AppendLine();
        }

        // PORTED_RVA: 0x48e4280
        private static void AppendBytes(StringBuilder sb, long bytes)
        {
            if (bytes < 0L)
            {
                sb.Append("n/a");
                return;
            }
            if (bytes < 1024L)
            {
                sb.Append(bytes).Append(" B");
                return;
            }
            if (bytes < 1048576L)
            {
                sb.Append((bytes / 1024.0).ToString("F2", CultureInfo.InvariantCulture)).Append(" KB");
                return;
            }
            if (bytes < 1073741824L)
            {
                sb.Append((bytes / 1048576.0).ToString("F2", CultureInfo.InvariantCulture)).Append(" MB");
                return;
            }
            if (bytes < 1099511627776L)
            {
                sb.Append((bytes / 1073741824.0).ToString("F2", CultureInfo.InvariantCulture)).Append(" GB");
                return;
            }
            sb.Append((bytes / 1099511627776.0).ToString("F2", CultureInfo.InvariantCulture)).Append(" TB");
        }
    }
}
