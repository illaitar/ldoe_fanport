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
            SetViewParameters(_stack.Gender, Manager.References.PetColorsView[_stack.Color].MaterialIndex);
            Animator.Play("movement_sit_idle");
        }

        // PORTED_RVA: 0x4a7fc40
        private void OnColorChanged(IPetInventoryStack stack, string oldColor, string newColor)
        {
            if (oldColor != newColor)
            {
                SetViewParameters(_stack.Gender, Manager.References.PetColorsView[_stack.Color].MaterialIndex);
            }
        }

        // PORTED_RVA: 0x4a7fa0c
        private void SetViewParameters(int gender, int propertiesIndex)
        {
            DogMaterialProperties properties = GetProperties(propertiesIndex);
            BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Other);
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            block.SetColor("_Color", _undefinedGenderColor ? GenerationContainer.UndefinedGenderColor : GenerationContainer.DogGenderColors[gender]);
            block.SetTexture("_MainTex", loader.Get<Texture2D>((string)properties.DogTextureAddressable.RuntimeKey));
            block.SetTexture("_MaskTex", loader.Get<Texture2D>((string)properties.MaskTextureAddressable.RuntimeKey));
            Renderer.SetPropertyBlock(block);
        }

        // PORTED_RVA: 0x4a7fd1c
        protected override DogMaterialProperties GetProperties(int propertiesIndex)
        {
            return GenerationContainer.PuppiesSkinMaterialProperties[propertiesIndex];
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
