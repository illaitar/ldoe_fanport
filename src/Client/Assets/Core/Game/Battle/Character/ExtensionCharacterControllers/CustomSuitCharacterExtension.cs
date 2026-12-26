// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CustomSuitCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class CustomSuitCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private readonly global::Assets.Core.Models.Characters.Skins.CharacterSkins _skins;
        private global::Assets.Core.Models.Characters.Skins.CustomSkinControllers.CustomSkinController _currentSkinController;

        // PORTED_RVA: 0x4bd0cf8
        public CustomSuitCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _skins = _controller.Model.Skins;
            global::Assets.Core.Models.Characters.Skins.CharacterSkin skin = _skins.GetCurrentSkinByCategory(global::Assets.Core.Models.Characters.Views.SkinCategories.SUIT);
            _currentSkinController = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.Characters.Skins.CustomSkinControllers.CustomSkinController>(skin.ViewDescription.CustomSkinController);
            _currentSkinController.Init(_manager, _battleController, _controller, skin);
        }

        // PORTED_RVA: 0x4bd0eec
        protected override void OnActivate()
        {
            _skins.Changed += OnSkinChanged;
        }

        // PORTED_RVA: 0x4bd0f7c
        private void OnSkinChanged()
        {
            global::Assets.Core.Models.Characters.Skins.CharacterSkin skin = _skins.GetCurrentSkinByCategory(global::Assets.Core.Models.Characters.Views.SkinCategories.SUIT);
            if (skin == _currentSkinController.Skin)
            {
                return;
            }

            _currentSkinController.Dispose();
            _currentSkinController = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.Characters.Skins.CustomSkinControllers.CustomSkinController>(skin.ViewDescription.CustomSkinController);
            _currentSkinController.Init(_manager, _battleController, _controller, skin);
        }

        // PORTED_RVA: 0x4bd1134
        protected override void OnUpdate(double deltaTime)
        {
            _currentSkinController.Update(deltaTime);
        }

        // PORTED_RVA: 0x4bd1150
        protected override void OnDeactivate()
        {
            _skins.Changed -= OnSkinChanged;
        }
    }
}
