// PORTED_CLASS: Assets.Core.Manager.GameEvents.GameEventField`1
namespace Assets.Core.Manager.GameEvents
{
    public sealed class GameEventField<TData> where TData : class, global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        internal readonly global::System.Func<TData, global::Assets.Core.Manager.GameEvents.FilterValue> Accessor;

        // PORTED_RVA: 0x6bdeee8
        public GameEventField(global::System.Func<TData, global::Assets.Core.Manager.GameEvents.FilterValue> accessor)
        {
            Accessor = accessor;
        }
    }
}
