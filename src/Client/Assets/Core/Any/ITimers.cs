// PORTED_CLASS: Assets.Core.Any.ITimers
namespace Assets.Core.Any
{
    public interface ITimers
    {
        global::Assets.Core.Any.ITimer BuildTimer(double duration, global::System.Action<global::Assets.Core.Any.ITimer> completeCallback, bool isRenewable = false);
        global::Assets.Core.Any.ITimer BuildTimer(double duration, bool isRenewable = false);
        void Clear();
    }
}
