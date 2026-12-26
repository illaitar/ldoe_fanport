// PORTED_CLASS: LdoeClient.Models.Metro.MetroEntranceModel
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Resource.Maximum;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.MetroDescription;

namespace LdoeClient.Models.Metro
{
    public class MetroEntranceModel : IMetroEntranceModel
    {
        private readonly IEntitiesModel _entitiesModel;
        private readonly INow _now;
        private readonly ITimers _timers;
        private readonly IMetroDescription _metroDescription;
        private readonly IBusinessModel _business;
        private readonly IResource _freeMetro;
        private readonly IMaximumResourceDescription _freeMetroDescription;
        private readonly ILongField _metroTsField;
        private bool _lastMetroEntranceAvailable;
        private IDisposable _metroTsTimer;
        private IPlayerEntityModel _playerEntityModel;
        private bool _prevTravelIsFree;
        private bool _shouldCheckEntrance;

        // PORTED_RVA: 0x8980b70
        // PORTED_RVA: 0x8980c0c
        public event Action MetroEntranceAvailableChanged;

        // PORTED_RVA: 0x8980ca8
        // PORTED_RVA: 0x8980d44
        public event Action MetroBusinessGradeAvailableChanged;

        // PORTED_RVA: 0x8981a9c
        public bool IsInMetroLocation =>
            _entitiesModel.IsPlayerContainerExist &&
            _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>().IsMetro;

        // PORTED_RVA: 0x8981250
        public bool IsMetroBusinessGradeAvailable => _business.CheckGradeFinished(_metroDescription.BusinessGradeLock);

        // PORTED_RVA: 0x8981cbc
        public int RequiredMetroBusinessGrade => _metroDescription.BusinessGradeLock;

        // PORTED_RVA: 0x8981d60
        public long EntranceAvailableTs => _metroTsField.Value;

        // PORTED_RVA: 0x898195c
        public bool IsEntranceAvailable => _now.Get >= _metroTsField.Value && IsMetroBusinessGradeAvailable;

        // PORTED_RVA: 0x8981e04
        public bool PrevTravelIsFree => _prevTravelIsFree;

        // PORTED_RVA: 0x8980de0
        public MetroEntranceModel(
            IUpdater<IUserEntity> userUpdater,
            IEntitiesModel entitiesModel,
            INow now,
            ITimers timers,
            IMetroDescription metroDescription,
            IBusinessModel userBusiness)
        {
            _entitiesModel = entitiesModel;
            _now = now;
            _timers = timers;
            _metroDescription = metroDescription;
            _business = userBusiness;
            _freeMetro = userUpdater.Entity.Resources["metro_free"];
            _freeMetroDescription = (IMaximumResourceDescription)_freeMetro.Description;
            _metroTsField = new LongField(userUpdater, userUpdater.Entity.MetroTs);
        }

        // PORTED_RVA: 0x8981224
        public void InitBattle(IPlayerEntityModel playerEntityModel)
        {
            _playerEntityModel = playerEntityModel;
            _shouldCheckEntrance = !IsMetroBusinessGradeAvailable;
        }

        // PORTED_RVA: 0x8981374
        public void ClearBattle()
        {
            _playerEntityModel = null;
        }

        // PORTED_RVA: 0x8981380
        private void OnEntranceTimerComplete()
        {
            _metroTsTimer = null;
            CallEntranceAvailableChangedSafe();
        }

        // PORTED_RVA: 0x89813f0
        private void OnMetroTsChange(string entityid, long oldvalue, long newvalue)
        {
            InitMetroTsTimer();
        }

        // PORTED_RVA: 0x8981674
        private void OnFreeChanged(IResource resource, long oldvalue, long newvalue)
        {
            _prevTravelIsFree = oldvalue < _freeMetroDescription.Maximum;
        }

        // PORTED_RVA: 0x8981728
        private void OnBusinessGradeChange(int oldValue, int newValue)
        {
            if (IsMetroBusinessGradeAvailable && _shouldCheckEntrance)
            {
                _playerEntityModel.BusinessMinimapModel.HighlightIcon(BusinessMinimapIconType.Metro, "metro");
                MetroBusinessGradeAvailableChanged?.Invoke();
                CallEntranceAvailableChangedSafe();
            }
        }

        // PORTED_RVA: 0x89813f4
        private void InitMetroTsTimer()
        {
            RemoveMetroTsTimer();
            if (_metroTsField.Value > _now.Get)
            {
                _metroTsTimer = _timers.StartTimer(_metroTsField.Value, OnEntranceTimerComplete);
            }

            CallEntranceAvailableChangedSafe();
        }

        // PORTED_RVA: 0x89818a4
        private void RemoveMetroTsTimer()
        {
            if (_metroTsTimer != null)
            {
                _metroTsTimer.Dispose();
                _metroTsTimer = null;
            }
        }

        // PORTED_RVA: 0x89813a0
        private void CallEntranceAvailableChangedSafe()
        {
            if (_lastMetroEntranceAvailable != IsEntranceAvailable)
            {
                _lastMetroEntranceAvailable = IsEntranceAvailable;
                MetroEntranceAvailableChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8981e0c
        public void AddListener()
        {
            _metroTsField.AddListener();
            _metroTsField.ValueChanged += OnMetroTsChange;
            _freeMetro.AmountChanged += OnFreeChanged;
            _business.GradeCountChanged += OnBusinessGradeChange;
            InitMetroTsTimer();
        }

        // PORTED_RVA: 0x89820f0
        public void RemoveListener()
        {
            _metroTsField.RemoveListener();
            _metroTsField.ValueChanged -= OnMetroTsChange;
            _freeMetro.AmountChanged -= OnFreeChanged;
            _business.GradeCountChanged -= OnBusinessGradeChange;
            RemoveMetroTsTimer();
        }
    }
}
