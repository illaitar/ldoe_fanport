// PORTED_CLASS: Framework.Legacy.Core.Callbacks.NoCallbacks
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Callbacks
{
    public class NoCallbacks : Callbacks
    {
        // PORTED_RVA: 0x88f1ef8
        public static readonly NoCallbacks Instance = new NoCallbacks();

        // PORTED_RVA: 0x88f1ee8
        public override void Ack(IValue value)
        {
        }

        // PORTED_RVA: 0x88f1eec
        public override void Fail(IValue value)
        {
        }

        // PORTED_RVA: 0x88f1ef0
        public NoCallbacks()
        {
        }
    }
}
