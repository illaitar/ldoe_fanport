// PORTED_CLASS: Framework.Legacy.Core.Format.IFormat
namespace Framework.Legacy.Core.Format
{
    public interface IFormat : global::Framework.Legacy.Core.Identified.IIdentified
    {
        byte[] Encode(global::Framework.Legacy.Core.Value.IValue value);
        global::Framework.Legacy.Core.Value.IValue Decode(byte[] data);
        bool TryDecode(byte[] data, out global::Framework.Legacy.Core.Value.IValue value);
    }
}
