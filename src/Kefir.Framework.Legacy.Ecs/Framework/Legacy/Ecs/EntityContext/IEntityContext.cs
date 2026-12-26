// PORTED_CLASS: Framework.Legacy.Ecs.EntityContext.IEntityContext
namespace Framework.Legacy.Ecs.EntityContext
{
    public interface IEntityContext
    {
        global::Framework.Legacy.Core.Factories.IFactories Factories { get; }
        global::Framework.Legacy.Core.References.IReferences References { get; }
        global::Framework.Legacy.Utility.Loggers.ILoggers Loggers { get; }
        global::Framework.Legacy.Ecs.Timers.ITimers Timers { get; }
    }
}
