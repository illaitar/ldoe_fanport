// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumSpecialBonusController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Game.Shop.Views.Packs.TrophyRoadPremium;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumSpecialBonusController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PremiumSpecialBonusContainer _container;
        private readonly PremiumSpecialBonusDescription _description;
        private PremiumBonusController _premiumBonusController;
        private CharacterSkinViewerController _characterModelPreviewController;
        private IResource _nextSkinIndexResource;
        private int _currentSkinIndex;

        // PORTED_RVA: 0x4e0eee4
        public PremiumSpecialBonusController(GameManager manager, PremiumSpecialBonusContainer container, PremiumSpecialBonusDescription description)
        {
            _manager = manager;
            _container = container;
            _description = description;
        }

        // PORTED_RVA: 0x4e11900
        protected override void OnActivate()
        {
            if (_container == null)
            {
                return;
            }

            _nextSkinIndexResource = _manager.Player.Resources.Get<IResource>(_description.NextSkinIndexResource);
            _container.ModelRenderer.StartRender(false, _manager.RenderTexturePool);
            InternalInit();
            UpdateSkinBonus();
            Attach();
        }

        // PORTED_RVA: 0x4e11a5c
        private void InternalInit()
        {
            TransportModel motorcycle = _manager.Player.Transport.Get<TransportModel>("motorcycle");
            _container.BikeModelPreviewController.Init(_manager, motorcycle);
            _characterModelPreviewController = new CharacterSkinViewerController(_manager);
            _characterModelPreviewController.Init(_manager.GameSceneManager.CurrentScene.SceneController, _container.CharacterModelPreviewContainer);
            _premiumBonusController = new PremiumBonusController(_manager, _container.PremiumBonusContainer, _description.SkinsPool.First().Bonus);
            _premiumBonusController.Activate();
        }

        // PORTED_RVA: 0x4e11c28
        private void Attach()
        {
            _premiumBonusController.ClaimRequirementChanged += OnClaimRequirementChanged;
        }

        // PORTED_RVA: 0x4e11cb4
        private void OnClaimRequirementChanged()
        {
            UpdateSkinBonus();
        }

        // PORTED_RVA: 0x4e11cd0
        private void Detach()
        {
            _premiumBonusController.ClaimRequirementChanged -= OnClaimRequirementChanged;
        }

        // PORTED_RVA: 0x4e11c0c
        private void UpdateSkinBonus()
        {
            SetSkinBonus(GetCurrentSkinBonusDescription());
        }

        // PORTED_RVA: 0x4e11d5c
        private PremiumSkinBonusDescription GetCurrentSkinBonusDescription()
        {
            int index = (int)_nextSkinIndexResource.GetAmount() - (_premiumBonusController.CheckClaimRequirement() ? 1 : 0);
            index = Mathf.Clamp(index, 0, _description.SkinsPool.Count - 1);
            _currentSkinIndex = Math.Max(_currentSkinIndex, index);
            return _description.SkinsPool[_currentSkinIndex];
        }

        // PORTED_RVA: 0x4e11f4c
        private void SetSkinBonus(PremiumSkinBonusDescription description)
        {
            PremiumModelPreviewDescription preview = description.ModelPreview;
            _container.SetModelPreviewState(preview.IsBikeSkin);
            if (preview.IsBikeSkin)
            {
                _container.BikeModelPreviewController.SetPaint(preview.SkinId, !preview.IsAvailable);
                _container.BikeModelPreviewController.SetPreviewScale(preview.SkinId);
            }
            else
            {
                _characterModelPreviewController.UpdateStats();
                _characterModelPreviewController.DrawCharacter(_manager.Player.Character.Skins.GetSkin(preview.SkinId), preview.IsAvailable);
            }

            _premiumBonusController.ReplaceDescription(description.Bonus);
        }

        // PORTED_RVA: 0x4e0fb64
        public void HidePreview()
        {
            if (_container == null)
            {
                return;
            }

            Detach();
            _container.ModelRenderer.InterruptRender();
            _container.BikeModelPreviewController.Dispose();
            _characterModelPreviewController.Dispose();
            _premiumBonusController.Deactivate();
        }

        // PORTED_RVA: 0x4e12070
        protected override void OnDeactivate()
        {
            HidePreview();
        }
    }
}
