// PORTED_CLASS: LdoeClient.Controllers.SyncUnreliableUdpInputSender.SyncUnreliableUdpInputSender
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Models.Fields;
using LdoeClient.Network;
using Models.Message;
using Models.Utils;

namespace LdoeClient.Controllers.SyncUnreliableUdpInputSender
{
    public class SyncUnreliableUdpInputSender : ISyncUnreliableUdpInputSender
    {
#pragma warning disable 0649
        private SyncUnreliableUdpInputSenderInputSentHandler OnInputSent;
#pragma warning restore 0649
        private readonly INow _now;
        private readonly long _tickPeriod;
        private readonly long _sendRatePeriod;
        private readonly IUdpWrapper _udpWrapper;
        private readonly IList<BattleInput> _inputs = new List<BattleInput> { default, default, default };
        private long _lastTickTs;
        private long _lastSendRateTs;
        private long _index;
        private ISyncUnreliableUdpInputGenerator _inputGenerator;
        private BattleInputMessage _inputMessage;
        private ILongField _inputIndex;
        private bool _isActivate;
        private bool _isNoMessageState;

        // PORTED_RVA: 0x8a7dfe4
        // PORTED_RVA: 0x8a7e080
        public event SyncUnreliableUdpInputSenderHandler OnNewInput;

        // PORTED_RVA: 0x8a7e11c
        public SyncUnreliableUdpInputSender(INow now, long tickPeriod, long sendRatePeriod, IUdpWrapper udpWrapper)
        {
            _now = now;
            _udpWrapper = udpWrapper;
            _tickPeriod = tickPeriod;
            _sendRatePeriod = sendRatePeriod;
            _isNoMessageState = true;
        }

        // PORTED_RVA: 0x8a7e38c
        public void Set(ISyncUnreliableUdpInputGenerator inputGenerator)
        {
            if (_inputGenerator != null)
            {
                throw new ArgumentException();
            }
            _inputGenerator = inputGenerator;
            _inputGenerator.Generated += OnNewInputGenerated;
            _isNoMessageState = true;
        }

        // PORTED_RVA: 0x8a7e574
        public void SetInputIndex(ILongField inputIndex)
        {
            _inputIndex = inputIndex;
            _index = inputIndex.Value;
        }

        // PORTED_RVA: 0x8a7e630
        public void Unset()
        {
            if (_inputGenerator != null)
            {
                _inputGenerator.Generated -= OnNewInputGenerated;
                _inputGenerator = null;
            }
        }

        // PORTED_RVA: 0x8a7e740
        public void Update()
        {
            if (!_isActivate)
            {
                return;
            }
            long now = (long)_now.Get;
            if (_isNoMessageState)
            {
                _inputMessage = null;
                _lastTickTs = 0L;
                _lastSendRateTs = 0L;
            }
            long tickDiff = now - _lastTickTs;
            if (tickDiff >= _tickPeriod)
            {
                _lastTickTs += tickDiff / _tickPeriod * _tickPeriod;
                OnTick();
            }
            long sendRateDiff = now - _lastSendRateTs;
            if (sendRateDiff >= _sendRatePeriod)
            {
                _lastSendRateTs += sendRateDiff / _sendRatePeriod * _sendRatePeriod;
                OnSendRate();
            }
        }

        // PORTED_RVA: 0x8a7eab4
        public void Reset()
        {
            _lastTickTs = 0L;
            _lastSendRateTs = 0L;
            _index = 0L;
            _inputs.Clear();
            _inputs.Add(default);
            _inputs.Add(default);
            _inputs.Add(default);
            _inputMessage = null;
            _isNoMessageState = true;
        }

        // PORTED_RVA: 0x8a7ecf8
        public void Start()
        {
            _isActivate = true;
        }

        // PORTED_RVA: 0x8a7ed04
        public void Stop()
        {
            _isActivate = false;
        }

        // PORTED_RVA: 0x8a7e890
        private void OnTick()
        {
            if (_inputGenerator != null)
            {
                _inputGenerator.Generate();
            }
        }

        // PORTED_RVA: 0x8a7ed0c
        private void OnNewInputGenerated(BattleInput input)
        {
            long now = (long)_now.Get;
            _index++;
            CallOnNewInput(_index, now, input);
            _inputs.RemoveAt(0);
            _inputs.Add(input);
            _inputMessage = new BattleInputMessage(_index, _inputs[0], _inputs[1], _inputs[2]);
            _isNoMessageState = false;
        }

        // PORTED_RVA: 0x8a7e93c
        private void OnSendRate()
        {
            if (_inputMessage == null || _index <= _inputIndex.Value)
            {
                _isNoMessageState = true;
                return;
            }
            _udpWrapper.SendUnreliableMessage(_inputMessage);
            CallOnInputSent(_inputMessage.Index);
        }

        // PORTED_RVA: 0x8a7f110
        private void CallOnNewInput(long index, long ts, BattleInput input)
        {
            OnNewInput?.Invoke(index, ts, input);
        }

        // PORTED_RVA: 0x8a7f174
        private void CallOnInputSent(long index)
        {
            OnInputSent?.Invoke(index);
        }
    }
}
