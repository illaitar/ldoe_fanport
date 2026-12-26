// PORTED_CLASS: Models.Message.JoinBattleMessage
using Models.Model;

namespace Models.Message
{
    public class JoinBattleMessage : Framework.Legacy.Core.Message.Message
    {
        public readonly SingleUserStuff SingleUserStuff;

        // PORTED_RVA: 0x8b1e93c
        public JoinBattleMessage(SingleUserStuff singleUserStuff)
            : base("join_battle")
        {
            SingleUserStuff = singleUserStuff;
            _data.AddProperty(singleUserStuff);
        }
    }
}
