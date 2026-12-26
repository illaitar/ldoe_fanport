// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.MissingBossKillQuestAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Common.ReactCore;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class MissingBossKillQuestAdapter : BaseCoreController, IModelAdapter, IController
    {
        private readonly EntityContext _context;
        private readonly RegionDescription _regionDescription;
        private readonly RegionalEncountersModel _model;
        private readonly EncountersStageModel _encountersStageModel;
        private readonly BossStageModel _bossStageModel;

        // PORTED_RVA: 0x5e07c48
        public MissingBossKillQuestAdapter(EntityContext context, RegionDescription regionDescription, RegionalEncountersModel model, EncountersStageModel encountersStageModel, BossStageModel bossStageModel)
        {
            _context = context;
            _regionDescription = regionDescription;
            _model = model;
            _encountersStageModel = encountersStageModel;
            _bossStageModel = bossStageModel;
        }

        // PORTED_RVA: 0x5e07cd8
        protected override void OnActivate()
        {
            if (!_encountersStageModel.IsCompleted)
            {
                return;
            }

            QuestsCollection quests = _context.Player.QuestsCollection;
            BossStageDescription bossStage = _model.Description.BossStage;
            if (quests.TryGetActiveQuest(bossStage.Quest, out IQuest _))
            {
                return;
            }

            bool isNextCycleTransitionAllowed = _model.IsNextCycleTransitionAllowed;
            ((IStageModel)_bossStageModel).Start();
            if (!_context.GlobalMap.LocationAlive(bossStage.Location, 0))
            {
                return;
            }

            if (isNextCycleTransitionAllowed && _regionDescription.NextCycleTransitionMode == RegionDescription.TransitionMode.Manual)
            {
                _model.AllowNextCycleTransition();
            }

            quests.GetActiveQuest(bossStage.Quest).ForceComplete();
        }

        // PORTED_RVA: 0x5e07ef4
        protected override void OnDeactivate()
        {
        }
    }
}
