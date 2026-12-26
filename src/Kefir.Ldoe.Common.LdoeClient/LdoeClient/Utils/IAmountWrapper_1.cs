// PORTED_CLASS: LdoeClient.Utils.IAmountWrapper`1
namespace LdoeClient.Utils
{
    public interface IAmountWrapper<out T>
    {
        T Amount { get; }
    }
}
