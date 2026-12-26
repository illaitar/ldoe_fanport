// PORTED_CLASS: Kefir.Cheats.Values.CheatValueKind
namespace Kefir.Cheats.Values
{
    public sealed class CheatValueKind
    {
        // PORTED_RVA: 0x88a90b8
        public static readonly CheatValueKind Action = new CheatValueKind("action");
        public static readonly CheatValueKind Toggle = new CheatValueKind("toggle");
        public static readonly CheatValueKind Integer = new CheatValueKind("integer");
        public static readonly CheatValueKind Real = new CheatValueKind("real");
        public static readonly CheatValueKind Text = new CheatValueKind("text");
        public static readonly CheatValueKind Enum = new CheatValueKind("enum");
        public static readonly CheatValueKind Color = new CheatValueKind("color");
        public static readonly CheatValueKind Choice = new CheatValueKind("choice");
        public static readonly CheatValueKind MultiChoice = new CheatValueKind("multi_choice");
        public static readonly CheatValueKind Unsupported = new CheatValueKind("unsupported");

        public readonly string Id;

        // PORTED_RVA: 0x88a9080
        public CheatValueKind(string id)
        {
            Id = id;
        }

        // PORTED_RVA: 0x88a90b0
        public override string ToString()
        {
            return Id;
        }
    }
}
