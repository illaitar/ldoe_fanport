// PORTED_CLASS: Assets.Core.Game.Battle.Pets.PuppyUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Pets
{
    public class PuppyUiController : PetUiController
    {
        private ChildPetInventoryStack _stack;
        private bool _undefinedGenderColor;

        // PORTED_RVA: 0x4a7f7cc
        protected override string AnimationTriggerName => "";

        // PORTED_RVA: 0x4a7f80c
        public override void Init(IInventoryStack stack, GameManager manager, bool undefinedGenderColor = false)
        {
            base.Init(stack, manager, false);
            _undefinedGenderColor = undefinedGenderColor;
            _stack = (ChildPetInventoryStack)Stack;
            _stack.OnColorChanged += OnColorChanged;
            int materialIndex = Manager.References.PetColorsView != null && Manager.References.PetColorsView.ContainsKey(_stack.Color)
                ? Manager.References.PetColorsView[_stack.Color].MaterialIndex
                : 0;
            SetViewParameters(_stack.Gender, materialIndex);
            Animator.Play("movement_sit_idle");
        }

        // PORTED_RVA: 0x4a7fc40
        private void OnColorChanged(IPetInventoryStack stack, string oldColor, string newColor)
        {
            if (oldColor != newColor)
            {
                int materialIndex = Manager.References.PetColorsView != null && Manager.References.PetColorsView.ContainsKey(_stack.Color)
                    ? Manager.References.PetColorsView[_stack.Color].MaterialIndex
                    : 0;
                SetViewParameters(_stack.Gender, materialIndex);
            }
        }

        // PORTED_RVA: 0x4a7fa0c
        private void SetViewParameters(int gender, int propertiesIndex)
        {
            if (GenerationContainer == null || Renderer == null)
            {
                return;
            }

            DogMaterialProperties properties = GetProperties(propertiesIndex);
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            Color genderColor = !_undefinedGenderColor
                && GenerationContainer.DogGenderColors != null
                && gender >= 0
                && gender < GenerationContainer.DogGenderColors.Count
                ? GenerationContainer.DogGenderColors[gender]
                : GenerationContainer.UndefinedGenderColor;
            block.SetColor("_Color", genderColor);

            if (properties != null)
            {
                BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Other);
                if (properties.DogTextureAddressable != null && properties.DogTextureAddressable.RuntimeKeyIsValid())
                {
                    Texture2D mainTex = loader.Get<Texture2D>((string)properties.DogTextureAddressable.RuntimeKey);
                    if (mainTex != null)
                    {
                        block.SetTexture("_MainTex", mainTex);
                    }
                }

                if (properties.MaskTextureAddressable != null && properties.MaskTextureAddressable.RuntimeKeyIsValid())
                {
                    Texture2D maskTex = loader.Get<Texture2D>((string)properties.MaskTextureAddressable.RuntimeKey);
                    if (maskTex != null)
                    {
                        block.SetTexture("_MaskTex", maskTex);
                    }
                }
            }

            Renderer.SetPropertyBlock(block);
        }

        // PORTED_RVA: 0x4a7fd1c
        protected override DogMaterialProperties GetProperties(int propertiesIndex)
        {
            var list = GenerationContainer?.PuppiesSkinMaterialProperties;
            if (list == null || list.Count == 0)
            {
                return null;
            }

            int safeIndex = propertiesIndex >= 0 && propertiesIndex < list.Count ? propertiesIndex : 0;
            return list[safeIndex];
        }

        // PORTED_RVA: 0x4a7fd7c
        public override void Dispose()
        {
            base.Dispose();
            _stack.OnColorChanged -= OnColorChanged;
        }

        // PORTED_RVA: 0x4a7fe2c
        public PuppyUiController()
        {
        }
    }
}
