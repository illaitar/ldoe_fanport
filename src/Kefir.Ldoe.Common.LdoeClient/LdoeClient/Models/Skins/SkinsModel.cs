// PORTED_CLASS: LdoeClient.Models.Skins.SkinsModel
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.SelectedSkin;
using Models.Model.SkinGroup;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.Skins
{
    public class SkinsModel : ISkinsModel
    {
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<ISkinGroupDescription> _skinGroupDescriptions;
        private readonly Dictionary<ISkinGroupDescription, ISkinGroupModel> _models = new Dictionary<ISkinGroupDescription, ISkinGroupModel>();

        // PORTED_RVA: 0x89501c8
        public SkinsModel(IUpdater<IEntity> updater, IModels<IUnlockedSkins> unlockedSkins, IModels<ISelectedSkin> selectedSkins, Framework.Legacy.Core.Collection.IReadOnlyCollection<ISkinGroupDescription> skinGroupDescriptions)
        {
            _skinGroupDescriptions = skinGroupDescriptions;
            foreach (ISkinGroupDescription skinGroupDescription in _skinGroupDescriptions)
            {
                SkinGroupModel skinGroupModel = new SkinGroupModel(updater, skinGroupDescription, unlockedSkins, selectedSkins);
                _models.Add(skinGroupDescription, skinGroupModel);
            }
        }

        // PORTED_RVA: 0x8966324
        public ISkinGroupModel GetSkinGroupModel(ISkinGroupDescription skinGroupDescription)
        {
            return _models[skinGroupDescription];
        }

        // PORTED_RVA: 0x896637c
        public ISkinGroupModel GetBackpackSkinGroupModel()
        {
            return _models[_skinGroupDescriptions["backpack"]];
        }

        // PORTED_RVA: 0x8966448
        public ISkinGroupModel GetUnderwearSkinGroupModel()
        {
            return _models[_skinGroupDescriptions["underwear"]];
        }

        // PORTED_RVA: 0x8966514
        public ISkinGroupModel GetBikeSkinGroupModel()
        {
            return _models[_skinGroupDescriptions["bike"]];
        }

        // PORTED_RVA: 0x8952b80
        public void AddListeners()
        {
            foreach (ISkinGroupModel model in _models.Values)
            {
                model.AddListeners();
            }
        }

        // PORTED_RVA: 0x8953dcc
        public void RemoveListeners()
        {
            foreach (ISkinGroupModel model in _models.Values)
            {
                model.RemoveListeners();
            }
        }
    }
}
