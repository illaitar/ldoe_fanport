// PORTED_CLASS: LdoeClient.Models.Skins.RoomSkinModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Skin;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.Skins
{
    public class RoomSkinModel : IRoomSkinModel
    {
        private readonly IUpdater<IUserEntity> _updater;
        private readonly IUnlockedSkins _unlockedSkins;
        private readonly HashSet<ISkinDescription> _alreadyUnlockedSkins = new HashSet<ISkinDescription>();
        private bool _dirty;
        private ISkinDescription _lastUnlockedSkin;

        // PORTED_RVA: 0x89642ac
        public event Action SkinUnlocked;

        // PORTED_RVA: 0x8964770
        public ISkinDescription UnlockedSkin => _lastUnlockedSkin;

        // PORTED_RVA: 0x8964778
        public IEnumerable<ISkinDescription> UnlockedSkins => _alreadyUnlockedSkins;

        // PORTED_RVA: 0x89639fc
        public RoomSkinModel(IUpdater<IUserEntity> updater, IUnlockedSkins unlockedSkins)
        {
            _updater = updater;
            _unlockedSkins = unlockedSkins;
        }

        // PORTED_RVA: 0x89643e4
        private void OnSkinUnlock(IUnlockedSkins unlockedskins)
        {
            _dirty = true;
        }

        // PORTED_RVA: 0x89643f0
        private void OnUpdate(long ts)
        {
            if (!_dirty)
            {
                return;
            }

            _dirty = false;
            foreach (ISkinDescription skin in _unlockedSkins.Unlocked)
            {
                if (_alreadyUnlockedSkins.Add(skin))
                {
                    _lastUnlockedSkin = skin;
                    SkinUnlocked?.Invoke();
                }
            }
        }

        // PORTED_RVA: 0x8963adc
        public void AddListeners()
        {
            _unlockedSkins.UnlockedChanged += OnSkinUnlock;
            _updater.Updated += OnUpdate;
            _alreadyUnlockedSkins.Add(_unlockedSkins.Description.Default);
            foreach (ISkinDescription skin in _unlockedSkins.Unlocked)
            {
                _alreadyUnlockedSkins.Add(skin);
            }
        }

        // PORTED_RVA: 0x89640b0
        public void RemoveListeners()
        {
            _unlockedSkins.UnlockedChanged -= OnSkinUnlock;
            _updater.Updated -= OnUpdate;
            _alreadyUnlockedSkins.Clear();
            _lastUnlockedSkin = null;
            _dirty = false;
        }
    }
}
