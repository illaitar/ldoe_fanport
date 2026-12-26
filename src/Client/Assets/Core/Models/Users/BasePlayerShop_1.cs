// PORTED_CLASS: Assets.Core.Models.Users.BasePlayerShop`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Common.ReactCore;
using Extensions;
using Framework.Legacy.Ecs.Resource;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.Users
{
    public abstract class BasePlayerShop<TDescription> : BaseCoreController, IPlayerShop, IController, IModel, ISerializableObject where TDescription : IPlayerShopDescription
    {
        protected TDescription _description;
        protected Player _player;
        protected readonly IResource _resourceVersionResource;
        private int _version;
        private readonly IGlobalTimer _globalTimer;

        // PORTED_RVA: 0x7e6db94
        // PORTED_RVA: 0x7e6dc30
        public event Action OnRefresh;
        // PORTED_RVA: 0x7e6dccc
        // PORTED_RVA: 0x7e6dd68
        public event Action RefreshByAdsChanged;

        // PORTED_RVA: 0x7e6de04
        // PORTED_RVA: 0x7e6de0c
        public int CurrentPeriod { get; private set; }

        // PORTED_RVA: 0x7e6de14
        public TimeSpan? NextRefreshRemainingTime => _globalTimer == null ? (TimeSpan?)null : _globalTimer.GetActivityInfo().Item2;

        // PORTED_RVA: 0x7e6def0
        // PORTED_RVA: 0x7e6def8
        public bool IsRefreshedByAdsInThisPeriod { get; private set; }

        // PORTED_RVA: 0x7e6df00
        public bool IsSerializable => true;

        // PORTED_RVA: 0x7e6df08
        protected BasePlayerShop(Player player, TDescription description, IDictionary<string, object> initNode)
        {
            _player = player;
            _description = description;
            _resourceVersionResource = _player.Context.SyncModels.UserModel.Resources["resources_version"];
            if (!string.IsNullOrEmpty(description.GlobalTimerId))
            {
                _globalTimer = _player.Context.GlobalTimersModelView.GlobalTimers[description.GlobalTimerId];
            }
            _version = initNode.GetInt("version", _description.Version);
            IsRefreshedByAdsInThisPeriod = initNode.GetBool("is_refreshed_by_ads_in_this_period", false);
            CurrentPeriod = initNode.GetInt("current_period", 0);
        }

        // PORTED_RVA: 0x7e6e3b0
        private void UpdateCurrentPeriod(int value)
        {
            CurrentPeriod = value;
        }

        protected abstract void OnSerialize(ISerializeWriter writer);
        protected abstract void OnRefreshShop();
        protected abstract void OnSetSentSlotData(string sentSlotId);
        protected abstract void OnClearSentSlotData();
        protected abstract void OnTryToRedeliver(GameManager manager);

        // PORTED_RVA: 0x7e6e3b8
        protected override void OnActivate()
        {
            if (_version < _description.Version)
            {
                RefreshByVersion();
            }
            else
            {
                TryToRefreshShopByTime();
            }
        }

        // PORTED_RVA: 0x7e6e490
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x7e6e494
        private void RefreshByVersion()
        {
            _version = _description.Version;
            CurrentPeriod = CalculateCurrentPeriod();
            OnRefreshShop();
            OnRefresh?.Invoke();
        }

        // PORTED_RVA: 0x7e6e554
        protected void TryToRefreshShopByTime()
        {
            int currentPeriod = CalculateCurrentPeriod();
            if (currentPeriod <= CurrentPeriod)
            {
                return;
            }
            CurrentPeriod = currentPeriod;
            ResetRefreshByAds();
            OnRefreshShop();
            OnRefresh?.Invoke();
        }

        // PORTED_RVA: 0x7e6e590
        private void ResetRefreshByAds()
        {
            IsRefreshedByAdsInThisPeriod = false;
            CryptoManager.SetDirty();
            RefreshByAdsChanged?.Invoke();
        }

        // PORTED_RVA: 0x7e6e60c
        public void RefreshShop(bool refreshByAds = false)
        {
            OnRefreshShop();
            if (refreshByAds)
            {
                IsRefreshedByAdsInThisPeriod = true;
                CryptoManager.SetDirty();
                RefreshByAdsChanged?.Invoke();
            }
            OnRefresh?.Invoke();
        }

        // PORTED_RVA: 0x7e6e6bc
        private int CalculateCurrentPeriod()
        {
            return _globalTimer == null ? 0 : _globalTimer.GetNowPeriodsCount();
        }

        // PORTED_RVA: 0x7e6e76c
        public void SetSentSlotData(string sentSlotId)
        {
            OnSetSentSlotData(sentSlotId);
        }

        // PORTED_RVA: 0x7e6e778
        public void ClearSentSlotData()
        {
            OnClearSentSlotData();
        }

        // PORTED_RVA: 0x7e6e788
        public void TryToRedeliver(GameManager manager)
        {
            OnTryToRedeliver(manager);
        }

        // PORTED_RVA: 0x7e6e798
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("current_period", CurrentPeriod);
            writer.NextValue();
            writer.WriteKeyValue("version", _version);
            writer.NextValue();
            writer.WriteKeyValue("is_refreshed_by_ads_in_this_period", IsRefreshedByAdsInThisPeriod);
            writer.NextValue();
            OnSerialize(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
