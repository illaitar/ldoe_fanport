// PORTED_CLASS: Models.BattleAgent.BattleAgent
using Framework.Legacy.Ecs.Random;
using Models.AnalyticsAgent;
using Models.BattleSaveNotifier;
using Models.EntityGroups;
using Models.Model.BattleCharacters;
using Models.Model.BattleDescription;
using Models.Model.Location;
using Models.Model.ProceduralLocation;
using Models.PvpInfo;
using Models.PvpKillsModel;

namespace Models.BattleAgent
{
    public class BattleAgent : IBattleAgent
    {
        private readonly IRandom _random;
        private readonly ILocationDescription _locationDescription;
        private readonly IProceduralLocationDescription _proceduralLocationDescription;
        private readonly IEntityGroups _entityGroups;
        private readonly IBattleCharacters _battleCharacters;
        private readonly IPvpInfo _pvpInfo;
        private readonly IUpdateBattleSaveNotifier _battleSaveNotifier;

        // PORTED_RVA: 0x8b06a10
        public IBattleDescription BattleDescription { get; }
        private IAnalyticsAgent AnalyticsAgent { get; }
        private IPvpKillsModel PvpKillsModel { get; }

        // PORTED_RVA: 0x8b06910
        public BattleAgent(
            IRandom random,
            ILocationDescription locationDescription,
            IProceduralLocationDescription proceduralLocationDescription,
            IEntityGroups entityGroups,
            IBattleDescription battleDescription,
            IAnalyticsAgent analyticsAgent,
            IPvpKillsModel pvpKillsModel,
            IBattleCharacters battleCharacters,
            IPvpInfo pvpInfo,
            IUpdateBattleSaveNotifier battleSaveNotifier)
        {
            _random = random;
            _locationDescription = locationDescription;
            _proceduralLocationDescription = proceduralLocationDescription;
            _entityGroups = entityGroups;
            _battleCharacters = battleCharacters;
            _pvpInfo = pvpInfo;
            _battleSaveNotifier = battleSaveNotifier;
            BattleDescription = battleDescription;
            AnalyticsAgent = analyticsAgent;
            PvpKillsModel = pvpKillsModel;
        }
    }
}
