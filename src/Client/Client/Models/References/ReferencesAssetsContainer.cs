// PORTED_CLASS: Client.Models.References.ReferencesAssetsContainer
using Assets.Core.Curves;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Transport;

namespace Client.Models.References
{
    public class ReferencesAssetsContainer
    {
        public GamepadSettings GamepadSettings;
        public CurvesReferences CurveReferences;
        public TransportAssetsContainerSo TransportAssetsContainer;
        public MinimapMeshesSO MinimapMeshesSO;

        // PORTED_RVA: 0x4b3cb44
        public ReferencesAssetsContainer()
        {
        }
    }
}
