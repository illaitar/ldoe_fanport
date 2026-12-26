// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallsModel
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.Stall;
using Models.Model.StallDescription;
using Models.Model.Stalls;
using Models.Model.StringDualDictionary;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallsModel : IStallsModel, IEnumerable<IStallModel>, IEnumerable
    {
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly IStalls _stalls;
        private readonly IStringDualDictionary _stallOwners;
        private readonly INow _now;
        private readonly IStallDescription _stallDescription;
        private readonly IReadOnlyList<int> _stallGrades;
        private readonly IPlayerUidProvider _uidProvider;
        private readonly IBadWordsModel _badWordsModel;
        private readonly Dictionary<string, StallModel> _stallModels = new Dictionary<string, StallModel>();
        private bool _stallIndexesIsDirty;

        // PORTED_RVA: 0x8a2a224
        public event Action<IStallModel> StallAdded;

        // PORTED_RVA: 0x8a2a384
        public event Action<IStallModel> StallRemoved;

        // PORTED_RVA: 0x8a2a4e4
        public event Action<IStallModel> SelectedStallChanged;

        // PORTED_RVA: 0x8a2bc2c
        public IStallModel this[string id] => _stallModels[id];

        // PORTED_RVA: 0x8a2c9cc
        public IStallModel SelectedStallModel { get; private set; }

        // PORTED_RVA: 0x8a2a644
        public StallsModel(IUpdater<IBattleWorldEntity> updater, IStalls stalls, IStringDualDictionary stallsIndexes, INow now, IStallDescription stallDescription, IPlayerUidProvider uidProvider, IBadWordsModel badWordsModel)
        {
            _updater = updater;
            _stalls = stalls;
            _stallOwners = stallsIndexes;
            _now = now;
            _stallDescription = stallDescription;
            _uidProvider = uidProvider;
            _badWordsModel = badWordsModel;
            _stallGrades = updater.Entity.Context.References
                .Get<IBusinessDescription>("businesses")[0]
                .Grades
                .Select((grade, index) => (grade, index))
                .Where(tuple => tuple.grade.StallSlots > 0)
                .Select(tuple => tuple.index)
                .ToList();
        }

        // PORTED_RVA: 0x8a2acf8
        private void OnUpdate(long ts)
        {
            if (!_stallIndexesIsDirty)
            {
                return;
            }
            _stallIndexesIsDirty = false;
            List<string> toRemove = new List<string>();
            foreach (StallModel stall in _stallModels.Values)
            {
                if (!_stallOwners.ContainsFirst(stall.Id) || _stallOwners.GetSecond(stall.Id) != stall.OwnerUid)
                {
                    toRemove.Add(stall.Id);
                }
            }
            foreach (string id in toRemove)
            {
                StallModel stall = _stallModels[id];
                _stallModels.Remove(id);
                stall.RemoveListener();
                StallRemoved?.Invoke(stall);
                if (SelectedStallModel == stall)
                {
                    SelectedStallModel = null;
                    SelectedStallChanged?.Invoke(null);
                }
            }
            foreach (string stallId in _stallOwners.FirstValues)
            {
                if (_stallModels.Values.All(stall => !stall.OwnerUid.Equals(_stallOwners.GetSecond(stallId))))
                {
                    IStall stall = _stalls[stallId];
                    string ownerUid = _stallOwners.GetSecond(stallId);
                    StallModel stallModel = new StallModel(
                        _updater,
                        stall,
                        ownerUid,
                        ownerUid == _uidProvider.PlayerUid,
                        _now,
                        _stallDescription,
                        _stallGrades,
                        _badWordsModel);
                    _stallModels.Add(stall.Id, stallModel);
                    stallModel.AddListener();
                    StallAdded?.Invoke(stallModel);
                }
            }
        }

        // PORTED_RVA: 0x8a2b8cc
        public void InitBattle(IPlayerEntityModel playerEntityModel)
        {
            foreach (StallModel stall in _stallModels.Values)
            {
                stall.InitBattle(playerEntityModel);
            }
        }

        // PORTED_RVA: 0x8a2ba34
        public void ClearBattle()
        {
            foreach (StallModel stall in _stallModels.Values)
            {
                stall.ClearBattle();
            }
        }

        // PORTED_RVA: 0x8a2bb80
        public void Select(IStallModel stallModel)
        {
            if (SelectedStallModel != stallModel)
            {
                SelectedStallModel = stallModel;
                SelectedStallChanged?.Invoke(stallModel);
            }
        }

        // PORTED_RVA: 0x8a2bbd4
        public bool Contains(string id)
        {
            return _stallModels.ContainsKey(id);
        }

        // PORTED_RVA: 0x8a2bc84
        public IStallModel GetByUid(string uid)
        {
            if (_stallOwners.TryGetFirst(uid, out string stallId))
            {
                return _stallModels[stallId];
            }
            return null;
        }

        // PORTED_RVA: 0x8a2bd78
        public IEnumerator<IStallModel> GetEnumerator()
        {
            return _stallModels.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a2be28
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8a2be2c
        private void OnStallIndexesChange(IStringDualDictionary model)
        {
            _stallIndexesIsDirty = true;
        }

        // PORTED_RVA: 0x8a2be38
        public void Clear()
        {
            foreach (KeyValuePair<string, StallModel> pair in _stallModels)
            {
                pair.Value.RemoveListener();
                StallRemoved?.Invoke(pair.Value);
                if (SelectedStallModel == pair.Value)
                {
                    SelectedStallModel = null;
                    SelectedStallChanged?.Invoke(null);
                }
            }
            _stallModels.Clear();
        }

        // PORTED_RVA: 0x8a2c010
        public void AddListener()
        {
            _updater.Updated += OnUpdate;
            _stallOwners.ModelChanged += OnStallIndexesChange;
            foreach (IStall stall in _stalls)
            {
                string ownerUid = _stallOwners.GetSecond(stall.Id);
                StallModel stallModel = new StallModel(
                    _updater,
                    stall,
                    ownerUid,
                    ownerUid == _uidProvider.PlayerUid,
                    _now,
                    _stallDescription,
                    _stallGrades,
                    _badWordsModel);
                _stallModels.Add(stall.Id, stallModel);
                stallModel.AddListener();
            }
        }

        // PORTED_RVA: 0x8a2c6d4
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdate;
            _stallOwners.ModelChanged -= OnStallIndexesChange;
            foreach (StallModel stall in _stallModels.Values)
            {
                stall.RemoveListener();
            }
            _stallModels.Clear();
        }
    }
}
