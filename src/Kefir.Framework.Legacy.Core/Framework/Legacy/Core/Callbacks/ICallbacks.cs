// PORTED_CLASS: Framework.Legacy.Core.Callbacks.ICallbacks
namespace Framework.Legacy.Core.Callbacks
{
    public interface ICallbacks
    {
        void Ack(global::Framework.Legacy.Core.Value.IValue value);
        void Fail(global::Framework.Legacy.Core.Value.IValue value);
    }
}
