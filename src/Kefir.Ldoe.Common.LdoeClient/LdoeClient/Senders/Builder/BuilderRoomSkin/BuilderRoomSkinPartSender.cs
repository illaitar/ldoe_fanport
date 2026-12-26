// PORTED_CLASS: LdoeClient.Senders.Builder.BuilderRoomSkin.BuilderRoomSkinPartSender
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;

namespace LdoeClient.Senders.Builder.BuilderRoomSkin
{
    public class BuilderRoomSkinPartSender : IBuilderRoomSkinPartSender
    {
        // PORTED_RVA: 0x8933b04
        // PORTED_RVA: 0x8933bb8
        public delegate IMessage SkinChangeMessageFabricDelegate(string roomId, string skinId);

        private readonly struct SendQueueItem
        {
            public readonly string RoomId;
            public readonly string SkinId;

            // PORTED_RVA: 0x8933840
            public SendQueueItem(string roomId, string skinId)
            {
                RoomId = roomId;
                SkinId = skinId;
            }
        }

        private readonly IUdpWrapper _udpWrapper;
        private readonly SkinChangeMessageFabricDelegate _messageFabric;
        private readonly List<SendQueueItem> _sendQueue;
        private EventCallbacks _eventCallbacks;
        private string _lastError;

        // PORTED_RVA: 0x8932f74
        // PORTED_RVA: 0x8933010
        public event Action SendRequested;

        // PORTED_RVA: 0x89330ac
        // PORTED_RVA: 0x8933148
        public event Action SendCompleted;

        // PORTED_RVA: 0x89331e4
        // PORTED_RVA: 0x8933280
        public event Action SendFailed;

        public bool SendInProgress
        {
            // PORTED_RVA: 0x8933658
            get => _eventCallbacks != null;
        }

        // PORTED_RVA: 0x893331c
        public BuilderRoomSkinPartSender(IUdpWrapper udpWrapper, SkinChangeMessageFabricDelegate messageFabric)
        {
            _sendQueue = new List<SendQueueItem>();
            _udpWrapper = udpWrapper;
            _messageFabric = messageFabric;
        }

        // PORTED_RVA: 0x89333d4
        public bool ContinueSend()
        {
            if (_eventCallbacks != null)
            {
                throw new InvalidOperationException();
            }

            if (_sendQueue.Count == 0)
            {
                return false;
            }

            SendQueueItem item = _sendQueue[0];
            _sendQueue.RemoveAt(0);
            IMessage message = _messageFabric(item.RoomId, item.SkinId);
            _eventCallbacks = new EventCallbacks();
            _eventCallbacks.Acked += OnAck;
            _eventCallbacks.Failed += OnFail;
            _udpWrapper.SendMessage(message, _eventCallbacks);
            return true;
        }

        // PORTED_RVA: 0x8933668
        private void RemoveExistsItemInQueue(string roomId)
        {
            for (int i = 0; i < _sendQueue.Count; i++)
            {
                if (_sendQueue[i].RoomId == roomId)
                {
                    _sendQueue.RemoveAt(i);
                    return;
                }
            }
        }

        // PORTED_RVA: 0x8933738
        public void Send(string roomId, string skinId)
        {
            RemoveExistsItemInQueue(roomId);
            _sendQueue.Add(new SendQueueItem(roomId, skinId));
            SendRequested?.Invoke();
        }

        // PORTED_RVA: 0x8933870
        private void OnAck(IValue reason)
        {
            RemoveCallbacks();
            SendCompleted?.Invoke();
        }

        // PORTED_RVA: 0x89339a8
        private void OnFail(IValue reason)
        {
            RemoveCallbacks();
            _lastError = reason.AsString();
            SendFailed?.Invoke();
        }

        // PORTED_RVA: 0x89338a0
        private void RemoveCallbacks()
        {
            if (_eventCallbacks != null)
            {
                _eventCallbacks.Acked -= OnAck;
                _eventCallbacks.Failed -= OnFail;
                _eventCallbacks = null;
            }
        }

        // PORTED_RVA: 0x8933a88
        public void AddListeners()
        {
        }

        // PORTED_RVA: 0x8933a8c
        public void RemoveListeners()
        {
            RemoveCallbacks();
            _sendQueue.Clear();
        }
    }
}
