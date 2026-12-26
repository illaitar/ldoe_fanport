// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.SelectedBikeSkinModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Bike;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace LdoeClient.Models.Battle.Bikes
{
    public class SelectedBikeSkinModel : ISelectedBikeSkinModel
    {
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly ISkinGroupDescription _skinsDescription;
        private IField<string> _skinField;

        // PORTED_RVA: 0x8a61300
        // PORTED_RVA: 0x8a613b0
        public event Action<string, string> SkinChanged;

        // PORTED_RVA: 0x8a61488
        public ISkinDescription Skin
        {
            get
            {
                if (_skinField != null && !string.IsNullOrEmpty(_skinField.Value) && _skinsDescription.Skins.TryGetValue(_skinField.Value, out ISkinDescription value))
                {
                    return value;
                }

                return _skinsDescription.Default;
            }
        }

        // PORTED_RVA: 0x8a5e558
        public SelectedBikeSkinModel(IUpdater<IBattleWorldEntity> updater, ISkinGroupDescription skinsDescription)
        {
            _updater = updater;
            _skinsDescription = skinsDescription;
        }

        // PORTED_RVA: 0x8a61460
        private void OnSkinChange(string entityId, string oldValue, string newValue)
        {
            SkinChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8a5e8e0
        // PORTED_RVA: 0x8a61724
        // PORTED_RVA: 0x8a617d0
        // PORTED_RVA: 0x8a6187c
        public void Init(IBike bike)
        {
            _skinField = new GenericField<IBike, string>(
                _updater,
                handler => bike.SkinChanged += handler,
                handler => bike.SkinChanged -= handler,
                () => bike.Skin);
            _skinField.AddListener();
            _skinField.ValueChanged += OnSkinChange;
            SkinChanged?.Invoke(null, _skinField.Value);
        }

        // PORTED_RVA: 0x8a5ee10
        public void Clear()
        {
            _skinField.ValueChanged -= OnSkinChange;
            _skinField.RemoveListener();
            _skinField = null;
        }
    }
}
