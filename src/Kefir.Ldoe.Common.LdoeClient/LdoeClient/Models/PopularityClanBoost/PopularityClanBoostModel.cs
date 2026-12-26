// PORTED_CLASS: LdoeClient.Models.PopularityClanBoost.PopularityClanBoostModel
using System;
using LdoeClient.Models.Battle.Entities;
using Models.Entities;
using Models.Model.Int;
using Models.Model.Long;
using Models.Model.MetroDescription;

namespace LdoeClient.Models.PopularityClanBoost
{
    public class PopularityClanBoostModel : IPopularityClanBoostModel
    {
        private readonly IBattleWorldEntity _worldEntity;
        private readonly ILong _ts;
        private readonly IMetroDescription _metroDescription;

        // PORTED_RVA: 0x897e948
        // PORTED_RVA: 0x897e9e4
        public event Action TsChanged;

        // PORTED_RVA: 0x897f494
        public bool IsActive => _worldEntity.Context.Timers.Now < _ts.Value;

        // PORTED_RVA: 0x897f6ac
        public bool IsOnCooldown
        {
            get
            {
                long now = _worldEntity.Context.Timers.Now;
                long currentPeriod = (now - _metroDescription.PopularityBoostCooldownPeriodBegin) / _metroDescription.PopularityBoostCooldownPeriod;
                long ts = _ts.Value;
                long tsPeriod = (ts - _metroDescription.PopularityBoostCooldownPeriodBegin) / _metroDescription.PopularityBoostCooldownPeriod;
                if (ts < _metroDescription.PopularityBoostCooldownPeriodBegin)
                {
                    return false;
                }

                return ts <= now && currentPeriod == tsPeriod;
            }
        }

        // PORTED_RVA: 0x897fb1c
        public long RestActiveTime
        {
            get
            {
                long diff = _ts.Value - _worldEntity.Context.Timers.Now;
                return diff > 0 ? diff : 0L;
            }
        }

        // PORTED_RVA: 0x897fd34
        public long RestCooldownTime
        {
            get
            {
                long diff = CurrentPeriodEndTs - _worldEntity.Context.Timers.Now;
                return diff > 0 ? diff : 0L;
            }
        }

        // PORTED_RVA: 0x897fedc
        public long CurrentPeriodEndTs
        {
            get
            {
                long now = _worldEntity.Context.Timers.Now;
                long periodIndex = (now - _metroDescription.PopularityBoostCooldownPeriodBegin) / _metroDescription.PopularityBoostCooldownPeriod;
                return _metroDescription.PopularityBoostCooldownPeriodBegin + (periodIndex + 1) * _metroDescription.PopularityBoostCooldownPeriod;
            }
        }

        // PORTED_RVA: 0x8980244
        public long Ts => _ts.Value;

        // PORTED_RVA: 0x89802e8
        public IInt BoostVisitorsCount => _worldEntity.BoostVisitorsCount;

        // PORTED_RVA: 0x898038c
        public long PopularityBoostActivePeriod => _metroDescription.PopularityBoostActivePeriod;

        // PORTED_RVA: 0x897ea80
        public PopularityClanBoostModel(IBattleWorldEntity worldEntity)
        {
            _worldEntity = worldEntity;
            _ts = worldEntity.PopularityClanBoostTs;
            _metroDescription = worldEntity.Context.References.Get<IMetroDescription>("metro")["0"];
        }

        // PORTED_RVA: 0x897ed8c
        public bool CheckPermissionsForUse(IPlayerEntityModel playerModel)
        {
            return playerModel.ClanRank?.UsePopularityBoost ?? false;
        }

        // PORTED_RVA: 0x897eeb0
        public bool CheckVisitorsCount(int onlineMembers)
        {
            return onlineMembers > 0 && GetVisitorsCount(onlineMembers) > 0;
        }

        // PORTED_RVA: 0x897f08c
        public bool CheckPopularityCount(int minimalPopularity)
        {
            return _worldEntity.Popularity.Value >= minimalPopularity;
        }

        // PORTED_RVA: 0x897eed8
        public int GetVisitorsCount(int onlineMembers)
        {
            if (onlineMembers == 0)
            {
                return 0;
            }

            return _metroDescription.GetVisitorsCount(onlineMembers, _worldEntity.Stalls.GetMinItemsWorth());
        }

        // PORTED_RVA: 0x897f1b8
        public int GetBoostAmount(int visitorsCount)
        {
            return (int)((float)visitorsCount / (float)_metroDescription.GetMaxVisitorsCount() * 100f);
        }

        // PORTED_RVA: 0x897f294
        private void OnTsChanged(ILong model, long oldValue, long newValue)
        {
            TsChanged?.Invoke();
        }

        // PORTED_RVA: 0x897f2b0
        public void AddListeners()
        {
            _ts.ValueChanged += OnTsChanged;
        }

        // PORTED_RVA: 0x897f3a0
        public void RemoveListeners()
        {
            _ts.ValueChanged -= OnTsChanged;
        }
    }
}
