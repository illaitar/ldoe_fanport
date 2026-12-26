// PORTED_CLASS: LdoeClient.Models.StallSkins.StallSkinModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.StallSkins;

namespace LdoeClient.Models.StallSkins
{
    public class StallSkinModel : IStallSkinModel, IListener
    {
        private readonly IStallSkinDescription _description;
        private readonly IStallSkins _skins;
        private readonly IStallSkinDescription _defaultSkin;
        private bool _isTaken;

        // PORTED_RVA: 0x8959a68
        // PORTED_RVA: 0x8959b18
        public event Action<IStallSkinModel> UnlockChanged;

        // PORTED_RVA: 0x8959c70
        public bool IsTaken => _skins.Contains(_description) || _description == _defaultSkin;

        // PORTED_RVA: 0x8959d3c
        public IStallSkinDescription Description => _description;

        // PORTED_RVA: 0x8959bc8
        public StallSkinModel(IStallSkinDescription description, IStallSkins stallSkins, IStallSkinDescription defaultSkin)
        {
            _description = description;
            _skins = stallSkins;
            _defaultSkin = defaultSkin;
        }

        // PORTED_RVA: 0x8959c28
        private void OnModelChanged()
        {
            bool isTaken = IsTaken;
            if (_isTaken != isTaken)
            {
                _isTaken = isTaken;
                UnlockChanged?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x8959d44
        public void AddListener()
        {
            _isTaken = IsTaken;
            _skins.ModelChanged += OnModelChanged;
        }

        // PORTED_RVA: 0x8959e44
        public void RemoveListener()
        {
            _skins.ModelChanged -= OnModelChanged;
        }
    }
}
