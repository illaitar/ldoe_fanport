// PORTED_CLASS: LdoeClient.Models.Battle.BattleWorldModel
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.References;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Random;
using LdoeClient.Models.Battle.Bikes;
using LdoeClient.Models.Battle.Stalls;
using LdoeClient.Models.Battle.SyncLocationModel;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.PopularityClanBoost;
using LdoeClient.Models.Pvp.PvpKills;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.BattleCharacters;
using Models.Model.BattleDescription;
using Models.Model.BuilderLimit;
using Models.Model.ClanMembers;
using Models.Model.Int;
using Models.Model.Location;
using Models.Model.Long;
using Models.Model.ProceduralLocation;
using Models.Model.StallDescription;

namespace LdoeClient.Models.Battle
{
    public class BattleWorldModel : IBattleWorldModel, IListener
    {
        private readonly IBattleWorldEntity _entity;
        private readonly bool _isSimulated;
        private readonly IBattleModel _battleModel;
        private readonly EntityUpdater<IBattleWorldEntity> _updater;
        private readonly WorldBattleCharactersModel _characters;
        private readonly StallsModel _stallsModel;
        private readonly BikesModel _bikesModel;
        private readonly ILong _popularityModel;
        private readonly IPopularityClanBoostModel _popularityClanBoostModel;
        private readonly IIntField _builderGradeField;
        private readonly IIntField _apartmentLikesField;
        private ISyncLocationModel _syncLocationModel;

        // PORTED_RVA: 0x8a02c44
        public ILocationDescription LocationDescription => _entity.Get<ISelectedModel<ILocationDescription>>("l").Value;

        // PORTED_RVA: 0x8a02e24
        public IProceduralLocationDescription ProceduralLocationDescription => _entity.Get<ISelectedModel<IProceduralLocationDescription>>("pl").Value;

        // PORTED_RVA: 0x8a034c0
        public IBattleDescription BattleDescription => _battleModel.FieldCurrentBattle;

        // PORTED_RVA: 0x8a03564
        public IRandom Random => _entity.Random;

        // PORTED_RVA: 0x8a03604
        public IInt BuilderGrade => _entity.BuilderGrade;

        // PORTED_RVA: 0x8a036a8
        public IModels<IBuilderLimit> BuilderLimits => _entity.Get<IModels<IBuilderLimit>>("builder_limits");

        // PORTED_RVA: 0x8a0377c
        public ISyncLocationModel SyncLocationModel => _syncLocationModel;

        // PORTED_RVA: 0x8a03784
        public IWorldBattleCharactersModel Characters => _characters;

        // PORTED_RVA: 0x8a0378c
        public IStallsModel StallsModel => _stallsModel;

        // PORTED_RVA: 0x8a03794
        public IBikesModel BikesModel => _bikesModel;

        // PORTED_RVA: 0x8a0379c
        public ILong PopularityModel => _popularityModel;

        // PORTED_RVA: 0x8a037a4
        public IPopularityClanBoostModel PopularityClanBoostModel => _popularityClanBoostModel;

        // PORTED_RVA: 0x8a037ac
        public IIntField ApartmentLikesField => _apartmentLikesField;

        // PORTED_RVA: 0x8a037b4
        public IUpdater<IBattleWorldEntity> Updater => _updater;

        // PORTED_RVA: 0x8a037bc
        public IBattleCharacters ServerCharacters => _entity.Tags;

        // PORTED_RVA: 0x8a03860
        public IPvpKillsNotificationsModel PvpKillsNotificationsModel { get; }

        // PORTED_RVA: 0x8a00574
        public BattleWorldModel(
            IBattleWorldEntity entity,
            IReferences references,
            INow now,
            bool isSimulated,
            IBattleModel battleModel,
            IPlayerUidProvider uidProvider,
            IBadWordsModel badWordsModel)
        {
            _entity = entity;
            _isSimulated = isSimulated;
            _battleModel = battleModel;
            _updater = new EntityUpdater<IBattleWorldEntity>(_entity);
            _characters = new WorldBattleCharactersModel(_entity.Tags, badWordsModel);
            IStallDescription stallDescription = references.Get<IStallDescription>("stalls")["0"];
            _stallsModel = new StallsModel(_updater, entity.Stalls, entity.PlayersIndexes, now, stallDescription, uidProvider, badWordsModel);
            int limit = (int)references.Get<IClanMembersDescription>("clan_members")["0"].Limit;
            _bikesModel = new BikesModel(_updater, entity.Bikes, entity.PlayersIndexes, limit, entity.Bikes.Description.SkinGroup, _stallsModel, uidProvider, battleModel);
            _popularityModel = entity.Popularity;
            _popularityClanBoostModel = new PopularityClanBoostModel(entity);
            _builderGradeField = new IntField(_updater, entity.BuilderGrade);
            _apartmentLikesField = new IntField(_updater, entity.ApartmentLikes);
            PvpKillsNotificationsModel = new PvpKillsNotificationsModel(_entity.PvpKills, _updater);
        }

        // PORTED_RVA: 0x8a01100
        public void From(long ts, IValue value)
        {
            _updater.From(ts, value);
            _updater.CompleteUpdate(ts);
            CreateSyncLocationModel();
        }

        // PORTED_RVA: 0x8a01538
        public void Update(long ts, IValue value)
        {
            _updater.Update(ts, value);
            _updater.CompleteUpdate(ts);
        }

        // PORTED_RVA: 0x8a015b8
        public void Clear()
        {
            _stallsModel.Clear();
            _bikesModel.Clear();
            _entity.From(new NullValue());
            _syncLocationModel = null;
        }

        // PORTED_RVA: 0x8a016b8
        public void AddListener()
        {
            _characters.AddListener();
            _stallsModel.AddListener();
            _bikesModel.AddListener();
            _popularityClanBoostModel.AddListeners();
            _builderGradeField.AddListener();
            _apartmentLikesField.AddListener();
            PvpKillsNotificationsModel.AddListener();
        }

        // PORTED_RVA: 0x8a0254c
        public void RemoveListener()
        {
            _characters.RemoveListener();
            _stallsModel.RemoveListener();
            _bikesModel.RemoveListener();
            _popularityClanBoostModel.RemoveListeners();
            _builderGradeField.RemoveListener();
            _apartmentLikesField.RemoveListener();
            PvpKillsNotificationsModel.RemoveListener();
        }

        // PORTED_RVA: 0x8a01188
        private void CreateSyncLocationModel()
        {
            if (_isSimulated || _syncLocationModel != null)
            {
                return;
            }

            ILocationDescription locationDescription = LocationDescription;
            if (locationDescription != null)
            {
                _syncLocationModel = new PredefinedSyncLocationModel(locationDescription, _builderGradeField.Value);
            }

            IProceduralLocationDescription proceduralLocationDescription = ProceduralLocationDescription;
            if (proceduralLocationDescription != null)
            {
                uint seed = (uint)_entity.Get<ILong>("procedural_seed").Value;
                long entitiesIndex = _entity.Get<ILong>("procedural_entities_index").Value;
                _syncLocationModel = new ProceduralSyncLocationModel(proceduralLocationDescription, seed, entitiesIndex);
            }
        }
    }
}
