// PORTED_CLASS: Assets.Core.Any.ITimer
namespace Assets.Core.Any
{
    public interface ITimer
    {
        bool IsCompleted { get; }
        bool IsRenewable { get; }
        global::System.TimeSpan RemainingTime { get; }
        object UserData { get; }
        void SetUserData(object data);
        global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> WaitForCompletion();
        void Reset(double duration);
        void Restart();
        void Stop();
    }
}
