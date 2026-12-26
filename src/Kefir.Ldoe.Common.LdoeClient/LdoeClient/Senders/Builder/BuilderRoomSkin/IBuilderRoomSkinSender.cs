// PORTED_CLASS: LdoeClient.Senders.Builder.BuilderRoomSkin.IBuilderRoomSkinSender
namespace LdoeClient.Senders.Builder.BuilderRoomSkin
{
    public interface IBuilderRoomSkinSender
    {
        IBuilderRoomSkinPartSender WallSender { get; }
        IBuilderRoomSkinPartSender FloorSender { get; }
    }
}
