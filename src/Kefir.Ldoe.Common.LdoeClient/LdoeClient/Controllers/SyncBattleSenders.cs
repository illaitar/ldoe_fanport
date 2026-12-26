// PORTED_CLASS: LdoeClient.Controllers.SyncBattleSenders
using LdoeClient.Network;
using LdoeClient.Senders.Builder.BuilderRoomSkin;

namespace LdoeClient.Controllers
{
    public class SyncBattleSenders
    {
        private readonly BuilderRoomSkinSender _builderRoomSkinSender;

        public IBuilderRoomSkinSender BuilderRoomSkinSender
        {
            // PORTED_RVA: 0x8a6b6a8
            get => _builderRoomSkinSender;
        }

        // PORTED_RVA: 0x8a6b5fc
        public SyncBattleSenders(IUdpWrapper _battleUdpWrapper)
        {
            _builderRoomSkinSender = new BuilderRoomSkinSender(_battleUdpWrapper);
        }

        // PORTED_RVA: 0x8a6b678
        public void AddListeners()
        {
            _builderRoomSkinSender.AddListeners();
        }

        // PORTED_RVA: 0x8a6b690
        public void RemoveListeners()
        {
            _builderRoomSkinSender.RemoveListeners();
        }
    }
}
