// PORTED_CLASS: Assets.Core.Manager.LoadStepAnalyticsSender
using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Resources;
using Assets.Core.Net;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class LoadStepAnalyticsSender : ILoadStepAnalyticsSender
    {
        private readonly GameManager _manager;
        private readonly IEndpointAnalyticsSender _endpointSender;
        private readonly string _sessionId;
        private readonly string _platform;
        private string _categoryForAnalytics;
        private byte[] _bytes = new byte[5000];
        private readonly CustomStringBuilder _stringBuilder;
        private readonly JsonWriter _writer;

        // PORTED_RVA: 0x5786f80
        public LoadStepAnalyticsSender(GameManager manager, IEndpointAnalyticsSender endpointSender)
        {
            _manager = manager;
            _endpointSender = endpointSender;
            _sessionId = Guid.NewGuid().ToString();
            _platform = Platform.CurrentName;
            _stringBuilder = new CustomStringBuilder(new char[5000]);
            _writer = new JsonWriter(_stringBuilder);
        }

        // PORTED_RVA: 0x5787140
        public void SetCategoryForAnalytics(string categoryForAnalytics)
        {
            _categoryForAnalytics = categoryForAnalytics;
        }

        // PORTED_RVA: 0x5787148
        public void SendLoadStepEvent(string loadStepName, string loadStepDescription, DateTime startLoadStepTime, DateTime endLoadStepTime, string additionalData)
        {
            byte[] data = FillEventInfo(loadStepName, startLoadStepTime, endLoadStepTime, _manager, additionalData);
            _endpointSender.SendEvent(data);
        }

        // PORTED_RVA: 0x578722c
        private byte[] FillEventInfo(string loadStepName, DateTime startLoadStepTime, DateTime endLoadStepTime, GameManager manager, string additionalData)
        {
            _stringBuilder.Clear();
            _writer.WriteDictionaryStart();
            _writer.WriteKeyValue("session_id", _sessionId);
            _writer.NextValue();
            _writer.WriteKeyValue("category", _categoryForAnalytics);
            _writer.NextValue();
            _writer.WriteKeyValue("load_step_id", loadStepName);
            _writer.NextValue();
            _writer.WriteKeyValue("event_time", startLoadStepTime.ToString("o"));
            _writer.NextValue();
            _writer.WriteKeyValue("event_duration", (int)(endLoadStepTime - startLoadStepTime).TotalMilliseconds);
            _writer.NextValue();
            _writer.WriteKeyValue("device_model", SystemInfo.deviceModel);
            _writer.NextValue();
            _writer.WriteKeyValue("platform", _platform);
            _writer.NextValue();
            _writer.WriteKeyValue("gpu_name", SystemInfo.graphicsDeviceName);
            _writer.NextValue();
            _writer.WriteKeyValue("gpu_vendor", SystemInfo.graphicsDeviceVendor);
            _writer.NextValue();
            _writer.WriteKeyValue("memory_size", SystemInfo.systemMemorySize);
            _writer.NextValue();
            _writer.WriteKeyValue("first_launch_ts", GetFirstTimeLaunchTs(manager));
            _writer.NextValue();
            _writer.WriteKeyValue("level", GetLevel(manager));
            _writer.NextValue();
            _writer.WriteKeyValue("devtodev_id", AnalyticsManager.DevToDevDeviceId ?? "");
            _writer.NextValue();
            _writer.WriteKeyValue("custom_id", manager.GameSessionManager?.UidSocket ?? "");
            _writer.NextValue();
            _writer.WriteKeyValue("device_id", manager.Context.AppClientInfo.DeviceId);
            _writer.NextValue();
            _writer.WriteKeyValue("connection_type", ConnectionHelper.GetConnectionType());
            if (!string.IsNullOrEmpty(additionalData))
            {
                _writer.NextValue();
                _writer.WriteKeyValue("additional_data", additionalData);
            }

            _writer.WriteDictionaryEnd();
            CollectionExtension.Clear(_bytes);
            ArrayHelper.ResizeIfNeeded(ref _bytes, _stringBuilder.GetLength());
            _stringBuilder.GetBytes(ref _bytes);
            return _bytes;
        }

        // PORTED_RVA: 0x57879c4
        private string GetFirstTimeLaunchTs(GameManager manager)
        {
            double firstLaunchTs = manager.Player?.FirstLaunchTs ?? 0.0;
            return DateTimeOffset.FromUnixTimeSeconds((long)firstLaunchTs).UtcDateTime.ToString("o");
        }

        // PORTED_RVA: 0x5787ad0
        private int GetLevel(GameManager manager)
        {
            return (manager.Player?.Resources.Get<IExperienceResource>("experience")?.CurrentLevelIndex ?? 0) + 1;
        }
    }
}
