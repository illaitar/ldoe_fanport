// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.BikeModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Bike;
using Models.Model.SkinGroup;

namespace LdoeClient.Models.Battle.Bikes
{
    public class BikeModel : IBikeModel
    {
        private readonly string _id;
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly SelectedBikeSkinModel _skinModel;
        private readonly BikeLabelModel _bikeLabelModel;
        private IField<bool> _unlockedField;
        private bool _belongsToPlayer;

        // PORTED_RVA: 0x8a5e334
        // PORTED_RVA: 0x8a5e3d0
        public event Action UnlockedChanged;

        // PORTED_RVA: 0x8a5efc0
        public string Id => _id;

        // PORTED_RVA: 0x8a5efc8
        public bool BelongsToPlayer => _belongsToPlayer;

        // PORTED_RVA: 0x8a5efd0
        public bool CanBeUsed => _belongsToPlayer && IsUnlocked;

        // PORTED_RVA: 0x8a5efe4
        public bool IsUnlocked => _unlockedField != null && _unlockedField.Value;

        // PORTED_RVA: 0x8a5f094
        public ISelectedBikeSkinModel SkinModel => _skinModel;

        // PORTED_RVA: 0x8a5f09c
        public IBikeLabelModel LabelModel => _bikeLabelModel;

        // PORTED_RVA: 0x8a5e46c
        public BikeModel(string id, IUpdater<IBattleWorldEntity> updater, ISkinGroupDescription skinsDescription)
        {
            _id = id;
            _updater = updater;
            _skinModel = new SelectedBikeSkinModel(_updater, skinsDescription);
            _bikeLabelModel = new BikeLabelModel();
        }

        // PORTED_RVA: 0x8a5e59c
        private void OnUnlockChange(string entityId, bool oldValue, bool newValue)
        {
            UnlockedChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a5e5b8
        // PORTED_RVA: 0x8a5f0a4
        // PORTED_RVA: 0x8a5f14c
        // PORTED_RVA: 0x8a5f1f8
        public void InitBike(IBike bike)
        {
            _unlockedField = new GenericField<IBike, bool>(
                _updater,
                handler => bike.UnlockedChanged += handler,
                handler => bike.UnlockedChanged -= handler,
                () => bike.Unlocked);
            _unlockedField.AddListener();
            _unlockedField.ValueChanged += OnUnlockChange;
            _skinModel.Init(bike);
            UnlockedChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a5ec58
        public void ClearBike()
        {
            _belongsToPlayer = false;
            if (_unlockedField != null)
            {
                _unlockedField.ValueChanged -= OnUnlockChange;
                _unlockedField.RemoveListener();
                _unlockedField = null;
                _skinModel.Clear();
                UnlockedChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a5ef90
        public void SetBikeBelongsToPlayer(bool belongsToPlayer)
        {
            _belongsToPlayer = belongsToPlayer;
        }

        // PORTED_RVA: 0x8a5ef98
        public void InitTag(IClientTagModel tagModel)
        {
            _bikeLabelModel.Init(tagModel);
        }

        // PORTED_RVA: 0x8a5efac
        public void ClearTag(IClientTagModel tagModel)
        {
            _bikeLabelModel.Clear(tagModel);
        }
    }
}
