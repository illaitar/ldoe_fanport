// PORTED_CLASS: Utils.CustomLogger
// PORTED_CLASS: Utils.CustomLogger.LoggerMessage
// PORTED_CLASS: Utils.CustomLogger.LoggerChannel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    internal sealed class CustomLogger : global::Utils.IClientCustomLogger, global::LdoeClient.Utils.ICustomLogger
    {
        private class LoggerMessage
        {
            public long Ts;
            public int FrameCount;
            public global::LdoeClient.Utils.LogChannel Channel;
            public string Text;
            public global::UnityEngine.LogType LogType;

            // PORTED_RVA: 0x9e6e134
            public LoggerMessage()
            {
            }
        }

        private class LoggerChannel
        {
            public string HexColor;
            public bool Enabled;

            // PORTED_RVA: 0x9e6d3a8
            public LoggerChannel()
            {
            }
        }

        private readonly global::LdoeClient.Utils.LogChannel _defaultChannel;
        private readonly global::System.Collections.Concurrent.ConcurrentDictionary<global::LdoeClient.Utils.LogChannel, global::Utils.CustomLogger.LoggerChannel> _channels;
        private readonly global::System.Threading.Thread _mainThread;
        private readonly global::System.Collections.Concurrent.ConcurrentQueue<global::System.Action> _deferredActions;
        private bool _isDebug;
        private bool _isDebugWarning;
        private bool _isDebugError;
        private bool _isColored;
        private bool _isProSkin;
        private int _frameCount;

        // PORTED_RVA: 0x9e6cb90
        public CustomLogger()
        {
            _channels = new global::System.Collections.Concurrent.ConcurrentDictionary<global::LdoeClient.Utils.LogChannel, global::Utils.CustomLogger.LoggerChannel>();
            _deferredActions = new global::System.Collections.Concurrent.ConcurrentQueue<global::System.Action>();
            _isProSkin = true;
            _mainThread = global::System.Threading.Thread.CurrentThread;
            RegisterChannels();
        }

        // PORTED_RVA: 0x9e6d118
        public void Reset()
        {
            _isDebug = false;
            _isDebugWarning = false;
            _isDebugError = false;
            _isColored = false;
            _isProSkin = true;
            _frameCount = 0;
            _deferredActions.Clear();
            _channels.Clear();
            RegisterChannels();
        }

        // PORTED_RVA: 0x9e6d1a4
        public void SetIsDebug(bool value)
        {
            _isDebug = value;
        }

        // PORTED_RVA: 0x9e6d1ac
        public void SetIsDebugWarning(bool value)
        {
            _isDebugWarning = value;
        }

        // PORTED_RVA: 0x9e6d1b4
        public void UpdateLogger(int frameCount)
        {
            _frameCount = frameCount;
            while (_deferredActions.TryDequeue(out global::System.Action action))
            {
                action?.Invoke();
            }
        }

        // PORTED_RVA: 0x9e6d244
        public void SetIsDebugError(bool value)
        {
            _isDebugError = value;
        }

        // PORTED_RVA: 0x9e6d24c
        public void SetIsColored(bool value)
        {
            _isColored = value;
        }

        // PORTED_RVA: 0x9e6cc94
        private void RegisterChannels()
        {
            RegisterChannel(global::LdoeClient.Utils.LogChannel.CHEATS, global::UnityEngine.Color.magenta);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.ANALYTICS, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.ANALYTICS_REQUEST, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.START_INFO_FAIL, global::UnityEngine.Color.red);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.MAP_EVENTS_ERROR, global::UnityEngine.Color.red);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SIM_MODEL, global::UnityEngine.Color.green);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SER_MODEL, global::UnityEngine.Color.cyan);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.BATTLE_VIEW, _isProSkin ? new global::UnityEngine.Color(1f, 0.76f, 0.8f, 1f) : global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.BATTLE_CONTROLLERS, _isProSkin ? new global::UnityEngine.Color(0.74f, 0.525f, 0.94f, 1f) : global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.BATTLE_MODELS, _isProSkin ? new global::UnityEngine.Color(0.584f, 0.39f, 0.254f, 1f) : global::UnityEngine.Color.gray);
            global::UnityEngine.Color syncColor = _isProSkin ? new global::UnityEngine.Color(1f, 0.647f, 0f, 1f) : global::UnityEngine.Color.gray;
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_BATTLE_RECEIVE, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_USER_RECEIVE, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_BATTLE_WHOLE, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_USER_WHOLE, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_BATTLE_UPDATE, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_BATTLE_CONNECTION, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.UDP_BTL_CM, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.UDP, syncColor);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.NAV_GRID, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_INIT, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_EXIT, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.CLAN, global::UnityEngine.Color.green);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.PARTY, new global::UnityEngine.Color(0.4f, 0.4f, 1f, 1f));
            RegisterChannel(global::LdoeClient.Utils.LogChannel.TRASH, global::UnityEngine.Color.white);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SPELLS, global::UnityEngine.Color.green);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.CONSOLE, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.RADIATION, _isProSkin ? new global::UnityEngine.Color(0.44f, 1f, 0.74f, 1f) : global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.BATTLE_SESSION, global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.SYNC_MAP, _isProSkin ? new global::UnityEngine.Color(0.44f, 1f, 0.74f, 1f) : global::UnityEngine.Color.gray);
            RegisterChannel(global::LdoeClient.Utils.LogChannel.PRODUCER, global::UnityEngine.Color.cyan, false);
        }

        // PORTED_RVA: 0x9e6d254
        private void RegisterChannel(global::LdoeClient.Utils.LogChannel name, global::UnityEngine.Color color, bool enabled = true)
        {
            _channels[name] = CreateChannel(color, enabled);
        }

        // PORTED_RVA: 0x9e6d2fc
        private global::Utils.CustomLogger.LoggerChannel CreateChannel(global::UnityEngine.Color color, bool enabled = true)
        {
            return new global::Utils.CustomLogger.LoggerChannel
            {
                HexColor = ColorToHex(color),
                Enabled = enabled
            };
        }

        // PORTED_RVA: 0x9e6d4ec
        public void SetEnableChannel(global::LdoeClient.Utils.LogChannel channelName, bool enable)
        {
            GetChannel(channelName).Enabled = enable;
        }

        // PORTED_RVA: 0x9e6d5fc
        public bool IsChannelEnabled(global::LdoeClient.Utils.LogChannel channelName)
        {
            return GetChannel(channelName).Enabled;
        }

        // PORTED_RVA: 0x9e6d618
        public void Log(global::LdoeClient.Utils.LogChannel channelName, object msg)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, msg, channelName);
            }
        }

        // PORTED_RVA: 0x9e6db28
        public void Log(object msg)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, msg, _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6db48
        public void Log(object msg, global::UnityEngine.Object context)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, msg, _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6db68
        public void LogFormat(global::LdoeClient.Utils.LogChannel channelName, string format, params object[] args)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, string.Format(format, args), channelName);
            }
        }

        // PORTED_RVA: 0x9e6dbb4
        public void LogFormat(string format, params object[] args)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, string.Format(format, args), _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6dbc8
        public void LogFormat(global::UnityEngine.Object context, string format, params object[] args)
        {
            if (_isDebug)
            {
                SimpleFormat(global::UnityEngine.LogType.Log, string.Format(format, args), _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6dc14
        public void LogWarning(global::LdoeClient.Utils.LogChannel channelName, object msg)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, msg, channelName);
            }
        }

        // PORTED_RVA: 0x9e6dc30
        public void LogWarning(object msg)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, msg, _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6dc50
        public void LogWarning(object msg, global::UnityEngine.Object context)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, msg, _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6dc70
        public void LogWarningFormat(global::LdoeClient.Utils.LogChannel channelName, string format, params object[] args)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, string.Format(format, args), channelName);
            }
        }

        // PORTED_RVA: 0x9e6dcbc
        public void LogWarningFormat(string format, params object[] args)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, string.Format(format, args), _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6dcd0
        public void LogWarningFormat(global::UnityEngine.Object context, string format, params object[] args)
        {
            if (_isDebugWarning)
            {
                SimpleFormat(global::UnityEngine.LogType.Warning, string.Format(format, args), _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6dd1c
        public void LogError(global::LdoeClient.Utils.LogChannel channelName, object msg)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, msg, channelName);
            }
        }

        // PORTED_RVA: 0x9e6dd38
        public void LogError(object msg)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, msg, _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6dd58
        public void LogError(object msg, global::UnityEngine.Object context)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, msg, _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6dd78
        public void LogErrorFormat(global::LdoeClient.Utils.LogChannel channelName, string format, params object[] args)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, string.Format(format, args), channelName);
            }
        }

        // PORTED_RVA: 0x9e6ddc4
        public void LogErrorFormat(string format, params object[] args)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, string.Format(format, args), _defaultChannel);
            }
        }

        // PORTED_RVA: 0x9e6ddd8
        public void LogErrorFormat(global::UnityEngine.Object context, string format, params object[] args)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Error, string.Format(format, args), _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6de24
        public void LogException(global::System.Exception exception, global::UnityEngine.Object context = default)
        {
            if (_isDebugError)
            {
                ExecuteOrDefer(() => global::UnityEngine.Debug.unityLogger.LogException(exception, context));
            }
        }

        // PORTED_RVA: 0x9e6dfb8
        public void LogAssertion(object message, global::UnityEngine.Object context = default)
        {
            if (_isDebugError)
            {
                SimpleFormat(global::UnityEngine.LogType.Assert, message, _defaultChannel, context);
            }
        }

        // PORTED_RVA: 0x9e6d634
        private void SimpleFormat(global::UnityEngine.LogType logType, object msg, global::LdoeClient.Utils.LogChannel channelName, global::UnityEngine.Object context = default)
        {
            global::Utils.CustomLogger.LoggerChannel channel = GetChannel(channelName);
            if (!channel.Enabled)
            {
                return;
            }
            global::Utils.CustomLogger.LoggerMessage message = CreateMessage(logType, msg, channelName);
            string text;
            if (channelName == _defaultChannel)
            {
                text = message.Text;
            }
            else
            {
                string prefix = _isColored
                    ? string.Concat("<color=", channel.HexColor, ">[", message.Channel.ToString(), "]</color> ")
                    : string.Concat("[", message.Channel.ToString(), "] ");
                global::System.DateTime tsDate = global::System.DateTime.FromBinary(message.Ts);
                global::System.DateTime displayDate = global::Extensions.DateTimeExtension.ConvertFromUnixTimestamp(
                    global::Extensions.TimeExtension.TotalSeconds(tsDate),
                    tsDate.Millisecond);
                string timeInfo = string.Format("<color=#7F7F7F>[{0:HH:mm:ss.fff}] frame: {1}</color> ", displayDate, message.FrameCount);
                text = string.Concat(
                    prefix,
                    message.Text,
                    global::System.Environment.NewLine,
                    timeInfo,
                    global::System.Environment.NewLine);
            }
            ExecuteOrDefer(() => global::UnityEngine.Debug.unityLogger.logHandler.LogFormat(message.LogType, context, "{0}", text));
        }

        // PORTED_RVA: 0x9e6df1c
        private void ExecuteOrDefer(global::System.Action action)
        {
            if (IsMainThread())
            {
                action();
            }
            else
            {
                _deferredActions.Enqueue(action);
            }
        }

        // PORTED_RVA: 0x9e6e0fc
        private bool IsMainThread()
        {
            if (_mainThread == null)
            {
                return true;
            }
            return _mainThread.Equals(global::System.Threading.Thread.CurrentThread);
        }

        // PORTED_RVA: 0x9e6dfe0
        private global::Utils.CustomLogger.LoggerMessage CreateMessage(global::UnityEngine.LogType logType, object msg, global::LdoeClient.Utils.LogChannel channelName)
        {
            return new global::Utils.CustomLogger.LoggerMessage
            {
                Ts = global::System.DateTime.Now.ToBinary(),
                FrameCount = _frameCount,
                Channel = channelName,
                Text = msg?.ToString() ?? "null",
                LogType = logType
            };
        }

        // PORTED_RVA: 0x9e6d510
        private global::Utils.CustomLogger.LoggerChannel GetChannel(global::LdoeClient.Utils.LogChannel channelName)
        {
            return _channels.GetOrAdd(channelName, _ => CreateChannel(global::UnityEngine.Color.white));
        }

        // PORTED_RVA: 0x9e6d3b0
        private string ColorToHex(global::UnityEngine.Color c)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", ToByte(c.r), ToByte(c.g), ToByte(c.b));
        }

        // PORTED_RVA: 0x9e6e13c
        private byte ToByte(float f)
        {
            f = global::UnityEngine.Mathf.Clamp01(f);
            return (byte)(f * 255f);
        }
    }
}
