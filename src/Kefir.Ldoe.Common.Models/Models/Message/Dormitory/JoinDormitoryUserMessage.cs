// PORTED_CLASS: Models.Message.Dormitory.JoinDormitoryUserMessage

namespace Models.Message.Dormitory
{
    public class JoinDormitoryUserMessage : BaseJoinDormitoryUserMessage
    {
        // PORTED_RVA: 0x8b28598
        public JoinDormitoryUserMessage(string cluster)
            : base("join_dormitory_user", cluster)
        {
        }
    }
}
