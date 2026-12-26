// PORTED_CLASS: LdoeClient.Senders.Builder.BuilderSender
using System;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Builder;

namespace LdoeClient.Senders.Builder
{
    public class BuilderSender : DelayedResponseMessageSender
    {
        // PORTED_RVA: 0x8932380
        public BuilderSender(IUdpWrapper wrapper, IDelayedResponseModel delayedResponseModel)
            : base(wrapper, delayedResponseModel)
        {
        }

        // PORTED_RVA: 0x89323c8
        public void SendBuildFurnitureOnGround(string furnitureDescriptionId, int x, int y, int stateIndex, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new BuildFurnitureOnGroundMessage(furnitureDescriptionId, x, y, stateIndex), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932634
        public void SendBuildFurnitureOnFurniture(string furnitureDescriptionId, int stateIndex, string targetFurnitureEntityId, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new BuildFurnitureOnFurnitureMessage(furnitureDescriptionId, stateIndex, Convert.ToInt32(targetFurnitureEntityId)), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932784
        public void SendChangeFurnitureFromGroundToGround(string furnitureEntityId, int x, int y, int stateIndex, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new ChangeFurnitureFromGroundToGroundMessage(Convert.ToInt32(furnitureEntityId), x, y, stateIndex), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x89328e4
        public void SendChangeFurnitureFromGroundToFurniture(string furnitureEntityId, string targetFurnitureEntityId, int newStateIndex, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new ChangeFurnitureFromGroundToFurnitureMessage(Convert.ToInt32(furnitureEntityId), Convert.ToInt32(targetFurnitureEntityId), newStateIndex), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932a44
        public void SendDestroyFurnitureFromGround(string furnitureEntityId, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new DestroyFurnitureFromGroundMessage(Convert.ToInt32(furnitureEntityId)), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932b7c
        public void SendDestroyFurnitureFromFurniture(string targetFurnitureEntityId, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new DestroyFurnitureFromFurnitureMessage(Convert.ToInt32(targetFurnitureEntityId)), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932cb4
        public void SendChangeFurnitureFromFurnitureToFurniture(string sourceFurnitureEntityId, string targetFurnitureEntityId, int newStateIndex, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new ChangeFurnitureFromFurnitureToFurnitureMessage(Convert.ToInt32(sourceFurnitureEntityId), Convert.ToInt32(targetFurnitureEntityId), newStateIndex), CreateDelayedCallbacks(callbacks));
        }

        // PORTED_RVA: 0x8932e14
        public void SendChangeFurnitureFromFurnitureToGround(string sourceFurnitureEntityId, int x, int y, int stateIndex, ICallbacks callbacks)
        {
            LockSender();
            _wrapper.SendMessage(new ChangeFurnitureFromFurnitureToGroundMessage(Convert.ToInt32(sourceFurnitureEntityId), x, y, stateIndex), CreateDelayedCallbacks(callbacks));
        }
    }
}
