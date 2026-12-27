// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumSpecialBonusContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.ChopperMods;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumSpecialBonusContainer : MonoBehaviour
    {
        private enum ModelPreviewState
        {
            Character = 0,
            Bike = 1,
        }

        [SerializeField]
        private PremiumBonusContainer _premiumBonus;
        [SerializeField]
        private ModelPreviewController _bikeModelPreviewController;
        [SerializeField]
        private CharacterSkinPreviewerContainer characterModelPreviewContainer;
        [SerializeField]
        private StateElementBase _modelPreview;
        [SerializeField]
        private RawImageModelContainer _modelRenderer;

        // PORTED_RVA: 0x4e118b8
        public PremiumBonusContainer PremiumBonusContainer => _premiumBonus;

        // PORTED_RVA: 0x4e118c0
        public RawImageModelContainer ModelRenderer => _modelRenderer;

        // PORTED_RVA: 0x4e118c8
        public ModelPreviewController BikeModelPreviewController => _bikeModelPreviewController;

        // PORTED_RVA: 0x4e118d0
        public CharacterSkinPreviewerContainer CharacterModelPreviewContainer => characterModelPreviewContainer;

        // PORTED_RVA: 0x4e118d8
        public void SetModelPreviewState(bool isBikeModelPreview)
        {
            _modelPreview.State = (int)(isBikeModelPreview ? ModelPreviewState.Bike : ModelPreviewState.Character);
        }

        // PORTED_RVA: 0x4e118f8
        public PremiumSpecialBonusContainer()
        {
        }
    }
}
