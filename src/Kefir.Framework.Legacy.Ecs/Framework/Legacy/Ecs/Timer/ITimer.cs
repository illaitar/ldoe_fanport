// PORTED_CLASS: Framework.Legacy.Ecs.Timer.ITimer
namespace Framework.Legacy.Ecs.Timer
{
    public interface ITimer : global::System.IDisposable
    {
        long Time { get; }
        long Index { get; }
        void Call();
    }
}
