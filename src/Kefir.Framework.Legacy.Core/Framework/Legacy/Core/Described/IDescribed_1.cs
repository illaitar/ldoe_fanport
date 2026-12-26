// PORTED_CLASS: Framework.Legacy.Core.Described.IDescribed`1
namespace Framework.Legacy.Core.Described
{
    public interface IDescribed<out T> : global::Framework.Legacy.Core.Identified.IIdentified
    {
        T Description { get; }
    }
}
