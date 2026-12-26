// PORTED_CLASS: LdoeClient.Models.Skins.SelectedSkinsModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using Models.Model.SelectedSkin;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace LdoeClient.Models.Skins
{
    public class SelectedSkinsModel : ISelectedSkinsModel, IEnumerable<ISelectedSkin>, IEnumerable
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IModels<ISelectedSkin> _selectedSkins;
        private bool _changed;

        // PORTED_RVA: 0x8964780
        public event SkinGroupsHandler Changed;

        // PORTED_RVA: 0x89648b8
        public ISelectedSkin this[string id] => _selectedSkins[id];

        // PORTED_RVA: 0x8950184
        public SelectedSkinsModel(IUpdater<IEntity> updater, IModels<ISelectedSkin> selectedSkins)
        {
            _updater = updater;
            _selectedSkins = selectedSkins;
        }

        // PORTED_RVA: 0x8964964
        public ISkinDescription GetSelectedSkin(ISkinGroupDescription groupDescription)
        {
            ISelectedSkin selectedSkin = _selectedSkins[groupDescription.Id];
            return selectedSkin.Value != null ? selectedSkin.Value : selectedSkin.Description.Default;
        }

        // PORTED_RVA: 0x8964c24
        private void OnSelectedSkinChanged(ISelectedModel<ISkinDescription> model, ISkinDescription oldValue, ISkinDescription value)
        {
            if (oldValue != value)
            {
                _changed = true;
            }
        }

        // PORTED_RVA: 0x8964c38
        private void OnUpdated(long ts)
        {
            if (_changed)
            {
                _changed = false;
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x8964c60
        public IEnumerator<ISelectedSkin> GetEnumerator()
        {
            return _selectedSkins.GetEnumerator();
        }

        // PORTED_RVA: 0x8964d00
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8964d04
        public void AddListener()
        {
            foreach (ISelectedSkin selectedSkin in _selectedSkins)
            {
                selectedSkin.ValueChanged += OnSelectedSkinChanged;
            }

            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x8965130
        public void RemoveListener()
        {
            foreach (ISelectedSkin selectedSkin in _selectedSkins)
            {
                selectedSkin.ValueChanged -= OnSelectedSkinChanged;
            }

            _updater.Updated -= OnUpdated;
        }
    }
}
