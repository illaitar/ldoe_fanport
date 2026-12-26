// PORTED_CLASS: LdoeClient.Models.Skins.SkinGroupModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.SelectedSkin;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.Skins
{
    public class SkinGroupModel : ISkinGroupModel
    {
        private readonly ISkinGroupDescription _skinGroupDescription;
        private readonly Dictionary<string, SkinModel> _models = new Dictionary<string, SkinModel>();
        private readonly SelectedSkinsModel _selectedSkinsModel;

        // PORTED_RVA: 0x8965bf8
        public IEnumerable<ISkinModel> Skins => _models.Values;

        // PORTED_RVA: 0x8965c48
        public ISkinGroupDescription Description => _skinGroupDescription;

        // PORTED_RVA: 0x8965564
        public SkinGroupModel(IUpdater<IEntity> updater, ISkinGroupDescription skinGroupDescription, IModels<IUnlockedSkins> unlockedSkins, IModels<ISelectedSkin> selectedSkins)
        {
            _skinGroupDescription = skinGroupDescription;
            foreach (ISkinDescription skin in _skinGroupDescription.Skins)
            {
                SkinModel skinModel = new SkinModel(unlockedSkins, _skinGroupDescription, skin);
                _models.Add(skin.Id, skinModel);
            }

            _selectedSkinsModel = new SelectedSkinsModel(updater, selectedSkins);
        }

        // PORTED_RVA: 0x8965ba0
        public ISkinModel GetSkin(string id)
        {
            return _models[id];
        }

        // PORTED_RVA: 0x8965c50
        public void AddListeners()
        {
            _selectedSkinsModel.AddListener();
            foreach (SkinModel model in _models.Values)
            {
                model.AddListener();
            }
        }

        // PORTED_RVA: 0x8965ea8
        public void RemoveListeners()
        {
            _selectedSkinsModel.RemoveListener();
            foreach (SkinModel model in _models.Values)
            {
                model.RemoveListener();
            }
        }
    }
}
