// PORTED_CLASS: LdoeClient.Models.Apartment.ApartmentLikesModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;

namespace LdoeClient.Models.Apartment
{
    public class ApartmentLikesModel : IApartmentLikesModel
    {
        private readonly IIntField _userLikesField;
        private IIntField _battleLikesField;
        private int _likesAmount;

        // PORTED_RVA: 0x8a62dd8
        // PORTED_RVA: 0x8a62e74
        public event Action NewLikesReceived;

        // PORTED_RVA: 0x8a6374c
        public int LikesAmount => _likesAmount;

        // PORTED_RVA: 0x8a62f10
        public ApartmentLikesModel(IUpdater<IUserEntity> userUpdater)
        {
            _userLikesField = new IntField(userUpdater, userUpdater.Entity.ApartmentLikes);
        }

        // PORTED_RVA: 0x8a63088
        public void InitBattle(IIntField battleApartmentLikesField)
        {
            _battleLikesField = battleApartmentLikesField;
            _battleLikesField.ValueChanged += OnLikesChange;
            if (_battleLikesField.Value > _likesAmount)
            {
                _likesAmount = _battleLikesField.Value;
            }
        }

        // PORTED_RVA: 0x8a6326c
        public void ClearBattle()
        {
            _battleLikesField.ValueChanged -= OnLikesChange;
            _battleLikesField = null;
        }

        // PORTED_RVA: 0x8a63374
        public void AddListeners()
        {
            _userLikesField.AddListener();
            _userLikesField.ValueChanged += OnLikesChange;
            if (_userLikesField.Value > _likesAmount)
            {
                _likesAmount = _userLikesField.Value;
            }
        }

        // PORTED_RVA: 0x8a635b4
        public void RemoveListeners()
        {
            _userLikesField.RemoveListener();
            _userLikesField.ValueChanged -= OnLikesChange;
        }

        // PORTED_RVA: 0x8a63720
        private void OnLikesChange(string entityId, int oldValue, int newValue)
        {
            if (newValue > _likesAmount)
            {
                _likesAmount = newValue;
                NewLikesReceived?.Invoke();
            }
        }
    }
}
