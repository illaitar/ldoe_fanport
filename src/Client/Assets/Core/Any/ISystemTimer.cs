// PORTED_CLASS: Assets.Core.Any.ISystemTimer
namespace Assets.Core.Any
{
    public interface ISystemTimer : global::Assets.Core.Any.ITimer
    {
        long TargetTsMilliseconds { get; }
        double Period { get; }
        long Index { get; }
    }
}
