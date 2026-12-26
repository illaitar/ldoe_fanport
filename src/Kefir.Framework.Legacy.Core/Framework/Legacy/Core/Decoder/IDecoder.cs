// PORTED_CLASS: Framework.Legacy.Core.Decoder.IDecoder
namespace Framework.Legacy.Core.Decoder
{
    public interface IDecoder
    {
        global::Framework.Legacy.Core.Value.IValue Decode(byte[] data);
        bool TryDecode(byte[] data, out global::Framework.Legacy.Core.Value.IValue value);
    }
}
