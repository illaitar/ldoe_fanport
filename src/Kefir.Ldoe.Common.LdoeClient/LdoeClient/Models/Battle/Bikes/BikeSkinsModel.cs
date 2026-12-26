// PORTED_CLASS: LdoeClient.Models.Battle.Bikes.BikeSkinsModel
using System.Collections.Generic;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.Battle.Bikes
{
    public class BikeSkinsModel : IBikeSkinsModel
    {
        private readonly IUnlockedSkins _unlockedSkin;
        private readonly ISkinGroupDescription _groupDescription;
        private readonly Dictionary<ISkinDescription, IBikeSkinModel> _models = new Dictionary<ISkinDescription, IBikeSkinModel>();

        // PORTED_RVA: 0x8a5f438
        public BikeSkinsModel(IUnlockedSkins unlockedSkin, ISkinGroupDescription groupDescription)
        {
            _unlockedSkin = unlockedSkin;
            _groupDescription = groupDescription;
        }

        // PORTED_RVA: 0x8a5f4f0
        private void OnUnlockedChanged(IUnlockedSkins unlockedSkins)
        {
            foreach (ISkinDescription skin in unlockedSkins.Unlocked)
            {
                _models[skin].SetTaken();
            }
        }

        // PORTED_RVA: 0x8a5f8b4
        public Dictionary<ISkinDescription, IBikeSkinModel>.ValueCollection.Enumerator GetEnumerator()
        {
            return _models.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a5f948
        public IBikeSkinModel GetModel(ISkinDescription description)
        {
            return _models[description];
        }

        // PORTED_RVA: 0x8a5f9a0
        public void AddListeners()
        {
            foreach (ISkinDescription skin in _groupDescription.Skins)
            {
                BikeSkinModel bikeSkinModel = new BikeSkinModel(skin);
                if (_unlockedSkin.IsUnlocked(skin) || skin == _groupDescription.Default)
                {
                    bikeSkinModel.SetTaken();
                }

                _models.Add(skin, bikeSkinModel);
            }

            _unlockedSkin.UnlockedChanged += OnUnlockedChanged;
        }

        // PORTED_RVA: 0x8a5ff24
        public void RemoveListeners()
        {
            _unlockedSkin.UnlockedChanged -= OnUnlockedChanged;
            _models.Clear();
        }
    }
}
