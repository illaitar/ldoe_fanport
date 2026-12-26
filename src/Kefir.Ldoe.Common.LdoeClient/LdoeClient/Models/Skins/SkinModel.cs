// PORTED_CLASS: LdoeClient.Models.Skins.SkinModel
using System;
using Framework.Legacy.Ecs.Collection;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.Skins
{
    public class SkinModel : ISkinModel
    {
        private readonly ISkinDescription _skinDescription;
        private readonly IUnlockedSkins _groupSkins;
        private bool _isUnlocked;

        // PORTED_RVA: 0x89660f4
        public event Action UnlockChanged;

        // PORTED_RVA: 0x8966270
        public bool IsUnlocked => _groupSkins.IsUnlocked(_skinDescription);

        // PORTED_RVA: 0x896631c
        public ISkinDescription Description => _skinDescription;

        // PORTED_RVA: 0x8965a48
        public SkinModel(IModels<IUnlockedSkins> unlockedSkins, ISkinGroupDescription skinGroupDescription, ISkinDescription skinDescription)
        {
            _skinDescription = skinDescription;
            _groupSkins = unlockedSkins[skinGroupDescription.Id];
        }

        // PORTED_RVA: 0x896622c
        private void OnUnlockedChanged(IUnlockedSkins unlockedSkins)
        {
            bool isUnlocked = IsUnlocked;
            if (_isUnlocked != isUnlocked)
            {
                _isUnlocked = isUnlocked;
                UnlockChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8965da8
        public void AddListener()
        {
            _isUnlocked = IsUnlocked;
            _groupSkins.UnlockedChanged += OnUnlockedChanged;
        }

        // PORTED_RVA: 0x8966000
        public void RemoveListener()
        {
            _groupSkins.UnlockedChanged -= OnUnlockedChanged;
        }
    }
}
