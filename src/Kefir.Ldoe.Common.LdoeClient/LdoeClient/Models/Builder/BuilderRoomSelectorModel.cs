// PORTED_CLASS: LdoeClient.Models.Builder.BuilderRoomSelectorModel
namespace LdoeClient.Models.Builder
{
    public class BuilderRoomSelectorModel : IBuilderRoomSelectorModel
    {
#pragma warning disable 0414
        private int _currentRoom;
#pragma warning restore 0414

        // PORTED_RVA: 0x89ef088
        public BuilderRoomSelectorModel()
        {
            _currentRoom = -1;
        }
    }
}
