// PORTED_CLASS: LdoeClient.Senders.Builder.BuilderRoomSkin.IBuilderRoomSkinPartSender
using System;

namespace LdoeClient.Senders.Builder.BuilderRoomSkin
{
    public interface IBuilderRoomSkinPartSender
    {
        event Action SendFailed;
        void Send(string roomId, string skinId);
    }
}
