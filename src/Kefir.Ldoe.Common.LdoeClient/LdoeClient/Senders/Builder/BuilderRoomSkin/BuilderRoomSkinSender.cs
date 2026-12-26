// PORTED_CLASS: LdoeClient.Senders.Builder.BuilderRoomSkin.BuilderRoomSkinSender
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Network;
using Models.Message.Builder;

namespace LdoeClient.Senders.Builder.BuilderRoomSkin
{
    public class BuilderRoomSkinSender : IBuilderRoomSkinSender
    {
        private readonly BuilderRoomSkinPartSender _wallSender;
        private readonly BuilderRoomSkinPartSender _floorSender;
        private readonly IEnumerable<BuilderRoomSkinPartSender> _senders;

        public IBuilderRoomSkinPartSender WallSender
        {
            // PORTED_RVA: 0x8934894
            get => _wallSender;
        }

        public IBuilderRoomSkinPartSender FloorSender
        {
            // PORTED_RVA: 0x893489c
            get => _floorSender;
        }

        // PORTED_RVA: 0x8933bcc
        public BuilderRoomSkinSender(IUdpWrapper udpWrapper)
        {
            _wallSender = new BuilderRoomSkinPartSender(udpWrapper, (roomId, skinId) => new ChangeBuilderWallSkinMessage(roomId, skinId));
            _floorSender = new BuilderRoomSkinPartSender(udpWrapper, (roomId, skinId) => new ChangeBuilderFloorSkinMessage(roomId, skinId));
            _senders = new BuilderRoomSkinPartSender[] { _wallSender, _floorSender };
        }

        // PORTED_RVA: 0x8933e54
        private void ContinueSend()
        {
            if (_senders.Any(s => s.SendInProgress))
            {
                return;
            }

            foreach (BuilderRoomSkinPartSender sender in _senders)
            {
                if (sender.ContinueSend())
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x89341d0
        public void AddListeners()
        {
            foreach (BuilderRoomSkinPartSender sender in _senders)
            {
                sender.SendCompleted += ContinueSend;
                sender.SendFailed += ContinueSend;
                sender.SendRequested += ContinueSend;
            }
        }

        // PORTED_RVA: 0x893452c
        public void RemoveListeners()
        {
            foreach (BuilderRoomSkinPartSender sender in _senders)
            {
                sender.RemoveListeners();
                sender.SendCompleted -= ContinueSend;
                sender.SendFailed -= ContinueSend;
                sender.SendRequested -= ContinueSend;
            }
        }
    }
}
