// PORTED_CLASS: LdoeClient.Models.Battle.AppearanceModel
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using Models.Model.Appearance;
using Models.Model.AppearanceDescription;
using Models.Model.SelectedSkin;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.SkinScheme;

namespace LdoeClient.Models.Battle
{
    public class AppearanceModel : IAppearanceModel
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IAppearance _appearance;
        private bool _changed;

        // PORTED_RVA: 0x89fb8a4
        // PORTED_RVA: 0x89fb940
        public event AppearanceHandler Changed;

        // PORTED_RVA: 0x89fcf9c
        public IAppearanceDescription Description => _appearance.Description;

        // PORTED_RVA: 0x89fd03c
        public bool IsSkinSchemeSelected => _appearance.SelectedScheme.Value != null;

        // PORTED_RVA: 0x89fd160
        public ISkinSchemeDescription SelectedSkinScheme => _appearance.SelectedScheme.Value != null ? _appearance.SelectedScheme.Value : Description.Schemes[0];

        // PORTED_RVA: 0x89fb9dc
        public AppearanceModel(IUpdater<IEntity> updater, IAppearance appearance)
        {
            _updater = updater;
            _appearance = appearance;
        }

        // PORTED_RVA: 0x89fba20
        public ISkinDescription GetSelectedSkin(ISkinSchemeDescription schemeDescription, ISkinGroupDescription groupDescription)
        {
            ISelectedSkin selectedSkin = _appearance.Schemes[schemeDescription.Id][groupDescription.Id];
            if (selectedSkin.Value != null)
            {
                return selectedSkin.Value;
            }

            return selectedSkin.Description.Default;
        }

        // PORTED_RVA: 0x89fbe40
        private void OnSkinValueChanged(ISelectedModel<ISkinDescription> model, ISkinDescription oldValue, ISkinDescription value)
        {
            if (oldValue != value)
            {
                _changed = true;
            }
        }

        // PORTED_RVA: 0x89fbe54
        private void OnSchemeValueChanged(ISelectedModel<ISkinSchemeDescription> model, ISkinSchemeDescription oldValue, ISkinSchemeDescription value)
        {
            if (oldValue != value)
            {
                _changed = true;
            }
        }

        // PORTED_RVA: 0x89fbe68
        private void OnUpdated(long ts)
        {
            if (_changed)
            {
                _changed = false;
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x89fbe90
        public void AddListener()
        {
            foreach (ISkinScheme scheme in _appearance.Schemes)
            {
                foreach (ISelectedSkin skin in scheme)
                {
                    skin.ValueChanged += OnSkinValueChanged;
                }
            }

            _appearance.SelectedScheme.ValueChanged += OnSchemeValueChanged;
            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x89fc760
        public void RemoveListener()
        {
            foreach (ISkinScheme scheme in _appearance.Schemes)
            {
                foreach (ISelectedSkin skin in scheme)
                {
                    skin.ValueChanged -= OnSkinValueChanged;
                }
            }

            _appearance.SelectedScheme.ValueChanged -= OnSchemeValueChanged;
            _updater.Updated -= OnUpdated;
        }
    }
}
