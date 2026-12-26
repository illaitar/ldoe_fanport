// PORTED_CLASS: Models.Message.DeleteUserClanMessage

namespace Models.Message
{
    public class DeleteUserClanMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b1b35c
        public DeleteUserClanMessage()
            : base("delete_user_clan")
        {
        }
    }
}
