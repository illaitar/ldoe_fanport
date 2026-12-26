// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.BikeLabelModel
using System;

namespace LdoeClient.Models.Battle.Bikes
{
    public class BikeLabelModel : IBikeLabelModel
    {
        private IClientTagModel _tagModel;

        // PORTED_RVA: 0x8a5de0c
        // PORTED_RVA: 0x8a5dea8
        public event Action LabelChanged;

        // PORTED_RVA: 0x8a5e268
        public string Label => _tagModel != null ? _tagModel.Name : string.Empty;

        // PORTED_RVA: 0x8a5df44
        private void OnTagChange(string oldValue, string newValue)
        {
            LabelChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a5df60
        public void Init(IClientTagModel tagModel)
        {
            if (_tagModel != null)
            {
                _tagModel.TagChanged -= OnTagChange;
            }

            _tagModel = tagModel;
            _tagModel.TagChanged += OnTagChange;
            LabelChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a5e12c
        public void Clear(IClientTagModel tagModel)
        {
            if (_tagModel == tagModel)
            {
                tagModel.TagChanged -= OnTagChange;
                _tagModel = null;
                LabelChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a5e32c
        public BikeLabelModel()
        {
        }
    }
}
