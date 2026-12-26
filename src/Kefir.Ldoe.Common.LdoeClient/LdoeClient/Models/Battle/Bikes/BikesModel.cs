// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.BikesModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle.Stalls;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Bike;
using Models.Model.Bikes;
using Models.Model.BikesSettingsDescription;
using Models.Model.SkinGroup;
using Models.Model.StringDualDictionary;

namespace LdoeClient.Models.Battle.Bikes
{
    public class BikesModel : IBikesModel
    {
        private readonly IBikes _bikes;
        private readonly IStringDualDictionary _entityPlayersIndexes;
        private readonly StallsModel _stallsModel;
        private readonly BikeModel[] _bikeModels;
        private readonly IPlayerUidProvider _uidProvider;
        private readonly IBattleModel _battleModel;
        private BikeModel _playerBike;

        // PORTED_RVA: 0x8a61250
        public IBikeModel PlayerBike => _playerBike;

        // PORTED_RVA: 0x8a61258
        public IEnumerable<IBikeModel> Bikes => _bikeModels;

        // PORTED_RVA: 0x8a61260
        public IBikesSettingsDescription BikesSettingsDescription => _bikes.Description;

        // PORTED_RVA: 0x8a6003c
        public BikesModel(
            IUpdater<IBattleWorldEntity> updater,
            IBikes bikes,
            IStringDualDictionary entityPlayersIndexes,
            int maxBikes,
            ISkinGroupDescription skinsDescription,
            StallsModel stallsModel,
            IPlayerUidProvider uidProvider,
            IBattleModel battleModel)
        {
            _bikes = bikes;
            _entityPlayersIndexes = entityPlayersIndexes;
            _stallsModel = stallsModel;
            _uidProvider = uidProvider;
            _battleModel = battleModel;
            _bikeModels = new BikeModel[maxBikes];
            for (int i = 0; i < _bikeModels.Length; i++)
            {
                _bikeModels[i] = new BikeModel(i.ToString(), updater, skinsDescription);
            }
        }

        // PORTED_RVA: 0x8a601fc
        private void InitBattle()
        {
            if (_entityPlayersIndexes.TryGetFirst(_uidProvider.PlayerUid, out string value))
            {
                int num = int.Parse(value);
                for (int i = 0; i < _bikeModels.Length; i++)
                {
                    _bikeModels[i].SetBikeBelongsToPlayer(i == num);
                    if (i == num)
                    {
                        _playerBike = _bikeModels[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < _bikeModels.Length; i++)
                {
                    _bikeModels[i].SetBikeBelongsToPlayer(false);
                }
            }
        }

        // PORTED_RVA: 0x8a603dc
        private void OnBikeAdd(ICollectionModel<IBike> model, IBike bike)
        {
            int num = int.Parse(bike.Id);
            if (num >= _bikeModels.Length)
            {
                ClientLogger.LogErrorFormat(LogChannel.ERROR, "restricted dormitory bike index: {0}", num);
                return;
            }

            _bikeModels[num].InitBike(bike);
        }

        // PORTED_RVA: 0x8a60578
        private void OnBikeRemove(ICollectionModel<IBike> model, IBike bike)
        {
            int num = int.Parse(bike.Id);
            if (num < _bikeModels.Length)
            {
                _bikeModels[num].ClearBike();
            }
        }

        // PORTED_RVA: 0x8a60658
        private void OnStallAdd(IStallModel stallModel)
        {
            int num = int.Parse(_entityPlayersIndexes.GetFirst(stallModel.OwnerUid));
            if (num >= _bikeModels.Length)
            {
                ClientLogger.LogErrorFormat(LogChannel.ERROR, "restricted dormitory bike index: {0}", num);
                return;
            }

            _bikeModels[num].InitTag(stallModel.Tag);
        }

        // PORTED_RVA: 0x8a608e8
        private void OnStallRemove(IStallModel stallModel)
        {
            for (int i = 0; i < _bikeModels.Length; i++)
            {
                _bikeModels[i].ClearTag(stallModel.Tag);
            }
        }

        // PORTED_RVA: 0x8a609e8
        public void Clear()
        {
            for (int i = 0; i < _bikeModels.Length; i++)
            {
                _bikeModels[i].ClearBike();
            }

            _playerBike = null;
        }

        // PORTED_RVA: 0x8a60a5c
        public void AddListener()
        {
            _battleModel.BattleStarted += InitBattle;
            _bikes.Added += OnBikeAdd;
            _bikes.Removed += OnBikeRemove;
            _stallsModel.StallAdded += OnStallAdd;
            _stallsModel.StallRemoved += OnStallRemove;
            foreach (IStallModel stallModel in _stallsModel)
            {
                OnStallAdd(stallModel);
            }
        }

        // PORTED_RVA: 0x8a60f58
        public void RemoveListener()
        {
            _battleModel.BattleStarted -= InitBattle;
            _bikes.Added -= OnBikeAdd;
            _bikes.Removed -= OnBikeRemove;
            _stallsModel.StallAdded -= OnStallAdd;
            _stallsModel.StallRemoved -= OnStallRemove;
        }
    }
}
