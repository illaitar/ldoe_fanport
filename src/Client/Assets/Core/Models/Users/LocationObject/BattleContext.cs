// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.BattleContext
using Assets.Core.Ecs.Engine;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Framework.Legacy.Core.Now;

namespace Assets.Core.Models.Users.LocationObject
{
    public class BattleContext
    {
        // PORTED_RVA: 0x606fa54
        public Player Player { get; }

        // PORTED_RVA: 0x606fa5c
        public ISyncContext SyncContext { get; }

        // PORTED_RVA: 0x606fa64
        public LocationModel LocationModel { get; }

        // PORTED_RVA: 0x606fa6c
        public References References { get; }

        // PORTED_RVA: 0x606fa74
        public AnalyticsManager AnalyticsManager { get; }

        // PORTED_RVA: 0x606fa7c
        public ITsNow TsNow { get; }

        // PORTED_RVA: 0x606fa84
        public GameManagerModelView ManagerModelView { get; }

        // PORTED_RVA: 0x606fa8c
        public IEngine Engine { get; }

        // PORTED_RVA: 0x606fa94
        public INow ServerNow { get; }

        // PORTED_RVA: 0x606fa9c
        public LocationsManager LocationsManager { get; }

        // PORTED_RVA: 0x6057370
        public IArguments StandardArguments => Player.Context.Arguments;

        // PORTED_RVA: 0x606faa4
        public BattleContext(
            Player player,
            ISyncContext syncContext,
            LocationModel locationModel,
            References references,
            AnalyticsManager analyticsManager,
            ITsNow tsNow,
            GameManagerModelView managerModelView,
            IEngine engine,
            INow serverNow,
            LocationsManager locationsManager)
        {
            Player = player;
            SyncContext = syncContext;
            LocationModel = locationModel;
            References = references;
            AnalyticsManager = analyticsManager;
            TsNow = tsNow;
            ManagerModelView = managerModelView;
            Engine = engine;
            ServerNow = serverNow;
            LocationsManager = locationsManager;
        }
    }
}
