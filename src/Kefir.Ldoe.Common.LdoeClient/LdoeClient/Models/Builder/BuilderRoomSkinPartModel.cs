// PORTED_CLASS: LdoeClient.Models.Builder.BuilderRoomSkinPartModel
using System;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Builder
{
    public class BuilderRoomSkinPartModel : IBuilderRoomSkinPartModel, IBuilderRoomSkinPartPredictionModel
    {
        private readonly IField<string> _skinField;
        private string _predictedSkinId;

        // PORTED_RVA: 0x89efa3c
        public event Action SkinChanged;

        // PORTED_RVA: 0x89f04a4
        public event Action SkinPredicted;

        // PORTED_RVA: 0x89f064c
        private bool IsPredicted => _predictedSkinId != null;

        // PORTED_RVA: 0x89f08bc
        public string PredictedSkin => GetSkin();

        // PORTED_RVA: 0x89ef57c
        public BuilderRoomSkinPartModel(IField<string> skinField)
        {
            _skinField = skinField;
        }

        // PORTED_RVA: 0x89f05dc
        private void OnSkinChange(string entityId, string oldValue, string newValue)
        {
            if (newValue == _predictedSkinId)
            {
                _predictedSkinId = null;
                return;
            }
            if (!IsPredicted)
            {
                SkinChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89f065c
        public string GetSkin()
        {
            return IsPredicted ? _predictedSkinId : _skinField.Value;
        }

        // PORTED_RVA: 0x89f0714
        public void SetSkin(string id)
        {
            if (id == null)
            {
                throw new ArgumentNullException("id");
            }
            if (GetSkin() != id)
            {
                _predictedSkinId = id;
                SkinChanged?.Invoke();
                SkinPredicted?.Invoke();
            }
        }

        // PORTED_RVA: 0x89f087c
        public void ClearPrediction()
        {
            if (IsPredicted)
            {
                _predictedSkinId = null;
                SkinChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89ef8d8
        public void AddListeners()
        {
            _skinField.AddListener();
            _skinField.ValueChanged += OnSkinChange;
        }

        // PORTED_RVA: 0x89efde8
        public void RemoveListeners()
        {
            _skinField.RemoveListener();
            _skinField.ValueChanged -= OnSkinChange;
        }
    }
}
