// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SettlementDecorContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SettlementDecorContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorContainer
    {
        public global::Assets.Core.Game.Battle.Location.Generation.GeneratorSettlementController GeneratorSettlement;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Bunker.Traps.TrapController> TrapControllers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Bunker.Traps.TrapController>();

        // PORTED_RVA: 0x4adbb28
        public SettlementDecorContainer()
        {
        }
    }
}
