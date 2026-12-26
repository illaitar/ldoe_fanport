// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PoliceStation.PoliceStationDistributorTerminalController
namespace Assets.Core.Game.Battle.Location.Generation.PoliceStation
{
    public class PoliceStationDistributorTerminalController : global::Assets.Core.Game.Battle.Location.Generation.UseDecorControllerBase
    {
        // PORTED_RVA: 0x4ae2344
        public override float Radius => _useContainer.SelectorRadius;

        // PORTED_RVA: 0x4ae235c
        public override string ControllerTag => "police_station_distributor_terminal";

        // PORTED_RVA: 0x4ae239c
        public PoliceStationDistributorTerminalController()
        {
        }
    }
}
