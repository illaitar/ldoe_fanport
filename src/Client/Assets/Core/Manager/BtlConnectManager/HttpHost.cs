using System;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Sync.Utils;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Http.Protocol;
using Framework.Legacy.Http.Transport;
using LdoeClient.Network;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class HttpHost : IHttpHost
    {
        private readonly IAnalyticsManager _analyticsManager;
        private readonly NetworkLogsManager _networkLogsManager;
        private readonly IHttpProtocol _httpProtocol;
        private readonly LogCounter _generateCounter;
        private readonly LogCounter _channelCounter;

        public event Action<string, IValue> RegisterCompleted;
        public event Action<string, int, string> ChannelCompleted;
        public event Action<string> Closed;
        public event Action<int> LogGenerated;
        public event Action<int> LogChannel;

        public HttpHost(
            IAnalyticsManager analyticsManager,
            NetworkLogsManager networkLogsManager,
            string url,
            MonoBehaviour monoBehaviour,
            int timeout,
            NetworkContext networkContext)
        {
            _analyticsManager = analyticsManager;
            _networkLogsManager = networkLogsManager;
            UnityHttpTransport httpTransport = new UnityHttpTransport(monoBehaviour, url, timeout);
            _httpProtocol = BuildHttpProtocol(httpTransport, networkContext);
            _generateCounter = new LogCounter(CallLogGenerated);
            _channelCounter = new LogCounter(CallLogChannel);
        }

        public async void Generate()
        {
            _generateCounter.Inc();
            _analyticsManager.SendHttpTrack("generate", "send");
            IEither<string, ValueTuple<string, string>> result = await _httpProtocol.Generate();
            if (result.IsLeft)
            {
                _analyticsManager.SendHttpTrackResult("generate", "fail", result.AsLeft);
                CategoryHttpFail("generate", result.AsLeft);
                return;
            }

            _analyticsManager.SendHttpTrack("generate", "ack");
            _generateCounter.Call();
            ValueTuple<string, string> pair = result.AsRight;
            if (!string.IsNullOrEmpty(pair.Item1) && !string.IsNullOrEmpty(pair.Item2))
            {
                RegisterCompleted?.Invoke(pair.Item1, ConvertFromBtlToClient(pair.Item2));
            }
            else
            {
                CategoryHttpFail("register", "invalid_uid_token");
            }
        }

        public async void Channel(string uid, IValue auth)
        {
            string btlToken = ConvertFromClientToBtl(auth);
            _channelCounter.Inc();
            _analyticsManager.SendHttpTrack("channel", "send");
            _networkLogsManager.Send("authorize", uid);
            IEither<string, ValueTuple<string, int, string>> result = await _httpProtocol.Channel(uid, btlToken);
            if (result.IsLeft)
            {
                _analyticsManager.SendHttpTrackResult("channel", "fail", result.AsLeft);
                CategoryHttpFail("channel", result.AsLeft);
                return;
            }

            _channelCounter.Call();
            ValueTuple<string, int, string> channel = result.AsRight;
            if (!string.IsNullOrEmpty(channel.Item1) && channel.Item2 != -1 && !string.IsNullOrEmpty(channel.Item3))
            {
                _analyticsManager.SendHttpTrack("channel", "ack");
                CrashlyticsManager.LogCustom(string.Format("[http_host] Channel completed host={0} port={1}", channel.Item1, channel.Item2));
                ChannelCompleted?.Invoke(channel.Item1, channel.Item2, channel.Item3);
            }
            else
            {
                _analyticsManager.SendHttpTrackResult("channel", "fail", "invalid_host");
                CategoryHttpFail(
                    "channel_complete",
                    string.Format("invalid_host:{0}:{1}_token:{2}", channel.Item1, channel.Item2, channel.Item3));
            }
        }

        private void CategoryHttpFail(string category, string reason)
        {
            string message = "$[http_host] " + ("HttpHost.Fail, category " + category + ", reason " + reason);
            CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
            AnalyticsManager.TrackClientError("http_btl::" + category + "::" + reason, reason);
            Closed?.Invoke(reason);
        }

        private IValue ConvertFromBtlToClient(string token)
        {
            return new EtfDecoder().Decode(Convert.FromBase64String(token));
        }

        private string ConvertFromClientToBtl(IValue value)
        {
            return Convert.ToBase64String(new EtfEncoder().Encode(value));
        }

        private void CallLogGenerated(int count)
        {
            LogGenerated?.Invoke(count);
        }

        private void CallLogChannel(int count)
        {
            LogChannel?.Invoke(count);
        }

        private static IHttpProtocol BuildHttpProtocol(IHttpTransport httpTransport, NetworkContext networkContext)
        {
            return new HttpProtocol(httpTransport, new JsonDecoder());
        }

        public void Update()
        {
        }

        public void Dispose()
        {
        }
    }
}
