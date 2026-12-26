// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.DamageableArmorCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class DamageableArmorCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.DamageableArmorExtensionDescription>
    {
        private readonly global::Assets.Core.Models.State.IState _state;
        private readonly global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private readonly global::UnityEngine.Texture2D _maskTexture;
        private static readonly int _tintColorProperty;
        private static readonly int _maskTextureProperty;
        private const string _colorTintKeyword = "COLORTINTWITHMASK";

        // PORTED_RVA: 0x4bd1778
        static DamageableArmorCharacterExtension()
        {
            _tintColorProperty = global::UnityEngine.Shader.PropertyToID("_Color");
            _maskTextureProperty = global::UnityEngine.Shader.PropertyToID("_MaskTex");
        }

        // PORTED_RVA: 0x4bd11e0
        public DamageableArmorCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.DamageableArmorExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _state = _controller.Model.States[description.StateId];
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            _maskTexture = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::UnityEngine.Texture2D>(_description.MaskTextureAddressable);
        }

        // PORTED_RVA: 0x4bd1394
        protected override void OnActivate()
        {
            _state.Changed += UpdateColorTint;
            UpdateColorTint(_state);
        }

        // PORTED_RVA: 0x4bd1490
        private void UpdateColorTint(global::Assets.Core.Models.State.IState state)
        {
            global::UnityEngine.SkinnedMeshRenderer meshRenderer = _controller.CharacterContainer.MeshRenderer;
            if (state.Activated)
            {
                meshRenderer.GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetColor(_tintColorProperty, _description.TintColor);
                _materialPropertyBlock.SetTexture(_maskTextureProperty, _maskTexture);
                meshRenderer.material.EnableKeyword(_colorTintKeyword);
                meshRenderer.SetPropertyBlock(_materialPropertyBlock);
            }
            else if (meshRenderer.material.IsKeywordEnabled(_colorTintKeyword))
            {
                meshRenderer.material.DisableKeyword(_colorTintKeyword);
            }
        }

        // PORTED_RVA: 0x4bd1680
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd1684
        protected override void OnDeactivate()
        {
            _state.Changed -= UpdateColorTint;
        }
    }
}
