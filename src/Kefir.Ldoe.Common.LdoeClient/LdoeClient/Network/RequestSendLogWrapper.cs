// PORTED_CLASS: LdoeClient.Network.RequestSendLogWrapper
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Utils;

namespace LdoeClient.Network
{
    public class RequestSendLogWrapper
    {
        private readonly IUdpHost _udpHost;
        private readonly List<string> _expectedErrors;
        private readonly ICallbacks _callbacks;
        private string _lastSentMessageName;
        private ICallbacks _lastCallbacks;

        // PORTED_RVA: 0x89419ec
        public RequestSendLogWrapper(IUdpHost udpHost)
        {
            _expectedErrors = new List<string>();
            _udpHost = udpHost;
            _callbacks = new SimpleCallbacks(OnRequestSuccess, OnRequestFail);
        }

        // PORTED_RVA: 0x8941b4c
        public void SendUser(IMessage message, ICallbacks callbacks, params string[] expectedErrors)
        {
            SetLogData(message, callbacks, expectedErrors);
            _udpHost.SendMessage(message, _callbacks);
        }

        // PORTED_RVA: 0x8941d04
        public void SendBattle(IMessage message, ICallbacks callbacks, params string[] expectedErrors)
        {
            SetLogData(message, callbacks, expectedErrors);
            _udpHost.SendBattleMessage(message, _callbacks);
        }

        // PORTED_RVA: 0x8941c24
        private void SetLogData(IMessage message, ICallbacks callbacks, string[] expectedErrors)
        {
            _expectedErrors.Clear();
            _expectedErrors.AddRange(expectedErrors);
            _lastSentMessageName = message.GetType().ToString();
            _lastCallbacks = callbacks;
        }

        // PORTED_RVA: 0x8941ddc
        private void OnRequestSuccess(IValue value)
        {
            _lastCallbacks.Ack(value);
        }

        // PORTED_RVA: 0x8941e84
        private void OnRequestFail(IValue value)
        {
            string error = value.AsString();
            if (RequestUtils.IsNetworkError(error))
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_BATTLE_CONNECTION, "{0} - network error: {1}", _lastSentMessageName, error);
            }
            else if (_expectedErrors.Contains(error))
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_BATTLE_CONNECTION, "{0} - expected error: {1}", _lastSentMessageName, error);
            }
            else
            {
                ClientLogger.LogErrorFormat(LogChannel.SYNC_BATTLE_CONNECTION, "{0} - unexpected error: {1}", _lastSentMessageName, error);
            }

            _lastCallbacks.Fail(value);
        }
    }
}
