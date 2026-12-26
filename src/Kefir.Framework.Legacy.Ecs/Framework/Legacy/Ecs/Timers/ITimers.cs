// PORTED_CLASS: Framework.Legacy.Ecs.Timers.ITimers
namespace Framework.Legacy.Ecs.Timers
{
    public interface ITimers
    {
        long Now { get; }
        global::Framework.Legacy.Core.Now.INow NowObject { get; }
        global::System.IDisposable StartTimer(long ts, global::System.Action action);
    }
}
