// PORTED_CLASS: LdoeClient.Models.StallSkins.StallSkinsModel
using System.Collections.Generic;
using Models.Model.StallSkins;

namespace LdoeClient.Models.StallSkins
{
    public class StallSkinsModel : IStallSkinsModel
    {
        private readonly Dictionary<IStallSkinDescription, IStallSkinModel> _models = new Dictionary<IStallSkinDescription, IStallSkinModel>();

        // PORTED_RVA: 0x8950560
        public StallSkinsModel(IStallSkins skins, Framework.Legacy.Core.Collection.IReadOnlyCollection<IStallSkinDescription> skinDescriptions, IStallSkinDescription defaultSkin)
        {
            foreach (IStallSkinDescription skinDescription in skinDescriptions)
            {
                _models.Add(skinDescription, new StallSkinModel(skinDescription, skins, defaultSkin));
            }
        }

        // PORTED_RVA: 0x8959f38
        public Dictionary<IStallSkinDescription, IStallSkinModel>.ValueCollection.Enumerator GetEnumerator()
        {
            return _models.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8959fcc
        public IStallSkinModel GetModel(IStallSkinDescription description)
        {
            return _models[description];
        }

        // PORTED_RVA: 0x89529c4
        public void AddListeners()
        {
            foreach (IStallSkinModel model in _models.Values)
            {
                model.AddListener();
            }
        }

        // PORTED_RVA: 0x8953c0c
        public void RemoveListeners()
        {
            foreach (IStallSkinModel model in _models.Values)
            {
                model.RemoveListener();
            }
        }
    }
}
