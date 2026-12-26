// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.SelectedStallSkinModel
using System;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;
using Models.Model.StallDescription;
using Models.Model.StallSkins;

namespace LdoeClient.Models.Battle.Stalls
{
    public class SelectedStallSkinModel : ISelectedStallSkinModel
    {
        private readonly IStallDescription _stallDescription;
        private readonly IField<IStallSkinDescription> _skinField;

        // PORTED_RVA: 0x8a2068c
        // PORTED_RVA: 0x8a2073c
        public event Action<IStallSkinDescription, IStallSkinDescription> SkinChanged;

        // PORTED_RVA: 0x8a20aa4
        public IStallSkinDescription Skin => _skinField.Value ?? _stallDescription.DefaultSkin;

        // PORTED_RVA: 0x8a20bd0
        public bool IsDefaultSkin => _skinField.Value == _stallDescription.DefaultSkin;

        // PORTED_RVA: 0x8a20cfc
        public int SetSkinPrice => _stallDescription.SetSkinPrice;

        // PORTED_RVA: 0x8a20da0
        public IResourceDescription SetSkinResource => _stallDescription.SetSkinResource;

        // PORTED_RVA: 0x8a207ec
        public SelectedStallSkinModel(
            IUpdater<IBattleWorldEntity> updater,
            IStall stall,
            IStallDescription stallDescription)
        {
            _stallDescription = stallDescription;
            // PORTED_RVA: 0x8a21114
            // PORTED_RVA: 0x8a211c0
            // PORTED_RVA: 0x8a2126c
            _skinField = new GenericField<IStall, IStallSkinDescription>(
                updater,
                handler => stall.SkinChanged += handler,
                handler => stall.SkinChanged -= handler,
                () => stall.Skin);
        }

        // PORTED_RVA: 0x8a209b8
        private void OnValueChanged(string entityId, IStallSkinDescription oldValue, IStallSkinDescription newValue)
        {
            if (oldValue == null)
            {
                oldValue = _stallDescription.DefaultSkin;
            }

            SkinChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8a20e44
        public void AddListener()
        {
            _skinField.ValueChanged += OnValueChanged;
            _skinField.AddListener();
        }

        // PORTED_RVA: 0x8a20fa8
        public void RemoveListener()
        {
            _skinField.ValueChanged -= OnValueChanged;
            _skinField.RemoveListener();
        }
    }
}
