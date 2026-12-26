// PORTED_CLASS: Assets.Core.Game.Battle.Character.PuppyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.PetColor.View;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class PuppyController : CharacterController
    {
        private IResource _dogGender;
        private IResource _dogColor;

        // PORTED_RVA: 0x4bc8978
        protected override void OnInit()
        {
            base.OnInit();
            _dogGender = Model.Stats["dog_gender"];
            _dogGender.AmountChanged += OnStatsChanged;
            _dogColor = Model.Stats["dog_color"];
            _dogColor.AmountChanged += OnStatsChanged;
            UpdateView();
        }

        // PORTED_RVA: 0x4bc8fb4
        private void OnStatsChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4bc8c40
        private void UpdateView()
        {
            CharacterGenerationContainerSO container = _manager.GameSceneManager.CurrentScene.SceneController.CharacterGeneration.GenerationContainer;
            PetColorViewDescription colorDescription = _manager.References.PetColorsView[_dogColor.GetAmount().ToString()];
            DogMaterialProperties materialProperties = container.PuppiesSkinMaterialProperties[colorDescription.MaterialIndex];
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
            propertyBlock.SetColor("_Color", container.UndefinedGenderColor);
            propertyBlock.SetTexture("_MainTex", loader.Get<Texture2D>((string)materialProperties.DogTextureAddressable.RuntimeKey));
            propertyBlock.SetTexture("_MaskTex", loader.Get<Texture2D>((string)materialProperties.MaskTextureAddressable.RuntimeKey));
            CharacterContainer.MeshRenderer.SetPropertyBlock(propertyBlock);
        }

        // PORTED_RVA: 0x4bc8fb8
        public override void Dispose()
        {
            if (_dogGender != null)
            {
                _dogGender.AmountChanged -= OnStatsChanged;
            }
            if (_dogColor != null)
            {
                _dogColor.AmountChanged -= OnStatsChanged;
            }
            CachedGo.SetSafeActive(false);
            base.Dispose();
        }

        // PORTED_RVA: 0x4bc9158
        public PuppyController()
        {
        }
    }
}
