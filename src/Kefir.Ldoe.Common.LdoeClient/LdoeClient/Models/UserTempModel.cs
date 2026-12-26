// PORTED_CLASS: LdoeClient.Models.UserTempModel
using System;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Maximum;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Fields.DailyShop;
using Models.Entities;
using Models.Model.ClanInvites;

namespace LdoeClient.Models
{
    public class UserTempModel : AbstractUserModel, IUserTempModel, IAbstractUserModel, IListener
    {
#pragma warning disable 0649
        private Action<IResource, long, long> ClanListChanged;
#pragma warning restore 0649
        private readonly IUserTempEntity _entity;
        private readonly LongField _maxHealth;
        private readonly CurrentDailyShopModel _currentDailyShopModel;
        private readonly IIntField _dailyGiftSeed;
        private readonly IField<bool> _isApartmentGradeInProgress;

        // PORTED_RVA: 0x8955f70
        public bool FieldClanCreating => _entity.ClanCreating.Value;

        // PORTED_RVA: 0x895608c
        public bool FieldClanDeleting => _entity.ClanDeleting.Value;

        // PORTED_RVA: 0x89561a8
        public long ClanList => FieldClanList.Amount;

        // PORTED_RVA: 0x8956254
        public long ClanListMax => ((IMaximumResourceDescription)FieldClanList.Description).Maximum;

        // PORTED_RVA: 0x89563b0
        public IClanInvites FieldClanInvites => _entity.ClanInvites;

        // PORTED_RVA: 0x8955eb0
        private IResource FieldClanList => _entity.ClansList;

        // PORTED_RVA: 0x8956454
        public ILongField MaxHealth => _maxHealth;

        // PORTED_RVA: 0x895645c
        public bool QuickRatingIsActive => _entity.QuickRating.IsActive;

        // PORTED_RVA: 0x8956578
        public ICurrentDailyShopModel CurrentDailyShopModel => _currentDailyShopModel;

        // PORTED_RVA: 0x8956580
        public IIntField DailyGiftSeed => _dailyGiftSeed;

        // PORTED_RVA: 0x8956588
        public IField<bool> IsApartmentGradeInProgress => _isApartmentGradeInProgress;

        // PORTED_RVA: 0x89559fc
        public UserTempModel(IUpdater<IUserTempEntity> updater)
        {
            _entity = updater.Entity;
            _maxHealth = new LongField(updater, _entity.MaxHealth);
            _currentDailyShopModel = new CurrentDailyShopModel(updater, _entity.CurrentDailyShop);
            _dailyGiftSeed = new IntField(updater, _entity.DailyGiftSeed);
            _isApartmentGradeInProgress = new BoolField(updater, _entity.ApartmentGradeInProgress);
        }

        // PORTED_RVA: 0x8955d98
        public override void Whole(bool isFirstWhole)
        {
            base.Whole(isFirstWhole);
            if (isFirstWhole)
            {
                FieldClanList.AmountChanged += OnClanListChanged;
            }
        }

        // PORTED_RVA: 0x8955f54
        private void OnClanListChanged(IResource resource, long oldAmount, long newAmount)
        {
            ClanListChanged?.Invoke(resource, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x69079b0
        public T GetField<T>(string field) where T : IModel
        {
            return _entity.Get<T>(field);
        }

        // PORTED_RVA: 0x8956590
        public void AddListener()
        {
            _maxHealth.AddListener();
            _currentDailyShopModel.AddListener();
            _dailyGiftSeed.AddListener();
            _isApartmentGradeInProgress.AddListener();
        }

        // PORTED_RVA: 0x89566b4
        public void RemoveListener()
        {
            _maxHealth.RemoveListener();
            _currentDailyShopModel.RemoveListener();
            _dailyGiftSeed.RemoveListener();
            _isApartmentGradeInProgress.RemoveListener();
        }
    }
}
